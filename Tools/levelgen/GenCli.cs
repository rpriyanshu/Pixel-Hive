// Command-line level builder. Compiles against the game's own Core rules (Assets/Scripts/Core), so the
// solver that validates levels is the exact same code the game runs.
//
//   mcs -out:gen.exe Tools/levelgen/GenCli.cs Assets/Scripts/Core/*.cs
//   mono gen.exe Tools/levelgen/out Tools/levelgen/levels   (then Pixel Hive > Levels > Import in Unity)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using PixelHive.Core;

public static class GenCli
{
    // Difficulty curve: every level is ~15% harder than the one before (no breathers).
    // Target = share of games a noisy-greedy player wins: levels 1-2 are tutorials, then 0.85 x 0.85^(n-3).
    static float TargetFor(int level) => level <= 2 ? 1f : Math.Max(0.02f, 0.85f * (float)Math.Pow(0.85, level - 3));

    public static int Main(string[] args)
    {
        string inDir = args.Length > 0 ? args[0] : "Tools/levelgen/out";
        string outDir = args.Length > 1 ? args[1] : "Tools/levelgen/levels";
        int only = args.Length > 2 ? int.Parse(args[2]) : 0;
        Directory.CreateDirectory(outDir);

        var report = new StringBuilder();
        report.AppendLine("| # | Name | Size | Colors | Boxes | Mystery | Greedy win rate | Solver nodes |");
        report.AppendLine("|---|---|---|---|---|---|---|---|");

        var built = new List<(LevelData level, float wr, float target, int nodes)>();
        for (int i = 1; i <= 30; i++)
        {
            if (only != 0 && i != only) continue;
            string path = Path.Combine(inDir, $"art_{i:00}.txt");
            if (!File.Exists(path)) continue;
            var art = ReadArt(path);
            var p = ParamsFor(i, art);
            // Several independent searches; keep the layout closest to the target win rate.
            LevelData level = null; float wr = 0;
            for (int attempt = 0; attempt < 4; attempt++)
            {
                var cand = LevelGenerator.Generate(art, p, 1000 + i * 7919 + attempt * 104729, out float cwr, out int cn);
                if (level == null || Math.Abs(cwr - p.TargetWinRate) < Math.Abs(wr - p.TargetWinRate)) { level = cand; wr = cwr; }
                if (Math.Abs(wr - p.TargetWinRate) < 0.03f) break;
            }
            // Re-measure with more games for a stable number.
            wr = Solver.GreedyWinRate(level, 400, 99 + i);
            var check = Solver.Solve(level, 300000);
            if (!check.Solvable) throw new Exception($"Level {i} failed re-validation");
            built.Add((level, wr, p.TargetWinRate, check.NodesExplored));
            Console.WriteLine($"built {i} {level.name} wr={wr:0.00} target={p.TargetWinRate:0.00}");
        }

        // Guarantee a strictly rising curve: keep the tutorials first, order the rest from easiest to hardest
        // by measured win rate, then renumber.
        var tutorials = built.GetRange(0, Math.Min(2, built.Count));
        var rest = built.GetRange(tutorials.Count, built.Count - tutorials.Count);
        rest.Sort((a2, b2) => b2.wr.CompareTo(a2.wr));
        var ordered = new List<(LevelData level, float wr, float target, int nodes)>(tutorials);
        ordered.AddRange(rest);

        for (int n = 0; n < ordered.Count; n++)
        {
            var e = ordered[n];
            int id = n + 1;
            e.level.id = id;
            e.level.difficulty = (int)Math.Round((1f - e.wr) * 100f);
            File.WriteAllText(Path.Combine(outDir, $"level_{id:00}.json"), ToJson(e.level));
            int boxes = 0, myst = 0;
            foreach (var c in e.level.columns) foreach (var b in c.boxes) { boxes++; if (b.mystery) myst++; }
            string line = $"| {id} | {e.level.name} | {e.level.width}x{e.level.height} | {e.level.palette.Length} | {boxes} | {myst} | {e.wr:0.00} (target {TargetFor(id):0.00}) | {e.nodes} |";
            report.AppendLine(line);
            Console.WriteLine(line);
        }
        File.WriteAllText(Path.Combine(inDir, "report.md"), report.ToString());
        return 0;
    }

    static GenParams ParamsFor(int level, LevelData art)
    {
        int cells = art.width * art.height;
        float t = (level - 1) / 29f; // 0..1 progression
        var p = new GenParams
        {
            Columns = level <= 2 ? 3 : level <= 4 ? 4 : 5,
            Slots = 5,
            MinBox = level <= 2 ? cells / 10 : Math.Max(4, (int)(cells / 90f)),
            MaxBox = level <= 2 ? cells / 5 : Math.Max(14, Math.Min(56, (int)(cells / 24f))),
            Disorder = level <= 2 ? 0f : 12f + t * 60f,
            MergeChance = level < 4 ? 0f : Math.Min(0.9f, 0.3f + t * 0.6f),
            MergeWindow = 3 + (int)(t * 8),
            MysteryBoxes = level < 5 ? 0 : 1 + (int)(t * 12),
            TargetWinRate = TargetFor(level),
            Candidates = 200,
            ProbeGames = 40,
        };
        return p;
    }

    static LevelData ReadArt(string path)
    {
        var lines = File.ReadAllLines(path);
        var wh = lines[2].Split(' ');
        var px = lines[4].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        var pixels = new int[px.Length];
        for (int k = 0; k < px.Length; k++) pixels[k] = int.Parse(px[k], CultureInfo.InvariantCulture);
        return new LevelData
        {
            id = int.Parse(lines[0]),
            name = lines[1],
            width = int.Parse(wh[0]),
            height = int.Parse(wh[1]),
            palette = lines[3].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries),
            pixels = pixels,
        };
    }

    // JsonUtility-compatible output (plain fields, no dictionaries).
    static string ToJson(LevelData l)
    {
        var sb = new StringBuilder();
        sb.Append("{\n");
        sb.Append($"  \"id\": {l.id},\n");
        sb.Append($"  \"name\": \"{l.name}\",\n");
        sb.Append($"  \"width\": {l.width},\n  \"height\": {l.height},\n");
        sb.Append("  \"palette\": [").Append(string.Join(", ", Array.ConvertAll(l.palette, s => $"\"{s}\""))).Append("],\n");
        sb.Append("  \"pixels\": [\n");
        for (int y = 0; y < l.height; y++)
        {
            var row = new List<string>();
            for (int x = 0; x < l.width; x++) row.Add(l.pixels[y * l.width + x].ToString());
            sb.Append("    ").Append(string.Join(",", row)).Append(y < l.height - 1 ? ",\n" : "\n");
        }
        sb.Append("  ],\n");
        sb.Append($"  \"slots\": {l.slots},\n");
        sb.Append($"  \"difficulty\": {l.difficulty},\n");
        sb.Append("  \"columns\": [\n");
        for (int c = 0; c < l.columns.Length; c++)
        {
            var boxes = new List<string>();
            foreach (var b in l.columns[c].boxes)
                boxes.Add($"{{\"color\": {b.color}, \"count\": {b.count}, \"mystery\": {(b.mystery ? "true" : "false")}}}");
            sb.Append("    {\"boxes\": [").Append(string.Join(", ", boxes)).Append("]}").Append(c < l.columns.Length - 1 ? ",\n" : "\n");
        }
        sb.Append("  ]\n}\n");
        return sb.ToString();
    }
}

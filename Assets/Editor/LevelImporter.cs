using System.IO;
using System.Linq;
using PixelHive.Core;
using PixelHive.Game;
using UnityEditor;
using UnityEngine;

namespace PixelHive.EditorTools
{
    /// <summary>
    /// Turns the level generator's JSON output (Tools/levelgen/levels) into LevelAsset files and rebuilds the
    /// LevelCatalog in play order.
    /// </summary>
    public static class LevelImporter
    {
        private const string SourceDir = "Tools/levelgen/levels";
        private const string AssetDir = "Assets/Levels";
        private const string CatalogPath = "Assets/Data/LevelCatalog.asset";

        [MenuItem("Pixel Hive/Levels/Import From Generator")]
        public static void Import()
        {
            var files = Directory.GetFiles(SourceDir, "level_*.json").OrderBy(f => f).ToArray();
            if (files.Length == 0)
            {
                Debug.LogError($"[Levels] No level_*.json found in {SourceDir}");
                return;
            }

            Directory.CreateDirectory(AssetDir);
            var assets = new LevelAsset[files.Length];
            for (int i = 0; i < files.Length; i++)
            {
                var data = JsonUtility.FromJson<LevelData>(File.ReadAllText(files[i]));
                string path = $"{AssetDir}/Level_{i + 1:00}.asset";
                var asset = AssetDatabase.LoadAssetAtPath<LevelAsset>(path);
                if (asset == null)
                {
                    asset = ScriptableObject.CreateInstance<LevelAsset>();
                    asset.SetData(data);
                    AssetDatabase.CreateAsset(asset, path);
                }
                else
                {
                    asset.SetData(data);
                    EditorUtility.SetDirty(asset);
                }
                assets[i] = asset;
            }

            var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<LevelCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }
            catalog.SetLevels(assets);
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Levels] Imported {assets.Length} levels into {CatalogPath}");
        }

        public static LevelCatalog LoadCatalog() => AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);
    }
}

using System;
using PixelHive.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PixelHive.Game
{
    /// <summary>
    /// Modal popups, all built from code. Layout rules (so nothing can spill outside a panel):
    ///  - content is placed top-down from the panel's top edge (<see cref="AtTop"/>);
    ///  - buttons stack upward from a fixed bottom margin (<see cref="Buttons"/>);
    ///  - each popup computes its panel height from the content it actually contains.
    /// </summary>
    public static class Popups
    {
        private const float Margin = 56f;      // panel edge to first button
        private const float ButtonH = 124f;
        private const float ButtonGap = 26f;
        private const float RibbonClear = 110f; // space the title ribbon takes from the top of the panel

        private static float ButtonsHeight(int count) => count == 0 ? 0 : Margin + count * ButtonH + (count - 1) * ButtonGap;

        private static RectTransform Panel(Transform layer, out RectTransform root, float w, float h, string title, Color titleColor)
        {
            Sfx.Play(Sfx.Kind.Whoosh);
            var shell = UnityEngine.Object.Instantiate(PrefabLibrary.Current.popup, layer, false);
            root = shell.Rect;
            root.Fill();

            // Fade the dim in (it extends past the safe area so notch / tablet side bars are covered too).
            var dim = shell.Dim;
            Tween.Value(dim, 0.2f, k => { if (dim) dim.color = new Color(0.08f, 0.05f, 0.02f, 0.6f * k); });

            // Shrink the whole popup on short or narrow screens so it always fits (ribbon included).
            Canvas.ForceUpdateCanvases();
            float scale = Mathf.Min(1f, (root.rect.height - 120f) / h, (root.rect.width - 40f) / w);
            shell.Fit.localScale = new Vector3(scale, scale, 1f);

            var panel = shell.Panel.rectTransform;
            panel.Place(0.5f, 0.5f, w, h);
            panel.anchoredPosition = new Vector2(0, -30); // leave room for the ribbon above

            var ribbon = shell.Ribbon.rectTransform;
            ribbon.Place(0.5f, 1f, Mathf.Min(w * 0.82f, 760), 132);
            ribbon.anchoredPosition = new Vector2(0, 6);
            shell.Ribbon.color = titleColor;
            shell.Title.text = title;

            Tween.PopIn(panel, 0.4f);
            return panel;
        }

        private static void Close(RectTransform root)
        {
            if (root) UnityEngine.Object.Destroy(root.gameObject);
        }

        /// <summary>Places a rect horizontally centred with its TOP edge <paramref name="y"/> units below the panel top.</summary>
        private static RectTransform AtTop(RectTransform rt, float y, float w, float h, float x = 0)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x, -y);
            return rt;
        }

        private struct B
        {
            public string Label; public Color Color; public Icon Icon; public float Width; public Action Action;
            public B(string label, Color color, Icon icon, float width, Action action) { Label = label; Color = color; Icon = icon; Width = width; Action = action; }
        }

        /// <summary>Stacks buttons from the bottom of the panel. The first button is the TOP one (primary action).</summary>
        private static JuicyButton[] Buttons(RectTransform panel, params B[] buttons)
        {
            var made = new JuicyButton[buttons.Length];
            for (int i = 0; i < buttons.Length; i++)
            {
                var b = buttons[i];
                var btn = Ui.Button(b.Label, panel, b.Label, b.Color, b.Action, 50, b.Icon);
                var rt = (RectTransform)btn.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.sizeDelta = new Vector2(b.Width, ButtonH);
                int fromBottom = buttons.Length - 1 - i;
                rt.anchoredPosition = new Vector2(0, Margin + fromBottom * (ButtonH + ButtonGap));
                made[i] = btn;
            }
            return made;
        }

        // ------------------------------------------------------------------ victory / defeat

        public static void Victory(Transform layer, LevelData level, string reward, int stars, Action onNext, Action onHome)
        {
            float aspect = (float)level.width / level.height;
            float ph = 400, pw = ph * aspect;
            if (pw > 520) { pw = 520; ph = pw / aspect; }
            float frameH = ph + 70;

            const float starsTop = RibbonClear, starsH = 170;
            float frameTop = starsTop + starsH + 20;
            float nameTop = frameTop + frameH + 24;
            float rewardTop = nameTop + 56;
            float contentBottom = rewardTop + (reward != null ? 70 : 0) + 30;
            float h = contentBottom + ButtonsHeight(2);

            RectTransform root = null;
            var panel = Panel(layer, out root, 860, h, "Level Complete!", Art.Green);

            // Three stars pop in one by one (earned ones gold, others dim).
            for (int i = 0; i < 3; i++)
            {
                var star = Ui.Image("Star" + i, panel, i < stars ? Color.white : new Color(0.3f, 0.25f, 0.2f, 0.35f), Art.StarSprite());
                float size = i == 1 ? 170 : 130;
                AtTop(star.rectTransform, starsTop + (i == 1 ? 0 : 30), size, size, (i - 1) * 165);
                star.transform.localScale = Vector3.zero;
                var st = star.transform;
                bool earned = i < stars;
                float pitch = 1f + 0.12f * i;
                Tween.Delay(0.35f + i * 0.25f, () =>
                {
                    if (!st) return;
                    Tween.PopIn(st, 0.4f);
                    if (earned) Sfx.Play(Sfx.Kind.Star, pitch);
                });
            }

            var frame = Ui.Image("Frame", panel, Color.white, Art.Frame(), true);
            AtTop(frame.rectTransform, frameTop, pw + 70, frameH);
            var pic = Ui.Raw("Picture", frame.transform, LevelRepository.Picture(level, 6));
            pic.rectTransform.Fill().offsetMin = new Vector2(35, 33);
            pic.rectTransform.offsetMax = new Vector2(-35, -37);
            Tween.PopIn(frame.transform, 0.6f);

            AtTop(Ui.Text("Name", panel, $"\"{level.name}\" added to your Gallery", 36, Art.Ink).rectTransform, nameTop, 780, 48);
            if (reward != null)
            {
                var pill = Ui.Image("Reward", panel, Art.HoneyDark, Art.RoundedRect(30), true);
                AtTop(pill.rectTransform, rewardTop, 380, 64);
                Ui.Text("R", pill.transform, reward, 38, Color.white, TextAnchor.MiddleCenter, true).rectTransform.Fill();
                Tween.Punch(pill.transform, 0.3f, 0.5f);
            }
            Buttons(panel,
                new B("Next", Art.Green, Icon.Play, 520, () => { Close(root); onNext(); }),
                new B("Home", Art.Blue, Icon.Home, 400, () => { Close(root); onHome(); }));
        }

        public static void Defeat(Transform layer, bool canAddSlot, Action onAddSlot, Action onRestart, Action onHome)
        {
            const float beeTop = RibbonClear - 10, beeH = 190;
            const float msgTop = beeTop + beeH + 10, msgH = 190;
            int count = canAddSlot ? 3 : 2;
            float h = msgTop + msgH + 30 + ButtonsHeight(count);

            RectTransform root = null;
            var panel = Panel(layer, out root, 860, h, "Hive is full!", Art.Red);

            // A sad, dizzy bee.
            var bee = Ui.Image("SadBee", panel, Color.white, Art.BeeBody());
            AtTop(bee.rectTransform, beeTop, beeH, beeH);
            bee.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            bee.rectTransform.anchoredPosition = new Vector2(0, -(beeTop + beeH / 2f));
            var bt = bee.transform;
            Tween.Value(bt, 2.5f, k => { if (bt) bt.localRotation = Quaternion.Euler(0, 0, 160 + Mathf.Sin(k * Mathf.PI * 4) * 12); }, x => x);

            AtTop(Ui.Text("Msg", panel, "Every slot holds a crate whose colour the bees can't reach yet.\n\nTip: hold a crate to check first!", 36, Art.Ink)
                .rectTransform, msgTop, 720, msgH);

            if (canAddSlot)
                Buttons(panel,
                    new B("+1 Slot", Art.Green, Icon.Plus, 520, () => { Close(root); onAddSlot(); }),
                    new B("Retry", Art.HoneyDark, Icon.Retry, 460, () => { Close(root); onRestart(); }),
                    new B("Home", Art.Blue, Icon.Home, 400, () => { Close(root); onHome(); }));
            else
                Buttons(panel,
                    new B("Retry", Art.HoneyDark, Icon.Retry, 460, () => { Close(root); onRestart(); }),
                    new B("Home", Art.Blue, Icon.Home, 400, () => { Close(root); onHome(); }));
        }

        public static void Info(Transform layer, string title, string body, Color color, Action onOk)
        {
            const float msgH = 260;
            float h = RibbonClear + 20 + msgH + 20 + ButtonsHeight(1);
            RectTransform root = null;
            var panel = Panel(layer, out root, 820, h, title, color);
            AtTop(Ui.Text("Msg", panel, body, 42, Art.Ink).rectTransform, RibbonClear + 20, 700, msgH);
            Buttons(panel, new B("Got it", Art.Green, Icon.Check, 420, () => { Close(root); onOk?.Invoke(); }));
        }

        // ------------------------------------------------------------------ settings

        public static void Settings(Transform layer, bool inGame, Action onResume, Action onRestart, Action onHome, Action onChanged = null)
        {
            const float togglesTop = RibbonClear + 10, toggleH = 150, labelH = 44;
            float h = togglesTop + toggleH + labelH + 40 + ButtonsHeight(3);
            RectTransform root = null;
            var panel = Panel(layer, out root, 820, h, inGame ? "Paused" : "Settings", Art.HoneyDark);

            AudioToggle(panel, -240, togglesTop, () => Sfx.MusicEnabled, v => Sfx.MusicEnabled = v, Icon.Music, Icon.Mute, "Music");
            AudioToggle(panel, 0, togglesTop, () => Sfx.Enabled, v => Sfx.Enabled = v, Icon.Sound, Icon.Mute, "Sound");
            AudioToggle(panel, 240, togglesTop, () => Haptics.Enabled, v => Haptics.Enabled = v, Icon.Vibrate, Icon.Close, "Haptics");

            if (inGame)
            {
                Buttons(panel,
                    new B("Resume", Art.Green, Icon.Play, 460, () => { Close(root); onResume(); }),
                    new B("Restart", Art.HoneyDark, Icon.Retry, 460, () => { Close(root); onRestart(); }),
                    new B("Home", Art.Blue, Icon.Home, 460, () => { Close(root); onHome(); }));
                return;
            }

            JuicyButton[] made = null;
            made = Buttons(panel,
                new B(UnlockLabel(), Art.Purple, Icon.Lock, 640, () =>
                {
                    Progress.UnlockAll = !Progress.UnlockAll;
                    made[0].GetComponentInChildren<Text>().text = UnlockLabel();
                    onChanged?.Invoke();
                }),
                new B("Reset progress", Art.Red, Icon.Close, 560, () =>
                {
                    Progress.ResetAll();
                    made[1].GetComponentInChildren<Text>().text = "Progress reset";
                    onChanged?.Invoke();
                }),
                new B("Close", Art.Green, Icon.Check, 460, () => { Close(root); onResume?.Invoke(); }));
        }

        private static void AudioToggle(RectTransform panel, float x, float top, Func<bool> get, Action<bool> set, Icon on, Icon off, string label)
        {
            JuicyButton b = null;
            b = Ui.Button(label, panel, null, get() ? Art.Purple : Art.Hex("#A39889"), () =>
            {
                set(!get());
                b.GetComponent<Image>().color = get() ? Art.Purple : Art.Hex("#A39889");
                var icon = Ui.ButtonIcon(b);
                if (icon) icon.sprite = Art.IconSprite(get() ? on : off);
            }, 64, get() ? on : off);
            AtTop((RectTransform)b.transform, top, 170, 150, x);
            AtTop(Ui.Text("L", panel, label, 34, Art.Ink).rectTransform, top + 154, 220, 44, x);
        }

        private static string UnlockLabel() => Progress.UnlockAll ? "Demo: all levels ON" : "Demo: unlock all";

        // ------------------------------------------------------------------ free pick

        /// <summary>
        /// Free Pick booster: shows EVERY box in every column (like the reference game's overlay) and lets the
        /// player take any one. Callback gets (column, depth) or (-1, -1) on cancel.
        /// </summary>
        public static void FreePick(Transform layer, GameState state, BoardView board, Action<int, int> done)
        {
            var root = Ui.Rect("FreePick", layer);
            root.Fill();
            Ui.Dim(root, 0.75f);
            var title = Ui.Text("Title", root, "Tap ANY crate", 60, Color.white, TextAnchor.MiddleCenter, true);
            title.rectTransform.Place(0.5f, 0.9f, 900, 100);

            int cols = state.Columns.Count;
            int maxDepth = 1;
            foreach (var c in state.Columns) maxDepth = Mathf.Max(maxDepth, c.Count);
            Canvas.ForceUpdateCanvases();
            float areaW = root.rect.width - 60, areaH = root.rect.height * 0.62f;
            float colW = areaW / 5f;
            float boxW = colW - 16;
            float boxH = Mathf.Min(118, (areaH - 20) / maxDepth - 12);
            float rowH = boxH + 12;

            var area = Ui.Rect("Area", root);
            area.Place(0.5f, 0.5f, areaW, areaH);
            area.anchoredPosition = new Vector2(0, 40);

            for (int c = 0; c < cols; c++)
            {
                var col = state.Columns[c];
                for (int d = 0; d < col.Count; d++)
                {
                    var box = col[d];
                    var v = BoxView.Create(area, box, board.ColorOf(box.Color), boxW, boxH);
                    v.Rect.anchorMin = v.Rect.anchorMax = new Vector2(0, 1);
                    v.Rect.anchoredPosition = new Vector2(colW * c + colW / 2f + (areaW - cols * colW) / 2f, -boxH / 2f - d * rowH);
                    int cc = c, dd = d;
                    var btn = v.gameObject.AddComponent<JuicyButton>();
                    btn.OnClick = () =>
                    {
                        UnityEngine.Object.Destroy(root.gameObject);
                        done(cc, dd);
                    };
                    Tween.PopIn(v.transform, 0.2f + d * 0.03f);
                }
            }

            var cancel = Ui.Button("Cancel", root, "Cancel", Art.Red, () =>
            {
                UnityEngine.Object.Destroy(root.gameObject);
                done(-1, -1);
            }, 50, Icon.Close);
            ((RectTransform)cancel.transform).Place(0.5f, 0f, 440, ButtonH).anchoredPosition = new Vector2(0, Margin + ButtonH / 2f + 40);
        }

        // ------------------------------------------------------------------ gallery & level select

        private const int PerRow = 5;
        private const float Cell = 172;

        public static void Gallery(Transform layer)
        {
            int rows = (LevelRepository.Count + PerRow - 1) / PerRow;
            const float countTop = RibbonClear, countH = 56;
            float gridTop = countTop + countH + 16, gridH = rows * (Cell + 22);
            float h = gridTop + gridH + 20 + ButtonsHeight(1);
            RectTransform root = null;
            var panel = Panel(layer, out root, 990, h, "Gallery", Art.Blue);
            AtTop(Ui.Text("Count", panel, $"Completed {Progress.CompletedCount()} / {LevelRepository.Count}", 40, Art.Ink).rectTransform, countTop, 800, countH);

            var grid = AtTop(Ui.Rect("Grid", panel), gridTop, PerRow * Cell, gridH);
            for (int i = 1; i <= LevelRepository.Count; i++)
            {
                int k = i - 1;
                bool done = Progress.IsCompleted(i);
                var frame = Ui.Image("G" + i, grid, done ? Color.white : new Color(0.75f, 0.7f, 0.65f), Art.Frame(), true);
                frame.rectTransform.anchorMin = frame.rectTransform.anchorMax = new Vector2(0, 1);
                frame.rectTransform.sizeDelta = new Vector2(Cell - 12, Cell - 12);
                frame.rectTransform.anchoredPosition = new Vector2(k % PerRow * Cell + Cell / 2f, -(k / PerRow) * (Cell + 22) - Cell / 2f);
                if (done)
                {
                    var l = LevelRepository.Load(i);
                    var img = Ui.Raw("Pic", frame.transform, LevelRepository.Picture(l, 2));
                    float a = (float)l.width / l.height;
                    img.rectTransform.Place(0.5f, 0.5f, a >= 1 ? 104 : 104 * a, a >= 1 ? 104 / a : 104);
                    frame.raycastTarget = true;
                    var btn = frame.gameObject.AddComponent<JuicyButton>();
                    btn.OnClick = () => ShowPicture(layer, l);
                }
                else Ui.IconImage(frame.transform, Icon.Lock, new Color(0.55f, 0.45f, 0.35f), 56);
                Ui.Text("N", frame.transform, i.ToString(), 26, Art.Ink).rectTransform.Place(0.5f, 0f, 120, 30).anchoredPosition = new Vector2(0, -14);
                Tween.PopIn(frame.transform, 0.25f + k * 0.01f);
            }
            Buttons(panel, new B("Close", Art.Green, Icon.Check, 420, () => Close(root)));
        }

        private static void ShowPicture(Transform layer, LevelData l)
        {
            float aspect = (float)l.width / l.height;
            float ph = 620, pw = ph * aspect;
            if (pw > 720) { pw = 720; ph = pw / aspect; }
            float frameTop = RibbonClear + 10;
            float h = frameTop + ph + 70 + 30 + ButtonsHeight(1);
            RectTransform root = null;
            var panel = Panel(layer, out root, 900, h, l.name, Art.HoneyDark);
            var frame = Ui.Image("Frame", panel, Color.white, Art.Frame(), true);
            AtTop(frame.rectTransform, frameTop, pw + 70, ph + 70);
            var pic = Ui.Raw("Picture", frame.transform, LevelRepository.Picture(l, 8));
            pic.rectTransform.Fill().offsetMin = new Vector2(35, 33);
            pic.rectTransform.offsetMax = new Vector2(-35, -37);
            Buttons(panel, new B("Close", Art.Green, Icon.Check, 420, () => Close(root)));
        }

        public static void LevelSelect(Transform layer, Action<int> onPick)
        {
            int rows = (LevelRepository.Count + PerRow - 1) / PerRow;
            float gridTop = RibbonClear + 20, gridH = rows * Cell;
            float h = gridTop + gridH + 20 + ButtonsHeight(1);
            RectTransform root = null;
            var panel = Panel(layer, out root, 990, h, "Levels", Art.Green);
            var grid = AtTop(Ui.Rect("Grid", panel), gridTop, PerRow * Cell, gridH);
            int highest = Progress.HighestLevel;
            for (int i = 1; i <= LevelRepository.Count; i++)
            {
                int k = i - 1, id = i;
                bool open = Progress.UnlockAll || i <= highest;
                bool done = Progress.IsCompleted(i);
                var color = done ? Art.Green : open ? Art.HoneyDark : Art.Hex("#A39889");
                var b = Ui.Button("L" + i, grid, open ? i.ToString() : null, color, () =>
                {
                    if (!open) { Sfx.Play(Sfx.Kind.Error); return; }
                    Close(root);
                    onPick(id);
                }, 54, open ? (Icon?)null : Icon.Lock);
                var rt = (RectTransform)b.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
                rt.sizeDelta = new Vector2(Cell - 22, Cell - 22);
                rt.anchoredPosition = new Vector2(k % PerRow * Cell + Cell / 2f, -(k / PerRow) * Cell - Cell / 2f);
                if (done)
                {
                    var star = Ui.Image("Done", rt, Color.white, Art.StarSprite());
                    star.rectTransform.Place(1f, 1f, 56, 56).anchoredPosition = new Vector2(-10, -10);
                }
                Tween.PopIn(rt, 0.25f + k * 0.01f);
            }
            Buttons(panel, new B("Close", Art.Blue, Icon.Check, 420, () => Close(root)));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// Presenter for one level. Owns the pure <see cref="GameState"/>, drives it in real time (each slot sends
    /// one bee per tick while its colour is reachable) and maps its events onto the views.
    ///
    ///   GameState (Core, no Unity)  --events-->  GameController  --calls-->  BoardView / SlotsView / GridView /
    ///                                                ^                        BoosterBar / FeedbackView / Swarm
    ///                                          input & bee callbacks
    /// </summary>
    public sealed class GameController : MonoBehaviour, IBeeListener
    {
        private static float DispatchInterval => GameConfig.Current.dispatchInterval; // spacing of the bee conga line
        private static float HoldThreshold => GameConfig.Current.holdToPreview;

        private App _app;
        private int _levelId;
        private LevelData _level;
        private GameState _state;
        private GameLayout _layout;
        private RectTransform _root, _popups, _hive;

        private BoardView _board;
        private SlotsView _slots;
        private HudView _hud;
        private Fx _fx;
        private RectTransform[] _clouds;
        private float _cloudWrap;
        private GridView _grid;
        private FeedbackView _feedback;
        private Swarm _swarm;

        private readonly Dictionary<Box, BoxView> _views = new Dictionary<Box, BoxView>();
        private readonly float[] _slotTimers = new float[GameState.MaxSlots];
        private Func<Box, BoxView> _viewOf;
        private Vector3 _hiveWorld;
        private float _laneLeftX, _laneRightX, _laneTopY, _laneBottomY;
        private int _grabbed, _delivered, _totalPixels, _boostersUsed;

        private bool _ended, _paused, _busy;
        private BoxView _pressed;
        private float _pressTime = -1;
        private bool _previewing;
        private readonly System.Random _rng = new System.Random();

        public static GameController Create(App app, Transform parent, int levelId)
        {
            var rt = Ui.Rect("Game", parent).Fill();
            var c = rt.gameObject.AddComponent<GameController>();
            c._app = app;
            c._root = rt;
            c._levelId = levelId;
            c.Build();
            return c;
        }

        // ================================================================ build

        private void Build()
        {
            _level = LevelRepository.Load(_levelId);
            _state = new GameState(_level);
            _state.BoxSlotted += OnBoxSlotted;
            _state.BeeDispatched += OnBeeDispatched;
            _state.BoxCompleted += OnBoxCompleted;
            _state.BoxRevealed += OnBoxRevealed;
            _viewOf = ViewOf;

            Canvas.ForceUpdateCanvases();
            _layout = new GameLayout(_root.rect.width, _root.rect.height);

            BuildBackground();
            _hud = HudView.Create(_root, _layout, _levelId, _level.name, OpenSettings, () => _app.StartLevel(_levelId));
            _totalPixels = _state.Board.Remaining;

            var boardArea = Ui.Rect("BoardArea", _root).BottomBand(_layout.BoardBottom, _layout.BoardTop - _layout.BoardBottom, 40);
            _board = BoardView.Create(boardArea, _level, _state.Board);

            _hive = Ui.Image("Hive", _root, Color.white, Art.Hive()).rectTransform.BottomCenter(_layout.HiveY - 8, 200, 156);
            _hive.pivot = new Vector2(0.5f, 0f);

            _slots = SlotsView.Create(_root, _layout);
            _slots.Relayout(_state.ActiveSlots, _layout.BoxW);

            _grid = GridView.Create(_root, _layout);
            for (int c = 0; c < _state.Columns.Count; c++)
                foreach (var box in _state.Columns[c]) CreateView(box, _grid.Content);
            _grid.Layout(_state, _viewOf, false);

            BoosterBar.Create(_root, _layout, _levelId, UseBooster);

            // Bees and particles move every frame: give each its own sub-canvas so the static UI never re-batches.
            var beeLayer = Ui.Rect("Bees", _root).Fill();
            beeLayer.gameObject.AddComponent<Canvas>();
            _fx = Fx.Create(_root);

            _popups = Ui.Rect("Popups", _root).Fill();
            _feedback = FeedbackView.Create(_popups, _layout);

            Canvas.ForceUpdateCanvases();
            _swarm = new Swarm(beeLayer, this);
            ComputeLanes();

            ShowIntro();
        }

        /// <summary>
        /// Called by <see cref="App"/> when the screen size changes mid-level. The stage layout is fixed, so only
        /// the full-screen scenery and the world-space bee lanes need refreshing.
        /// </summary>
        public void OnScreenChanged()
        {
            _app.ClearBackdrop();
            BuildBackground();
            _swarm.RefreshScale();
            ComputeLanes();
        }

        /// <summary>Scenery goes on the app's full-screen backdrop so wide screens are filled edge to edge.</summary>
        private void BuildBackground()
        {
            var back = _app.Backdrop;
            Canvas.ForceUpdateCanvases();
            float fullW = back.rect.width;

            Ui.Raw("Sky", back, Art.SkyTexture()).rectTransform.Fill();

            _clouds = new RectTransform[3];
            for (int i = 0; i < _clouds.Length; i++)
            {
                var c = Clouds.Spawn(back, new Color(1, 1, 1, 0.9f));
                float w = 260 - i * 50;
                _clouds[i] = c.rectTransform;
                _clouds[i].anchorMin = _clouds[i].anchorMax = new Vector2(0, 1);
                _clouds[i].sizeDelta = new Vector2(w, w / 2);
                _clouds[i].anchoredPosition = new Vector2(150 + i * fullW / 3f, -_layout.HudH - 40 - i * 90);
            }
            _cloudWrap = fullW + 200;

            float groundTop = _app.BackdropY(_layout.BoardBottom + 34);
            Ui.Image("Hills", back, Color.white, Art.Hills()).rectTransform.BottomBand(groundTop - 10, 200);
            var dirt = Ui.Raw("Dirt", back, Art.DirtTexture());
            dirt.rectTransform.BottomBand(0, groundTop);
            dirt.uvRect = new Rect(0, 0, fullW / 160f, groundTop / 160f);
            Ui.Image("Grass", back, Color.white, Art.GrassEdge()).rectTransform.BottomBand(groundTop - 28, 56);
        }

        /// <summary>Bees march up the left or right edge of the frame, then turn into the picture.</summary>
        private void ComputeLanes()
        {
            var corners = new Vector3[4];
            _board.PictureCorners(corners);
            float s = _swarm.WorldScale;
            _laneLeftX = corners[0].x - 6 * s;
            _laneRightX = corners[2].x + 6 * s;
            _laneTopY = corners[0].y - 24 * s;
            _laneBottomY = _slots.Rect.position.y + (_layout.SlotH + 26) * s; // just above the slot row
            _hiveWorld = _hive.position + new Vector3(0, 38 * s, 0);
        }

        private BoxView ViewOf(Box box) => _views.TryGetValue(box, out var v) ? v : CreateView(box, _grid.Content);

        private BoxView CreateView(Box box, Transform parent)
        {
            var v = BoxView.Create(parent, box, _board.ColorOf(box.Color), _layout.BoxW, _layout.BoxH);
            Ui.OnPress(v.gameObject, () => OnPress(v), () => OnRelease(v));
            _views[box] = v;
            return v;
        }

        // ================================================================ loop

        private void Update()
        {
            if (_pressed != null && !_previewing && Time.unscaledTime - _pressTime > HoldThreshold)
                BeginPreview(_pressed);

            for (int i = 0; i < _clouds.Length && !Perf.Lite; i++) // decorative: frozen in Lite mode
            {
                var p = _clouds[i].anchoredPosition;
                p.x += Time.deltaTime * (14f + i * 6f);
                if (p.x > _cloudWrap) p.x = -200;
                _clouds[i].anchoredPosition = p;
            }

            float speed = Time.realtimeSinceStartup < Progress.SpeedEndsAt ? Boosters.SpeedMultiplier : 1f;
            Bee.SpeedMultiplier = _paused ? 0f : speed; // bees freeze while a menu is open
            if (_paused) return;

            float dt = Time.deltaTime * speed;
            for (int s = 0; s < _state.ActiveSlots; s++)
            {
                var box = _state.Slots[s];
                if (box == null) continue;
                bool can = _state.CanDispatch(s);
                _views[box].SetSleeping(!can);
                _slotTimers[s] -= dt;
                if (can && _slotTimers[s] <= 0)
                {
                    _slotTimers[s] = DispatchInterval;
                    _state.Dispatch(s); // -> OnBeeDispatched (and OnBoxCompleted for the last bee)
                }
            }

            if (_ended || _swarm.InFlight > 0) return;
            if (_state.IsWon) Win();
            else if (_state.IsLost) Lose();
        }

        // ================================================================ GameState events -> views

        private void OnBoxSlotted(int column, int slot, Box box)
        {
            Sfx.Play(Sfx.Kind.Slot);
            var v = ViewOf(box);
            v.SetDimmed(false);
            v.Refresh();
            _slots.Seat(v, slot, _layout.BoxH, true);
            var landAt = _slots.SlotWorld(slot);
            Tween.Delay(0.2f, () => { if (_fx) _fx.Burst(landAt, Art.Cream, 6, Art.Circle(), 260, 22, 0.35f, -300f); });
            _slotTimers[slot] = GameConfig.Current.firstBeeDelay; // let the crate land before the first bee leaves
        }

        private void OnBeeDispatched(int slot, Box box, int cell)
        {
            var v = _views[box];
            v.Refresh();
            var from = _slots.SlotWorld(slot);
            var pixel = _board.CellWorld(cell);
            bool left = from.x < (_laneLeftX + _laneRightX) * 0.5f || (Mathf.Abs(from.x - (_laneLeftX + _laneRightX) * 0.5f) < 1f && pixel.x < from.x);
            float laneX = left ? _laneLeftX : _laneRightX;
            _swarm.Send(from, new Vector3(laneX, _laneBottomY, 0), new Vector3(laneX, _laneTopY, 0), pixel, _hiveWorld, _board.ColorOf(box.Color), cell);
        }

        private void OnBoxCompleted(int slot, Box box)
        {
            var v = _views[box];
            _views.Remove(box);
            Sfx.Play(Sfx.Kind.BoxDone);
            var c = _board.ColorOf(box.Color);
            _fx.Burst(v.transform.position, c, 10, Art.HexSprite(), 520, 30, 0.6f, -900f);
            _fx.Burst(v.transform.position, Color.white, 4, Art.Sparkle(), 300, 44, 0.5f, 0f);
            Tween.ScaleTo(v.transform, 0f, 0.25f, Tween.InBack, () => { if (v) Destroy(v.gameObject); });
        }

        private void OnBoxRevealed(int column, Box box)
        {
            if (_views.TryGetValue(box, out var v)) v.Reveal();
        }

        void IBeeListener.OnBeeGrab(int cell, Vector3 world)
        {
            _board.RemoveCell(cell);
            _grabbed++;
            _hud.SetProgress((float)_grabbed / _totalPixels);
            _fx.Burst(world, _board.ColorOf(_level.pixels[cell]), 3, Art.Square(), 240, 12, 0.4f, -900f);
            Sfx.Play(Sfx.Kind.Pick);
        }

        void IBeeListener.OnBeeDeliver()
        {
            _delivered++;
            Sfx.BeeHome();
            Haptics.Tick();
            Sfx.Deliver((float)_delivered / _totalPixels);
            Tween.Punch(_hive, 0.06f, 0.18f);
            if (_delivered % 3 == 0) _fx.Burst(_hiveWorld, Art.Honey, 2, Art.Sparkle(), 160, 30, 0.45f, 200f);
        }

        // ================================================================ input

        private void OnPress(BoxView v)
        {
            if (_ended || _paused || _busy) return;
            _pressed = v;
            _pressTime = Time.unscaledTime;
        }

        private void OnRelease(BoxView v)
        {
            if (_pressed != v) return;
            bool wasPreview = _previewing;
            EndPreview();
            _pressed = null;
            if (!wasPreview && !_ended && !_paused && !_busy) TryTap(v);
        }

        private void TryTap(BoxView v)
        {
            int col = ColumnOf(v.Box, out int depth);
            if (col < 0) return; // slotted crates: tap does nothing (hold still previews)
            if (depth > 0) { Reject(v, "Only the front crate can be picked"); return; }
            if (_state.FreeSlot() < 0) { Reject(v, "All slots are busy!"); return; }
            _feedback.HideHand();
            Haptics.Light();
            _state.Tap(col);
            _grid.Layout(_state, _viewOf, true);
        }

        private void Reject(BoxView v, string msg)
        {
            Sfx.Play(Sfx.Kind.Error);
            Shake(v.Rect);
            _feedback.Toast(msg);
        }

        private int ColumnOf(Box box, out int depth)
        {
            for (int c = 0; c < _state.Columns.Count; c++)
            {
                int i = _state.Columns[c].IndexOf(box);
                if (i >= 0) { depth = i; return c; }
            }
            depth = -1;
            return -1;
        }

        /// <summary>
        /// Improvement over the reference game: hold any crate to light up the pixels its bees can reach right
        /// now, with a "reachable / needed" readout. Same rule data the game uses, so it never lies.
        /// </summary>
        private void BeginPreview(BoxView v)
        {
            _previewing = true;
            if (v.Box.Mystery && !v.Box.Revealed)
            {
                _feedback.Toast("Mystery crate: its colour shows when it reaches the front", 999f);
                return;
            }
            _board.Highlight(v.Box.Color);
            int exposed = _state.Board.ExposedCount(v.Box.Color);
            string verdict = exposed >= v.Box.Remaining ? "can finish now" : exposed == 0 ? "would wait" : "would partly wait";
            _feedback.Toast($"{exposed} reachable / {v.Box.Remaining} needed  ({verdict})", 999f);
            Tween.ScaleTo(v.transform, 1.08f, 0.12f);
        }

        private void EndPreview()
        {
            if (!_previewing) return;
            _previewing = false;
            _board.Highlight(-1);
            _feedback.HideToast();
            if (_pressed) Tween.ScaleTo(_pressed.transform, 1f, 0.12f);
        }

        // ================================================================ end of level

        private void Win()
        {
            _ended = true;
            Sfx.Play(Sfx.Kind.Win);
            Progress.MarkCompleted(_levelId);
            Progress.HighestLevel = Mathf.Min(LevelRepository.Count, _levelId + 1);
            int next = Mathf.Min(LevelRepository.Count, _levelId + 1);
            Progress.CurrentLevel = next;

            string reward = null;
            for (int k = 0; k < 4; k++) // +1 of a rotating, already-unlocked booster
            {
                var b = (BoosterType)((_levelId + k) % 4);
                if (!Progress.IsBoosterUnlocked(b, _levelId)) continue;
                Progress.SetBoosterCount(b, Progress.BoosterCount(b) + 1);
                reward = $"+1 {Boosters.Names[(int)b]}";
                break;
            }

            bool last = _levelId >= LevelRepository.Count;
            int stars = Mathf.Clamp(3 - _boostersUsed, 1, 3);
            _board.PlayWinShine();
            _fx.Confetti(90, new[] { Art.Honey, Art.Red, Art.Blue, Art.Green, Art.Purple, Color.white });
            Tween.Delay(1.1f, () => { if (this) Popups.Victory(_popups, _level, reward, stars,
                onNext: () => { if (last) _app.ShowMenu(); else _app.StartLevel(next); },
                onHome: _app.ShowMenu); });
        }

        private void Lose()
        {
            _ended = true;
            Sfx.Play(Sfx.Kind.Lose);
            bool canAddSlot = _state.ActiveSlots < GameState.MaxSlots
                              && Progress.IsBoosterUnlocked(BoosterType.AddSlot, _levelId)
                              && Progress.BoosterCount(BoosterType.AddSlot) > 0;
            Popups.Defeat(_popups, canAddSlot,
                onAddSlot: () => { _ended = false; UseBooster(BoosterType.AddSlot); },
                onRestart: () => _app.StartLevel(_levelId),
                onHome: _app.ShowMenu);
        }

        // ================================================================ boosters

        private void UseBooster(BoosterType type)
        {
            if (_busy || (_ended && type != BoosterType.AddSlot)) return;
            if (!Progress.IsBoosterUnlocked(type, _levelId)) { _feedback.Toast($"Unlocks at level {Boosters.UnlockLevel[(int)type]}"); return; }
            if (Progress.BoosterCount(type) <= 0) { Sfx.Play(Sfx.Kind.Error); _feedback.Toast("None left. Win levels to earn more!"); return; }

            switch (type)
            {
                case BoosterType.AddSlot:
                    if (!_state.AddSlot()) { _feedback.Toast("Maximum slots reached"); return; }
                    _slots.Relayout(_state.ActiveSlots, _layout.BoxW);
                    for (int s = 0; s < _state.ActiveSlots; s++)
                        if (_state.Slots[s] != null) _slots.Seat(_views[_state.Slots[s]], s, _layout.BoxH, false);
                    Spend(type);
                    break;

                case BoosterType.Speed:
                    Progress.SpeedEndsAt = Mathf.Max(Progress.SpeedEndsAt, Time.realtimeSinceStartup) + Boosters.SpeedDuration;
                    Spend(type);
                    break;

                case BoosterType.FreePick:
                    if (_state.FreeSlot() < 0) { _feedback.Toast("Free a slot first"); return; }
                    _paused = true;
                    Popups.FreePick(_popups, _state, _board, (col, depth) =>
                    {
                        _paused = false;
                        if (col < 0) return; // cancelled: not charged
                        _state.FreePick(col, depth);
                        _grid.Layout(_state, _viewOf, true);
                        Spend(type);
                    });
                    break;

                case BoosterType.Shuffle:
                    if (_state.GridBoxCount() < 2) { _feedback.Toast("Nothing to shuffle"); return; }
                    ShuffleAsync();
                    break;
            }
        }

        private void Spend(BoosterType type)
        {
            Progress.SetBoosterCount(type, Progress.BoosterCount(type) - 1);
            _boostersUsed++;
            Sfx.Play(Sfx.Kind.Booster);
            _fx.Burst(_hiveWorld, Boosters.Colors[(int)type], 14, Art.Sparkle(), 700, 40, 0.7f, 0f);
        }

        /// <summary>
        /// Shuffle that never deals a dead end. Candidate seeds are checked by the solver on a background
        /// thread (Core is plain C#, so it's thread-safe on a cloned state); bees keep flying meanwhile.
        /// </summary>
        private async void ShuffleAsync()
        {
            _busy = true;
            var snapshot = _state.Clone();
            int[] seeds = new int[12];
            for (int i = 0; i < seeds.Length; i++) seeds[i] = _rng.Next();
            int chosen = seeds[0];
            try
            {
                chosen = await Task.Run(() =>
                {
                    foreach (int seed in seeds)
                    {
                        var copy = snapshot.Clone();
                        copy.Shuffle(new System.Random(seed));
                        if (Solver.Solve(copy, 6000).Solvable) return seed;
                    }
                    return seeds[0];
                });
            }
            catch (Exception e) { Debug.LogException(e); }

            _busy = false;
            if (this == null || _ended) return; // screen closed while solving
            _state.Shuffle(new System.Random(chosen));
            foreach (var col in _state.Columns)
                foreach (var b in col) ViewOf(b).Refresh();
            _grid.Layout(_state, _viewOf, true);
            Spend(BoosterType.Shuffle);
        }

        // ================================================================ misc

        private void OpenSettings()
        {
            if (_ended) return;
            _paused = true;
            Popups.Settings(_popups, inGame: true,
                onResume: () => _paused = false,
                onRestart: () => _app.StartLevel(_levelId),
                onHome: _app.ShowMenu);
        }

        private static readonly Dictionary<int, string> Hints = new Dictionary<int, string>
        {
            { 1, "Tap a crate! Its bees eat matching pixels, starting from the bottom." },
            { 2, "Bees can only reach pixels touching the eaten area." },
            { 3, "Crates wait in the slots until their colour is reachable. Don't fill all 5!" },
            { 4, "Tip: press and HOLD a crate to see which pixels its bees can reach." },
        };

        private bool HasMystery()
        {
            foreach (var col in _level.columns) foreach (var b in col.boxes) if (b.mystery) return true;
            return false;
        }

        private void ShowIntro()
        {
            _board.PlayIntro();
            Tween.PopIn(_hive, 0.5f);
            // Crates drop into the tray one after another.
            for (int c = 0; c < _state.Columns.Count; c++)
                for (int i = 0; i < _state.Columns[c].Count && i < GameLayout.VisibleRows + 1; i++)
                {
                    var t = _views[_state.Columns[c][i]].transform;
                    t.localScale = Vector3.zero;
                    float delay = 0.15f + i * 0.09f + c * 0.04f;
                    Tween.Delay(delay, () => { if (t) Tween.PopIn(t, 0.35f); });
                }

            if (Hints.TryGetValue(_levelId, out var hint)) _feedback.Hint(hint, 8f);
            else if (HasMystery() && PlayerPrefs.GetInt("hintMystery", 0) == 0)
            {
                // Taught the first time a level actually contains a mystery crate.
                PlayerPrefs.SetInt("hintMystery", 1);
                _feedback.Hint("Mystery crates (?) show their colour when they reach the front.", 8f);
            }
            if (_levelId == 1 && _state.Front(0) != null) _feedback.ShowHand(_views[_state.Front(0)].transform.position);

            // Introduce boosters one at a time, on the level they unlock.
            for (int i = 0; i < 4; i++)
            {
                var type = (BoosterType)i;
                if (!Progress.IsBoosterUnlocked(type, _levelId) || Progress.BoosterIntroduced(type)) continue;
                Progress.MarkIntroduced(type);
                Tween.Delay(0.4f, () =>
                {
                    if (!this) return;
                    _paused = true;
                    Popups.Info(_popups, "New booster!", $"{Boosters.Names[(int)type]}\n\n{Boosters.Blurb[(int)type]}",
                        Boosters.Colors[(int)type], () => _paused = false);
                });
                break;
            }
        }

        private static void Shake(RectTransform t)
        {
            var basePos = t.anchoredPosition;
            Tween.Value(t, 0.3f, k =>
            {
                if (t) t.anchoredPosition = basePos + new Vector2(Mathf.Sin(k * 40f) * (1 - k) * 14f, 0);
            }, x => x, () => { if (t) t.anchoredPosition = basePos; });
        }

        private void OnDestroy() => Bee.SpeedMultiplier = 1f;
    }
}

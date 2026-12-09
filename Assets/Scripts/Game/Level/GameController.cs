using System.Collections.Generic;
using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// Presenter for one level (root of the GameScreen prefab). Owns the pure <see cref="GameState"/>, drives
    /// it in real time (each slot sends one bee per tick while its colour is reachable) and maps its events
    /// onto the views. Input, boosters and the level flow are delegated.
    ///
    ///   GameState (Core) --events--> GameController --calls--> Board / Slots / Grid / Hud / Fx / Swarm
    ///                                  ^   |
    ///          bee callbacks ----------+   +--> CrateInput, BoosterController, LevelFlow
    /// </summary>
    public sealed class GameController : MonoBehaviour, IBeeListener
    {
        [SerializeField] private HudView _hud;
        [SerializeField] private BoardView _board;
        [SerializeField] private RectTransform _hive;
        [SerializeField] private SlotsView _slots;
        [SerializeField] private GridView _grid;
        [SerializeField] private BoosterBar _boosterBar;
        [SerializeField] private RectTransform _beeLayer;
        [SerializeField] private Fx _fx;
        [SerializeField] private RectTransform _popupLayer;
        [SerializeField] private FeedbackView _feedback;

        private App _app;
        private GameServices _services;
        private LevelSession _session;
        private GameState _state;
        private GameLayout _layout;
        private Scenery _scenery;
        private Swarm _swarm;
        private CrateInput _input;
        private BoosterController _boosters;
        private LevelFlow _flow;

        private readonly Dictionary<Box, BoxView> _views = new Dictionary<Box, BoxView>();
        private readonly float[] _slotTimers = new float[GameState.MaxSlots];
        private float _dispatchInterval;
        private float _laneLeftX, _laneRightX, _laneTopY, _laneBottomY;
        private int _grabbed, _delivered, _totalPixels;

        public void Init(App app, GameServices services, int levelId)
        {
            _app = app;
            _services = services;
            _dispatchInterval = services.Config.dispatchInterval;

            var level = services.Levels.Get(levelId);
            _state = new GameState(level);
            _state.BoxSlotted += OnBoxSlotted;
            _state.BeeDispatched += OnBeeDispatched;
            _state.BoxCompleted += OnBoxCompleted;
            _state.BoxRevealed += OnBoxRevealed;
            _totalPixels = _state.Board.Remaining;

            Canvas.ForceUpdateCanvases();
            var root = (RectTransform)transform;
            _layout = new GameLayout(root.rect.width, root.rect.height);

            _session = new LevelSession(services, levelId, level, _state, _layout)
            {
                Board = _board,
                Slots = _slots,
                Grid = _grid,
                Feedback = _feedback,
                Fx = _fx,
                Popups = new PopupLayer(_popupLayer, services),
                ViewOf = ViewOf,
            };
            _input = new CrateInput(_session);
            _boosters = new BoosterController(_session);
            _flow = new LevelFlow(_session, _boosters, app);

            _scenery = Instantiate(services.Prefabs.gameScenery, app.Backdrop, false);
            _scenery.Init(services.Quality);
            LayoutScenery();

            _hud.Bind(levelId, level.name, _flow.OpenPause, () => app.StartLevel(levelId));
            _board.Bind(level, _state.Board, services.Quality);
            _slots.Init(services.Prefabs.slot);
            _slots.Relayout(_state.ActiveSlots, _layout.BoxW);
            _grid.Init(_layout);
            foreach (var column in _state.Columns)
                foreach (var box in column) CreateView(box);
            _grid.Layout(_state, ViewOf, false);
            _boosterBar.Bind(services.Progress, levelId, _boosters.Use);
            _fx.Init(services.Prefabs.particle, services.Quality);
            Ui.BindButtons(this, services.Feedback);

            Canvas.ForceUpdateCanvases();
            _swarm = new Swarm(_beeLayer, this, services.Prefabs.bee, services.Config.beeSpeed);
            ComputeLanes();

            PlayIntro();
            _flow.Begin();
        }

        /// <summary>The stage layout is fixed, so a new screen size only affects the scenery and bee lanes.</summary>
        public void OnScreenChanged()
        {
            LayoutScenery();
            _swarm.RefreshScale();
            ComputeLanes();
        }

        private void LayoutScenery()
        {
            _scenery.SpreadClouds(_layout.HudH + 40);
            _scenery.SetGround(_app.BackdropY(_layout.BoardBottom + 34));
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
            _session.HiveWorld = _hive.position + new Vector3(0, 38 * s, 0);
        }

        private BoxView ViewOf(Box box) => _views.TryGetValue(box, out var v) ? v : CreateView(box);

        private BoxView CreateView(Box box)
        {
            var v = BoxView.Create(_services.Prefabs.crate, _grid.Content, box, _board.ColorOf(box.Color), _layout.BoxW, _layout.BoxH);
            _input.Attach(v);
            _views[box] = v;
            return v;
        }

        private void PlayIntro()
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
        }

        private void Update()
        {
            _input.Tick();

            float speed = _boosters.SpeedMultiplier;
            _swarm.SpeedMultiplier = _session.Paused ? 0f : speed;
            if (_session.Paused) return;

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
                    _slotTimers[s] = _dispatchInterval;
                    _state.Dispatch(s); // -> OnBeeDispatched (and OnBoxCompleted for the last bee)
                }
            }

            if (_session.Ended || _swarm.InFlight > 0) return;
            if (_state.IsWon) _flow.Win();
            else if (_state.IsLost) _flow.Lose();
        }

        // ---------------------------------------------------------------- GameState events

        private void OnBoxSlotted(int column, int slot, Box box)
        {
            _services.Audio.Play(Sound.Slot);
            var v = ViewOf(box);
            v.SetDimmed(false);
            v.Refresh();
            _slots.Seat(v, slot, _layout.BoxH, true);
            var landAt = _slots.SlotWorld(slot);
            var dust = _services.Art.circle;
            Tween.Delay(0.2f, () => { if (_fx) _fx.Burst(landAt, Palette.Cream, 6, dust, 260, 22, 0.35f, -300f); });
            _slotTimers[slot] = _services.Config.firstBeeDelay; // let the crate land before the first bee leaves
        }

        private void OnBeeDispatched(int slot, Box box, int cell)
        {
            var v = _views[box];
            v.Refresh();
            var from = _slots.SlotWorld(slot);
            var pixel = _board.CellWorld(cell);
            float mid = (_laneLeftX + _laneRightX) * 0.5f;
            bool left = from.x < mid || (Mathf.Abs(from.x - mid) < 1f && pixel.x < from.x);
            float laneX = left ? _laneLeftX : _laneRightX;
            _swarm.Send(from, new Vector3(laneX, _laneBottomY, 0), new Vector3(laneX, _laneTopY, 0), pixel,
                _session.HiveWorld, _board.ColorOf(box.Color), cell);
        }

        private void OnBoxCompleted(int slot, Box box)
        {
            var v = _views[box];
            _views.Remove(box);
            _services.Audio.Play(Sound.BoxDone);
            var c = _board.ColorOf(box.Color);
            _fx.Burst(v.transform.position, c, 10, _services.Art.hex, 520, 30, 0.6f, -900f);
            _fx.Burst(v.transform.position, Color.white, 4, _services.Art.sparkle, 300, 44, 0.5f, 0f);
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
            _fx.Burst(world, _board.ColorOf(_session.Level.pixels[cell]), 3, _services.Art.square, 240, 12, 0.4f, -900f);
            _services.Audio.Play(Sound.Pick);
        }

        void IBeeListener.OnBeeDeliver()
        {
            _delivered++;
            _services.Audio.BeeHome();
            _services.Haptics.Tick();
            _services.Audio.Deliver((float)_delivered / _totalPixels);
            Tween.Punch(_hive, 0.06f, 0.18f);
            if (_delivered % 3 == 0) _fx.Burst(_session.HiveWorld, Palette.Honey, 2, _services.Art.sparkle, 160, 30, 0.45f, 200f);
        }
    }
}

using System;
using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>
    /// State and views of the level being played, shared by <see cref="GameController"/> and the helpers it
    /// delegates to (<see cref="CrateInput"/>, <see cref="BoosterController"/>, <see cref="LevelFlow"/>).
    /// </summary>
    public sealed class LevelSession
    {
        public LevelSession(GameServices services, int levelId, LevelData level, GameState state, GameLayout layout)
        {
            Services = services;
            LevelId = levelId;
            Level = level;
            State = state;
            Layout = layout;
        }

        public GameServices Services { get; }
        public int LevelId { get; }
        public LevelData Level { get; }
        public GameState State { get; }
        public GameLayout Layout { get; }

        public BoardView Board { get; set; }
        public SlotsView Slots { get; set; }
        public GridView Grid { get; set; }
        public FeedbackView Feedback { get; set; }
        public Fx Fx { get; set; }
        public PopupLayer Popups { get; set; }
        public Func<Box, BoxView> ViewOf { get; set; }
        public Vector3 HiveWorld { get; set; }

        /// <summary>Win or lose screen is up.</summary>
        public bool Ended { get; set; }
        /// <summary>A menu is open: bees freeze and input is ignored.</summary>
        public bool Paused { get; set; }
        /// <summary>A shuffle is being solved in the background.</summary>
        public bool Busy { get; set; }
        public int BoostersUsed { get; set; }

        /// <summary>False once the level's screen has been destroyed (for delayed callbacks).</summary>
        public bool IsAlive => Board != null;

        public bool AcceptsInput => !Ended && !Paused && !Busy;
    }
}

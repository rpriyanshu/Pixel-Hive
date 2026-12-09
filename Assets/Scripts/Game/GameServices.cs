namespace PixelHive.Game
{
    /// <summary>
    /// Everything a screen needs, built once by <see cref="App"/> and handed down explicitly. Screens pass
    /// on only the parts their views use.
    /// </summary>
    public sealed class GameServices
    {
        public GameServices(GameConfig config, ArtLibrary art, PrefabLibrary prefabs, LevelCatalog levels,
            AudioPlayer audio, Haptics haptics, QualityMonitor quality, PlayerProgress progress)
        {
            Config = config;
            Art = art;
            Prefabs = prefabs;
            Levels = levels;
            Audio = audio;
            Haptics = haptics;
            Quality = quality;
            Progress = progress;
            Feedback = new UiFeedback(audio, haptics);
        }

        public GameConfig Config { get; }
        public ArtLibrary Art { get; }
        public PrefabLibrary Prefabs { get; }
        public LevelCatalog Levels { get; }
        public AudioPlayer Audio { get; }
        public Haptics Haptics { get; }
        public QualityMonitor Quality { get; }
        public PlayerProgress Progress { get; }
        public UiFeedback Feedback { get; }
    }
}

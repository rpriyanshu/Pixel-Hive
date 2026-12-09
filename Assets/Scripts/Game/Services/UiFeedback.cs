namespace PixelHive.Game
{
    /// <summary>Click / error feedback shared by every button: a sound plus a light haptic.</summary>
    public sealed class UiFeedback
    {
        private readonly AudioPlayer _audio;
        private readonly Haptics _haptics;

        public UiFeedback(AudioPlayer audio, Haptics haptics)
        {
            _audio = audio;
            _haptics = haptics;
        }

        public void Click()
        {
            _audio.Play(Sound.Click);
            _haptics.Light();
        }

        public void Error() => _audio.Play(Sound.Error);
    }
}

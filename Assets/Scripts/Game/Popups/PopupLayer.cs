using System;
using PixelHive.Core;
using UnityEngine;

namespace PixelHive.Game
{
    /// <summary>Opens popups from their prefabs on top of a screen.</summary>
    public sealed class PopupLayer
    {
        private readonly Transform _layer;
        private readonly GameServices _services;

        public PopupLayer(Transform layer, GameServices services)
        {
            _layer = layer;
            _services = services;
        }

        private T Spawn<T>(T prefab) where T : Component
        {
            _services.Audio.Play(Sound.Whoosh);
            var popup = UnityEngine.Object.Instantiate(prefab, _layer, false);
            Ui.BindButtons(popup, _services.Feedback);
            return popup;
        }

        public void Victory(LevelData level, string reward, int stars, Action onNext, Action onHome) =>
            Spawn(_services.Prefabs.victory).Show(level, reward, stars, _services.Audio, onNext, onHome);

        public void Defeat(bool canAddSlot, Action onAddSlot, Action onRestart, Action onHome) =>
            Spawn(_services.Prefabs.defeat).Show(canAddSlot, onAddSlot, onRestart, onHome);

        public void Info(string title, string body, Color color, Action onOk) =>
            Spawn(_services.Prefabs.info).Show(title, body, color, onOk);

        public void Pause(Action onResume, Action onRestart, Action onHome) =>
            Spawn(_services.Prefabs.settings).ShowPause(_services, onResume, onRestart, onHome);

        public void Settings(Action onChanged) =>
            Spawn(_services.Prefabs.settings).ShowMenu(_services, onChanged);

        public void Gallery() =>
            Spawn(_services.Prefabs.gallery).Show(_services, Picture);

        public void Picture(LevelData level) =>
            Spawn(_services.Prefabs.picture).Show(level);

        public void LevelSelect(Action<int> onPick) =>
            Spawn(_services.Prefabs.levelSelect).Show(_services, onPick);

        public void FreePick(GameState state, BoardView board, Action<int, int> done)
        {
            var popup = UnityEngine.Object.Instantiate(_services.Prefabs.freePick, _layer, false);
            Ui.BindButtons(popup, _services.Feedback);
            popup.Show(state, board, _services.Prefabs.crate, _services.Feedback, done);
        }
    }
}

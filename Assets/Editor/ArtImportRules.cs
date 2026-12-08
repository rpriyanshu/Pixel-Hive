using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace PixelHive.EditorTools
{
    /// <summary>
    /// Import presets for everything under Assets/Art and Assets/Audio, so new or replaced files always come in
    /// with the right settings (no manual Inspector tweaking, no drift between team members).
    ///  - UI / FX / character art: Sprite, 100 PPU, no mipmaps, bilinear, uncompressed, full-rect mesh,
    ///    9-slice borders for the UI frames, custom pivot for the bee wing (so it flaps from the root).
    ///  - Environment/Textures: plain textures (sky gradient, tiling soil and honeycomb).
    ///  - Audio: mono, PCM, decompressed on load (small clips, zero decode cost at play time).
    /// </summary>
    public sealed class ArtImportRules : AssetPostprocessor
    {
        private const int Version = 1;
        public override uint GetVersion() => Version;

        private static readonly Dictionary<string, int> SliceBorders = new Dictionary<string, int>
        {
            { "ui_button", 38 }, { "ui_crate", 26 }, { "ui_socket", 26 }, { "ui_panel", 50 }, { "ui_frame", 42 },
            { "ui_rounded_12", 13 }, { "ui_rounded_30", 31 }, { "ui_rounded_36", 37 }, { "ui_rounded_40", 41 },
        };

        private static readonly Dictionary<string, Vector2> CustomPivots = new Dictionary<string, Vector2>
        {
            { "char_bee_wing", new Vector2(0.5f, 0.1f) },
        };

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/")) return;
            var importer = (TextureImporter)assetImporter;
            string name = Path.GetFileNameWithoutExtension(assetPath);
            bool plainTexture = assetPath.StartsWith("Assets/Art/Environment/Textures/");

            var s = new TextureImporterSettings();
            importer.ReadTextureSettings(s);
            s.mipmapEnabled = false;
            s.filterMode = FilterMode.Bilinear;
            s.npotScale = TextureImporterNPOTScale.None;
            s.sRGBTexture = true;
            s.alphaIsTransparency = true;
            s.readable = false;

            if (plainTexture)
            {
                s.textureType = TextureImporterType.Default;
                s.wrapMode = name == "env_sky" ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            }
            else
            {
                s.textureType = TextureImporterType.Sprite;
                s.spriteMode = (int)SpriteImportMode.Single;
                s.spritePixelsPerUnit = 100;
                s.spriteMeshType = SpriteMeshType.FullRect;
                s.wrapMode = TextureWrapMode.Clamp;
                s.spriteBorder = SliceBorders.TryGetValue(name, out int b) ? new Vector4(b, b, b, b) : Vector4.zero;
                if (CustomPivots.TryGetValue(name, out var pivot))
                {
                    s.spriteAlignment = (int)SpriteAlignment.Custom;
                    s.spritePivot = pivot;
                }
                else s.spriteAlignment = (int)SpriteAlignment.Center;
            }

            importer.SetTextureSettings(s);
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 2048;
        }

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith("Assets/Audio/")) return;
            var importer = (AudioImporter)assetImporter;
            importer.forceToMono = true;
            var s = importer.defaultSampleSettings;
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.PCM;
            s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
            importer.defaultSampleSettings = s;
        }
    }
}

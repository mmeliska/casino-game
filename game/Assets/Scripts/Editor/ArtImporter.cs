using UnityEditor;
using UnityEngine;

namespace Starflare.EditorTools
{
    /// <summary>
    /// Imports scene art (Resources/Plates, Poses and Inserts, and each art style's copy of them
    /// under Resources/Styles), the crowd faces (Resources/Faces), the scratcher tickets
    /// (Resources/Scratchers), the bowling pictures (Resources/Bowling), the blackjack felts (Resources/Tables), the slot cabinets and symbols (Resources/Slots, Resources/Symbols), the video poker cabinets (Resources/VideoPoker), the pull tabs (Resources/PullTabs; the prize card nine-sliced), the phone app icons (Resources/PhoneApps), the things you carry (Resources/Items), the games' icons (Resources/GameIcons) and the city map (Resources/Map)
    /// as UI sprites, the moving figures' and 3D rooms' skins (Resources/Figures, Resources/Rooms) as plain textures, the bowling lane's textures (Resources/Bowling/lane_*) as repeating
    /// textures, and the deck of cards (Resources/Cards) as a mipmapped atlas, so new images dropped in under their tag names work without touching the
    /// import settings.
    /// </summary>
    public sealed class ArtImporter : AssetPostprocessor
    {
        // Styles/ holds each other art style's Plates, Poses and Inserts (ArtStyles).
        static readonly string[] Folders = { PlatesFolder, "Assets/Resources/Poses/", "Assets/Resources/Inserts/", "Assets/Resources/Faces/", "Assets/Resources/Scratchers/", "Assets/Resources/Bowling/", "Assets/Resources/Tables/", "Assets/Resources/Slots/", "Assets/Resources/Symbols/", "Assets/Resources/VideoPoker/", "Assets/Resources/PullTabs/", "Assets/Resources/PhoneApps/", "Assets/Resources/Items/", IconFolder, "Assets/Resources/Styles/", MapFolder };
        const string FiguresFolder = "Assets/Resources/Figures/";
        const string RoomsFolder = "Assets/Resources/Rooms/";
        const string MapFolder = "Assets/Resources/Map/";
        const string IconFolder = "Assets/Resources/GameIcons/";
        const string PlatesFolder = "Assets/Resources/Plates/";

        void OnPreprocessTexture()
        {
            if (IsLaneTexture(assetPath))
            {
                LaneTexture((TextureImporter)assetImporter, assetPath);
                return;
            }
            if (IsDeck(assetPath))
            {
                DeckTexture((TextureImporter)assetImporter);
                return;
            }
            if (assetPath.StartsWith(FiguresFolder) || assetPath.StartsWith(RoomsFolder))
            {
                FigureTexture((TextureImporter)assetImporter);
                if (IsLayeredRoom(assetPath)) SmallerOnIPhone((TextureImporter)assetImporter);
                return;
            }
            bool isArt = false;
            foreach (var folder in Folders) isArt |= assetPath.StartsWith(folder);
            if (!isArt) return;

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            // The map zooms from the whole city down to a block, so it keeps its full size and
            // mipmaps to stay clean zoomed out.
            bool map = assetPath.StartsWith(MapFolder);
            // A game's icon is drawn at twice its tile's size, so it mipmaps to stay clean scaled down.
            importer.mipmapEnabled = map || assetPath.StartsWith(IconFolder);
            importer.maxTextureSize = map ? 4096 : 2048;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            if (IsPrizeCard(assetPath)) PrizeCardBorders(importer);
            if (assetPath.StartsWith(PlatesFolder)) SmallerOnIPhone(importer);
        }

        /// <summary>A room in layers and its views (tools/make_window_views.py) stand in for plates, so they're packed like them.</summary>
        static bool IsLayeredRoom(string path) => path.StartsWith(RoomsFolder) && (path.EndsWith("_room.png") || path.EndsWith("_wet.png") || path.EndsWith("_open.png") || path.Contains("_view_") || path.Contains("_light_"));

        /// <summary>
        /// The plates are the largest part of the iPhone build. 6x6 blocks take 0.7 MB a plate where
        /// CompressedHQ's 4x4 takes 1.6, and side by side at three times the size they look the same;
        /// 8x8 breaks up the neon's glow (Mike, 2026-12-24).
        /// </summary>
        static void SmallerOnIPhone(TextureImporter importer)
        {
            var settings = importer.GetPlatformTextureSettings("iPhone");
            settings.overridden = true;
            settings.maxTextureSize = importer.maxTextureSize;
            settings.format = TextureImporterFormat.ASTC_6x6;
            importer.SetPlatformTextureSettings(settings);
        }

        /// <summary>
        /// A moving figure's skin (tools/make_figure_3d.py) or a 3D room's (tools/make_room_3d.py) goes on a mesh measured in its pixels, so
        /// it keeps its exact size. Its colours already run on past its edges.
        /// </summary>
        static void FigureTexture(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Default;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaIsTransparency = false;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
        }

        /// <summary>
        /// A pull tab's prize card (Resources/PullTabs/*_card.png) is drawn 4:5 but the counter
        /// shows it wide and short, the prize lines across it, so it's nine-sliced: the taped
        /// corners, the red border and the beer ring keep their shape and only the plain middle
        /// stretches.
        /// </summary>
        static bool IsPrizeCard(string path) => path.StartsWith("Assets/Resources/PullTabs/") && path.EndsWith("_card.png");

        static void PrizeCardBorders(TextureImporter importer)
        {
            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            // Left, bottom, right, top, in pixels: the right and bottom take in the ring.
            importer.spriteBorder = new Vector4(width * 0.2f, height * 0.25f, width * 0.32f, height * 0.16f);
        }

        /// <summary>
        /// The bowling lane's textures (Resources/Bowling/lane_*.png, and each style's copy) tile
        /// down the lane in perspective, and the balls' surfaces (*_surface.png) wrap round the
        /// rolling ball, so they repeat and keep their mipmaps instead of being sprites.
        /// </summary>
        static bool IsLaneTexture(string path) =>
            path.StartsWith("Assets/Resources/") && path.Contains("/Bowling/")
            && (path.Contains("/Bowling/lane_") || path.EndsWith("_surface.png"));

        /// <summary>
        /// The deck's atlas (Resources/Cards/deck.png, tools/make_deck.py) is drawn as cards lying
        /// in perspective, small and squashed, so it keeps its mipmaps and filters across them;
        /// at its full 2048 so every index stays sharp. Not a sprite: CardDeck picks its cells.
        /// </summary>
        static bool IsDeck(string path) => path.StartsWith("Assets/Resources/") && path.Contains("/Cards/");

        static void DeckTexture(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Default;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 4;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
        }

        /// <summary>
        /// The lane's textures repeat. The brick wall over the mural (lane_wall) repeats mirrored: brick never meets itself
        /// edge to edge as drawn, a mirror always does, and blending it into itself would ghost
        /// the courses ("The look pass", phase 3).
        /// </summary>
        static void LaneTexture(TextureImporter importer, string path)
        {
            importer.textureType = TextureImporterType.Default;
            importer.wrapMode = path.EndsWith("/lane_wall.png") ? TextureWrapMode.Mirror : TextureWrapMode.Repeat;
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.anisoLevel = 4;
            // Kept at their own shape and size: the mural (2048 wide) and the wall are bands, not
            // squares, and their width over height places them, so scaling one to a power of two
            // stretched it (Claude, 2026-12-06).
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
        }
    }
}

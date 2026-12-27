using NUnit.Framework;
using UnityEditor;

namespace Starflare.Tests
{
    /// <summary>The plates are the largest part of the iPhone build, so every one is packed small there (ArtImporter).</summary>
    public sealed class PlateImportTests
    {
        [Test]
        public void EveryPlateIsPackedSmallOnIPhone()
        {
            AllPackedSmall(AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Plates" }));
        }

        /// <summary>A place in layers stands in for its plates (RoomWindow, RoomCrowd).</summary>
        [Test]
        public void SoAreThePlacesInLayers([Values("motel_office", "motel_room", "bridgehead_store", "bridgehead_forecourt", "kasia_bar", "motel_lot", "pq_landing", "kasia_front", "flare_front", "lanes_front", "lanes_backlot")] string place)
        {
            AllPackedSmall(AssetDatabase.FindAssets(place + " t:Texture2D", new[] { "Assets/Resources/Rooms" }));
        }

        static void AllPackedSmall(string[] pictures)
        {
            Assert.That(pictures, Is.Not.Empty);
            foreach (var guid in pictures)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var settings = ((TextureImporter)AssetImporter.GetAtPath(path)).GetPlatformTextureSettings("iPhone");
                Assert.That(settings.overridden, Is.True, path);
                Assert.That(settings.format, Is.EqualTo(TextureImporterFormat.ASTC_6x6), path);
            }
        }
    }
}

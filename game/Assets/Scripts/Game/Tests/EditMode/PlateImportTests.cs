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
            var plates = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Plates" });
            Assert.That(plates, Is.Not.Empty);
            foreach (var guid in plates)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var settings = ((TextureImporter)AssetImporter.GetAtPath(path)).GetPlatformTextureSettings("iPhone");
                Assert.That(settings.overridden, Is.True, path);
                Assert.That(settings.format, Is.EqualTo(TextureImporterFormat.ASTC_6x6), path);
            }
        }
    }
}

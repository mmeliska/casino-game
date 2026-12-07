using NUnit.Framework;
using Starflare.Ui;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>The additive UI shader the bowling lane's glow is drawn with.</summary>
    public class AdditiveTests
    {
        [Test]
        public void TheAdditiveShader_IsThere_AndMakesAMaterial()
        {
            Assert.That(Shader.Find(Additive.ShaderName), Is.Not.Null);
            var material = Additive.MakeMaterial("Test Glow");
            try
            {
                Assert.That(material, Is.Not.Null);
                Assert.That(material.HasProperty("_StencilComp"), Is.True, "It keeps the UI stencil, so masks still clip it.");
            }
            finally
            {
                Object.DestroyImmediate(material);
            }
        }
    }
}

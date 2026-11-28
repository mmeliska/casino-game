using NUnit.Framework;
using Starflare.Ui;
using UnityEngine;

namespace Starflare.Tests
{
    /// <summary>The picture grade: how a scene's plate steps back behind a conversation without touching the art.</summary>
    public class GradeTests
    {
        static readonly Grade Dimmed = new Grade
        {
            Brightness = 0.75f, Saturation = 0.85f, Contrast = 0.95f, Blur = 1.5f, Vignette = 0.25f,
            VignetteCentre = new Vector2(0.3f, 0.7f), VignetteRadius = 1.2f, VignetteFeather = 0.8f,
            Light = Color.white,
        };

        [Test]
        public void Lerp_RunsFromAsDrawnToTheGrade()
        {
            var start = Grade.Lerp(Grade.None, Dimmed, 0);
            Assert.That(start.Brightness, Is.EqualTo(1f));
            Assert.That(start.Blur, Is.EqualTo(0f));
            Assert.That(start.Vignette, Is.EqualTo(0f));
            Assert.That(start.VignetteCentre, Is.EqualTo(Dimmed.VignetteCentre), "the vignette only grows in strength, it doesn't slide");

            var half = Grade.Lerp(Grade.None, Dimmed, 0.5f);
            Assert.That(half.Brightness, Is.EqualTo(0.875f).Within(1e-5f));
            Assert.That(half.Blur, Is.EqualTo(0.75f).Within(1e-5f));

            Assert.That(Grade.Lerp(Grade.None, Dimmed, 1).Equals(Dimmed), Is.True);
        }

        [Test]
        public void TheScenePictureShader_IsThere()
        {
            Assert.That(Shader.Find(PictureGrade.ShaderName), Is.Not.Null);
        }

        [Test]
        public void AGrade_IsOnlyEverOnItsOwnImages()
        {
            var go = new GameObject("Picture", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            var other = new GameObject("Text Behind", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            try
            {
                var image = go.GetComponent<UnityEngine.UI.Image>();
                var grade = new PictureGrade(image);
                grade.Apply(Dimmed, new Vector2(1920, 1080));
                Assert.That(image.material.shader.name, Is.EqualTo(PictureGrade.ShaderName));
                Assert.That(image.material.GetFloat("_Brightness"), Is.EqualTo(0.75f));
                Assert.That(image.material.GetVector("_Blur").x, Is.EqualTo(1.5f / 1920).Within(1e-7f), "the blur is in canvas units, whatever the texture's size");
                Assert.That(other.GetComponent<UnityEngine.UI.Image>().material.shader.name, Is.Not.EqualTo(PictureGrade.ShaderName));
                Object.DestroyImmediate(image.material);
            }
            finally
            {
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(other);
            }
        }
    }
}

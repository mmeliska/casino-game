using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Ui
{
    /// <summary>
    /// Draws one or more images with a <see cref="Grade"/> (the Starflare/Scene Picture shader),
    /// leaving everything else on the canvas as it was: the plate dims behind a conversation
    /// while the figure, the dialogue and the top bar stay sharp. The shader is in the build's
    /// always-included shaders (Starflare > Rebuild Project Setup); without it the images show
    /// as drawn.
    /// </summary>
    public sealed class PictureGrade
    {
        public const string ShaderName = "Starflare/Scene Picture";

        static readonly int BrightnessId = Shader.PropertyToID("_Brightness");
        static readonly int SaturationId = Shader.PropertyToID("_Saturation");
        static readonly int ContrastId = Shader.PropertyToID("_Contrast");
        static readonly int BlurId = Shader.PropertyToID("_Blur");
        static readonly int LightId = Shader.PropertyToID("_Light");
        static readonly int VignetteId = Shader.PropertyToID("_Vignette");
        static readonly int ShapeId = Shader.PropertyToID("_Shape");

        readonly Material _material;
        Grade _applied;
        Vector2 _appliedSize;

        public PictureGrade(params Graphic[] images)
        {
            var shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogWarning($"No {ShaderName} shader in this build; scene pictures show ungraded. Run Starflare > Rebuild Project Setup.");
                return;
            }
            _material = new Material(shader) { name = ShaderName, hideFlags = HideFlags.HideAndDontSave };
            foreach (var image in images) image.material = _material;
            _applied = Grade.None;
            _appliedSize = Vector2.zero;
        }

        /// <summary>The grade the images are drawn with now.</summary>
        public Grade Applied => _applied;

        /// <summary>
        /// Sets the grade. <paramref name="shownSize"/> is how big the picture is drawn, in canvas
        /// units, which turns the grade's blur into texture coordinates and keeps the vignette round.
        /// </summary>
        public void Apply(Grade grade, Vector2 shownSize)
        {
            if (_material == null || shownSize.x <= 0 || shownSize.y <= 0) return;
            if (grade.Equals(_applied) && shownSize == _appliedSize) return;
            _applied = grade;
            _appliedSize = shownSize;
            _material.SetFloat(BrightnessId, grade.Brightness);
            _material.SetFloat(SaturationId, grade.Saturation);
            _material.SetFloat(ContrastId, grade.Contrast);
            _material.SetVector(BlurId, new Vector4(grade.Blur / shownSize.x, grade.Blur / shownSize.y, 0, 0));
            var light = grade.Light;
            _material.SetColor(LightId, new Color(light.r, light.g, light.b, grade.LightStrength));
            _material.SetVector(VignetteId, new Vector4(grade.VignetteCentre.x, grade.VignetteCentre.y,
                grade.VignetteRadius, grade.Vignette));
            _material.SetVector(ShapeId, new Vector4(shownSize.x / shownSize.y, grade.VignetteFeather, 0, 0));
        }

        public void Destroy()
        {
            if (_material != null) Object.Destroy(_material);
        }
    }
}

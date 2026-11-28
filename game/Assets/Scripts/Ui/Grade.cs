using UnityEngine;

namespace Starflare.Ui
{
    /// <summary>
    /// How a picture is shown, never how it's stored: the art on disk stays as drawn, and a
    /// grade is laid over it as it's drawn (<see cref="PictureGrade"/>). A scene's plate dims,
    /// softens and darkens at the edges behind whoever's talking; a figure takes the light of the
    /// room it stands in. <see cref="None"/> shows the picture as it is.
    /// </summary>
    public struct Grade
    {
        /// <summary>1 is as drawn; 0.75 is a quarter darker.</summary>
        public float Brightness;
        public float Saturation;
        public float Contrast;

        /// <summary>Blur radius in canvas units (a 1920x1080 or 1080x1920 screen), not texels.</summary>
        public float Blur;

        /// <summary>How dark the vignette's edge goes, 0 to 1.</summary>
        public float Vignette;

        /// <summary>The vignette's clear middle, in the picture's own 0..1 coordinates.</summary>
        public Vector2 VignetteCentre;

        /// <summary>Where the vignette is darkest, as a multiple of the picture's height from its centre.</summary>
        public float VignetteRadius;

        /// <summary>How much of that radius the darkening ramps over: 1 starts it at the centre.</summary>
        public float VignetteFeather;

        /// <summary>The colour of the light on the picture, multiplied in by <see cref="LightStrength"/>.</summary>
        public Color Light;
        public float LightStrength;

        public static readonly Grade None = new Grade
        {
            Brightness = 1, Saturation = 1, Contrast = 1,
            VignetteCentre = new Vector2(0.5f, 0.5f), VignetteRadius = 1, VignetteFeather = 1,
            Light = Color.white,
        };

        /// <summary>
        /// Part way from one grade to another. The vignette's shape and the light's colour come
        /// from <paramref name="to"/>, so a grade fading in from <see cref="None"/> only grows in strength.
        /// </summary>
        public static Grade Lerp(Grade from, Grade to, float t) => new Grade
        {
            Brightness = Mathf.Lerp(from.Brightness, to.Brightness, t),
            Saturation = Mathf.Lerp(from.Saturation, to.Saturation, t),
            Contrast = Mathf.Lerp(from.Contrast, to.Contrast, t),
            Blur = Mathf.Lerp(from.Blur, to.Blur, t),
            Vignette = Mathf.Lerp(from.Vignette, to.Vignette, t),
            VignetteCentre = to.VignetteCentre,
            VignetteRadius = to.VignetteRadius,
            VignetteFeather = to.VignetteFeather,
            Light = to.Light,
            LightStrength = Mathf.Lerp(from.LightStrength, to.LightStrength, t),
        };

        public bool Equals(Grade other) =>
            Brightness == other.Brightness && Saturation == other.Saturation && Contrast == other.Contrast &&
            Blur == other.Blur && Vignette == other.Vignette && VignetteCentre == other.VignetteCentre &&
            VignetteRadius == other.VignetteRadius && VignetteFeather == other.VignetteFeather &&
            Light == other.Light && LightStrength == other.LightStrength;
    }
}

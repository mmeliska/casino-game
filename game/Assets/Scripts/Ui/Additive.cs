using UnityEngine;

namespace Starflare.Ui
{
    /// <summary>
    /// The additive UI shader (<c>UiAdditive.shader</c>): light added onto what's under it, for
    /// glows on an overlay canvas, where URP's bloom never reaches.
    /// </summary>
    public static class Additive
    {
        public const string ShaderName = "Starflare/UI Additive";

        /// <summary>
        /// A new material on the shader, for its caller to own and destroy; null, with a
        /// warning, if the shader isn't in this build.
        /// </summary>
        public static Material MakeMaterial(string name)
        {
            var shader = Shader.Find(ShaderName);
            if (shader == null)
            {
                Debug.LogWarning($"No {ShaderName} shader in this build; glows aren't drawn. Run Starflare > Rebuild Project Setup.");
                return null;
            }
            return new Material(shader) { name = name, hideFlags = HideFlags.HideAndDontSave };
        }
    }
}

using UnityEngine;

namespace Starflare.Game
{
    /// <summary>Kasia as ink shapes made in code: <see cref="KasiaDrawing"/> in a <see cref="FigureTexture"/>.</summary>
    public sealed class DrawnKasia : IKasiaLook
    {
        /// <summary>The texture's pixels for each of the page's units; the painted poses are 1.</summary>
        const float PixelsPerUnit = 2;

        readonly KasiaDrawing _drawing = new KasiaDrawing();
        readonly InkMesh _mesh = new InkMesh();
        readonly FigureTexture _page = new FigureTexture(KasiaDrawing.LeftEdge, KasiaDrawing.Width, KasiaDrawing.Height, PixelsPerUnit);

        public Texture Texture => _page.Texture;

        public void Draw(KasiaPose shown, string tag, float arrived)
        {
            _mesh.Clear();
            _drawing.Draw(_mesh, shown);
            _page.Draw(_mesh);
        }

        public void Dispose() => _page.Dispose();
    }
}

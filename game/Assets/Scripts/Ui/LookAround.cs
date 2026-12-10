using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Starflare.Ui
{
    /// <summary>
    /// Looking around a plate a portrait screen crops: dragging the bare backdrop pans the plate
    /// edge to edge, under anyone standing there, and it stays where you left it. The eye
    /// (<see cref="On"/>) clears the bar, the actions and the figure away for a long look; a drag
    /// without it is a quick one, and <see cref="Panned"/> lets the screen keep the view.
    /// A landscape screen shows the whole plate, so there it only pans while the eye is on.
    /// </summary>
    public sealed class LookAround : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        CoverFit _fit;
        Canvas _canvas;
        bool _dragging;

        /// <summary>The eye's look around is on.</summary>
        public bool On { get; set; }

        /// <summary>A quick look (without the eye) ends, with the plate where it was dragged to.</summary>
        public event Action Panned;

        public void Init(CoverFit fit)
        {
            _fit = fit;
            _canvas = GetComponentInParent<Canvas>();
        }

        public void OnBeginDrag(PointerEventData eventData) => _dragging = On || !OrientationLayout.IsLandscape;

        public void OnDrag(PointerEventData eventData)
        {
            if (_dragging) _fit.PanBy(eventData.delta.x / _canvas.scaleFactor);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_dragging) return;
            _dragging = false;
            if (!On) Panned?.Invoke();
        }

        void OnDisable() => _dragging = false;
    }
}

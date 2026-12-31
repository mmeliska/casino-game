using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Starflare.Darts
{
    /// <summary>
    /// The whole screen under the board's controls, to hold and drag on, so your thumb needn't
    /// cover what you're aiming at. One finger at a time: a second touch does nothing.
    /// </summary>
    public sealed class HoldPad : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IInitializePotentialDragHandler, IDragHandler
    {
        public Action Held, LetGo;

        /// <summary>Told how far the finger's moved since last time, in canvas units.</summary>
        public Action<Vector2> Moved;

        int? _finger;
        Vector2 _last;

        public void OnPointerDown(PointerEventData data)
        {
            if (_finger.HasValue) return;
            _finger = data.pointerId;
            _last = Local(data);
            Held?.Invoke();
        }

        /// <summary>The aim moves from the first pixel.</summary>
        public void OnInitializePotentialDrag(PointerEventData data) => data.useDragThreshold = false;

        public void OnDrag(PointerEventData data)
        {
            if (data.pointerId != _finger) return;
            var now = Local(data);
            Moved?.Invoke(now - _last);
            _last = now;
        }

        public void OnPointerUp(PointerEventData data)
        {
            if (data.pointerId != _finger) return;
            _finger = null;
            LetGo?.Invoke();
        }

        void OnDisable() => _finger = null;

        /// <summary>Forgets the finger that's down, so letting go of it does nothing.</summary>
        public void Drop() => _finger = null;

        Vector2 Local(PointerEventData data)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, data.position, data.pressEventCamera, out var point);
            return point;
        }
    }
}

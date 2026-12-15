using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Starflare.PullTabs
{
    /// <summary>
    /// A sideways swipe across the tickets in your hand: told how far the finger has moved, in
    /// the stage's own units, while it drags, and once more when it lets go. Tabs pass their
    /// sideways drags up to it (<see cref="TabPeel"/>), so a swipe can start anywhere on a ticket.
    /// </summary>
    public sealed class TicketSwipe : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        /// <summary>Told the distance moved so far while dragging.</summary>
        public Action<float> Dragged;

        /// <summary>Told the distance moved, and the speed it was moving at, as the finger lets go.</summary>
        public Action<float, float> Released;

        float _from, _last, _speed;
        bool _dragging;

        public void OnBeginDrag(PointerEventData data)
        {
            _dragging = true;
            _from = _last = Local(data);
            _speed = 0;
        }

        public void OnDrag(PointerEventData data)
        {
            if (!_dragging) return;
            float x = Local(data);
            float seconds = Mathf.Max(Time.unscaledDeltaTime, 0.001f);
            _speed = Mathf.Lerp(_speed, (x - _last) / seconds, 0.5f);
            _last = x;
            Dragged?.Invoke(x - _from);
        }

        public void OnEndDrag(PointerEventData data)
        {
            if (!_dragging) return;
            _dragging = false;
            Released?.Invoke(Local(data) - _from, _speed);
        }

        float Local(PointerEventData data)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, data.position, data.pressEventCamera, out var point);
            return point.x;
        }
    }
}

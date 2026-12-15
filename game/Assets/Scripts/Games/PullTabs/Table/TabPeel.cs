using System;
using Starflare.Ui;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Starflare.PullTabs
{
    /// <summary>
    /// A tab under the finger: drag it up and it peels back from the bottom, the row showing
    /// beneath and the tab's bare back curling at the edge; let go past <see cref="TearsAt"/> and
    /// it tears off, short of that and it lies back down. A tap tears it in one go, for anyone
    /// who doesn't drag. A drag that starts sideways isn't the tab's: it's passed up to the
    /// counter, to swipe to the next ticket. The cover is a vertically filled image, so the picture is uncovered,
    /// never squashed.
    /// </summary>
    public sealed class TabPeel : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        /// <summary>How far up, as a share of the tab, a drag must go to tear it off.</summary>
        public const float TearsAt = 0.4f;

        const float SpringSeconds = 0.18f, TearSeconds = 0.16f;

        Image _cover;
        RectTransform _curl;
        TMP_Text _label;
        Action _torn;
        Tween _peel = new Tween(0);
        Vector2 _dragFrom;
        bool _dragged, _tearing, _passing;

        /// <summary>How far it's peeled back: 0 lying flat, 1 gone.</summary>
        public float Peeled => _peel.Value;

        public bool Torn { get; private set; }

        /// <param name="torn">Told once, the moment it's committed to tearing off.</param>
        public void Init(Image cover, Color back, TMP_Text label, Action torn)
        {
            _cover = cover;
            _label = label;
            _torn = torn;
            _cover.type = Image.Type.Filled;
            _cover.fillMethod = Image.FillMethod.Vertical;
            _cover.fillOrigin = (int)Image.OriginVertical.Top;
            _cover.fillAmount = 1;

            // The tab's bare back, curling up off the row as it peels, with its shadow below.
            var curl = UiKit.MakeImage(transform, "Curl", back);
            curl.raycastTarget = false;
            var shadow = UiKit.MakeImage(curl.transform, "Shadow", new Color(0, 0, 0, 0.35f));
            shadow.sprite = UiKit.Fade;
            shadow.raycastTarget = false;
            UiKit.Pin(shadow.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(0, -14), Vector2.zero);
            _curl = curl.rectTransform;
            Show();
        }

        public void OnBeginDrag(PointerEventData data)
        {
            _dragged = true;
            _passing = Torn || Mathf.Abs(data.delta.x) > Mathf.Abs(data.delta.y);
            if (_passing)
            {
                Pass(data, ExecuteEvents.beginDragHandler);
                return;
            }
            _dragFrom = Local(data);
        }

        public void OnDrag(PointerEventData data)
        {
            if (_passing)
            {
                Pass(data, ExecuteEvents.dragHandler);
                return;
            }
            if (Torn || !_dragged) return;
            float height = ((RectTransform)transform).rect.height;
            DragTo(height <= 0 ? 0 : (Local(data).y - _dragFrom.y) / height);
        }

        public void OnEndDrag(PointerEventData data)
        {
            if (_passing)
            {
                _passing = false;
                Pass(data, ExecuteEvents.endDragHandler);
                return;
            }
            if (!Torn) Release();
        }

        /// <summary>Hands a sideways drag to whatever above the tab takes drags: the counter's swipe.</summary>
        void Pass<T>(PointerEventData data, ExecuteEvents.EventFunction<T> handler) where T : IEventSystemHandler
        {
            if (transform.parent != null) ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, data, handler);
        }

        public void OnPointerClick(PointerEventData data)
        {
            // A drag ends in a click on the same tab; the drag already decided.
            if (_dragged)
            {
                _dragged = false;
                return;
            }
            Tear();
        }

        /// <summary>The finger, this far up the tab as a share of its height.</summary>
        public void DragTo(float share)
        {
            if (Torn) return;
            _peel.Set(Mathf.Clamp01(share));
            Show();
        }

        /// <summary>Let go: tears off past <see cref="TearsAt"/>, lies back down short of it.</summary>
        public void Release()
        {
            if (Torn) return;
            if (_peel.Value >= TearsAt) Tear();
            else _peel.To(0, SpringSeconds);
        }

        /// <summary>Tears it off: committed now, the rest of the peel played out after.</summary>
        public void Tear()
        {
            if (Torn) return;
            Torn = true;
            _tearing = true;
            _peel.To(1, ReducedMotion.Asked() ? 0 : TearSeconds);
            _torn?.Invoke();
        }

        /// <summary>Gone at once, no peel: for opening every tab together.</summary>
        public void Remove()
        {
            Torn = true;
            gameObject.SetActive(false);
        }

        void Update()
        {
            if (_peel.Moving)
            {
                _peel.Step(Time.unscaledDeltaTime);
                Show();
            }
            if (_tearing && !_peel.Moving)
            {
                _peel.Set(1);
                gameObject.SetActive(false);
            }
        }

        void Show()
        {
            float p = _peel.Value;
            _cover.fillAmount = 1 - p;
            if (_label != null) _label.alpha = Mathf.Clamp01(1 - p * 2.5f);
            _curl.gameObject.SetActive(p > 0.005f && p < 0.995f);
            // The curl sits on the torn edge, as wide as the tab, deeper the further it's lifted.
            float depth = 8 + 34 * Mathf.Sin(Mathf.Clamp01(p) * Mathf.PI);
            UiKit.Pin(_curl, new Vector2(0, p), new Vector2(1, p), new Vector2(2, 0), new Vector2(-2, depth));
        }

        Vector2 Local(PointerEventData data)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, data.position, data.pressEventCamera, out var point);
            return point;
        }
    }
}

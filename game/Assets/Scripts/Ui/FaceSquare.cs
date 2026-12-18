using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Ui
{
    /// <summary>
    /// A face cut from a full-body pose: the speaker's square beside a line over a game, and each
    /// person in the phone's Contacts. Every pose stands head at the top, centred, so the top
    /// fifth of the picture is head and shoulders.
    /// </summary>
    public static class FaceSquare
    {
        /// <summary>How much of the pose's height the square shows, from <see cref="CropTop"/> down.</summary>
        public const float CropHeight = 0.2f;

        /// <summary>How far down the pose the square starts, as a share of its height.</summary>
        public const float CropTop = 0.01f;

        /// <summary>
        /// A clipping window filling <paramref name="parent"/> less <paramref name="inset"/> on
        /// every side, with the face's image in it, empty until <see cref="Fit"/>.
        /// </summary>
        public static Image Build(Transform parent, float inset)
        {
            var window = new GameObject("Face Window", typeof(RectTransform), typeof(RectMask2D));
            window.transform.SetParent(parent, false);
            var windowRect = (RectTransform)window.transform;
            Stretch(windowRect);
            windowRect.offsetMin = new Vector2(inset, inset);
            windowRect.offsetMax = new Vector2(-inset, -inset);
            var face = MakeImage(window.transform, "Face", Color.white);
            face.raycastTarget = false;
            return face;
        }

        /// <summary>Shows <paramref name="pose"/> in a window <paramref name="side"/> units across, scaled so its head and shoulders fill it.</summary>
        public static void Fit(Image face, Sprite pose, float side)
        {
            face.sprite = pose;
            face.enabled = pose != null;
            if (pose == null) return;
            float height = side / CropHeight;
            var rect = face.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 1);
            rect.sizeDelta = new Vector2(height * pose.rect.width / pose.rect.height, height);
            rect.anchoredPosition = new Vector2(0, CropTop * height);
        }
    }
}

using Starflare.Ui;
using UnityEngine;
using UnityEngine.UI;
using static Starflare.Ui.UiKit;

namespace Starflare.Phone
{
    /// <summary>Someone's face in a square, as Contacts and Jobs show it; their initial if there's no picture of them yet.</summary>
    static class FaceTile
    {
        const float Inset = 6;

        public static void Build(RectTransform row, string name, Sprite face, float side)
        {
            var frame = MakePanel(row, "Face Frame", Panel);
            frame.raycastTarget = false;
            var layout = frame.gameObject.AddComponent<LayoutElement>();
            layout.minWidth = layout.preferredWidth = layout.minHeight = layout.preferredHeight = side;
            layout.flexibleWidth = 0;
            if (face != null)
            {
                FaceSquare.Fit(FaceSquare.Build(frame.transform, Inset), face, side - 2 * Inset);
                return;
            }
            var letter = MakeText(frame.transform, name.Length > 0 ? name.Substring(0, 1) : "?", (int)(side * 0.5f), TextAnchor.MiddleCenter, 0);
            letter.name = "Initial";
            letter.color = Teal;
            Stretch(letter.rectTransform);
        }
    }
}

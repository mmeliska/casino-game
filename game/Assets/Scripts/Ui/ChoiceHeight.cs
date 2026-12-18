using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Ui
{
    /// <summary>
    /// A choice button as tall as its words (Mike, 2026-12-18): one line keeps the usual
    /// <see cref="UiKit.ChoiceHeight"/>, and a label that wraps at the width it's been given
    /// makes the button taller instead of filling it to the edges.
    /// </summary>
    public sealed class ChoiceHeight : LayoutElement
    {
        /// <summary>The least room kept above and below the words.</summary>
        const float Margin = 28;

        TMP_Text _words;

        public void Init(TMP_Text words)
        {
            _words = words;
            SetDirty();
        }

        /// <summary>Asked for after the layout has set the width, so the words wrap here as they will on screen.</summary>
        public override float preferredHeight
        {
            get
            {
                float width = _words == null ? 0 : _words.rectTransform.rect.width;
                if (width <= 0) return UiKit.ChoiceHeight;
                return Mathf.Max(UiKit.ChoiceHeight, Mathf.Ceil(_words.GetPreferredValues(_words.text, width, 0).y) + 2 * Margin);
            }
        }
    }
}

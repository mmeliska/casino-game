using TMPro;
using UnityEngine;

namespace Starflare.Blackjack
{
    /// <summary>
    /// Bends a line of text into the felt's printed arc, its ends lifted like the curve of the
    /// table. The felts are drawn with the arc blank (no lettering in art, docs "Plate prompts"),
    /// so the table letters its own rules on, and they're always the rules it plays by.
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class FeltPrint : MonoBehaviour
    {
        /// <summary>The arc's radius, in widths of the text's box: smaller bends more.</summary>
        public float Radius = 1.4f;

        TMP_Text _text;

        void Awake() => _text = GetComponent<TMP_Text>();

        void OnEnable() => TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);

        void OnDisable() => TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);

        void OnTextChanged(Object changed)
        {
            if (changed == _text) Bend();
        }

        void Bend()
        {
            var info = _text.textInfo;
            float radius = Radius * Mathf.Max(1f, _text.rectTransform.rect.width);
            for (int i = 0; i < info.characterCount; i++)
            {
                var character = info.characterInfo[i];
                if (!character.isVisible) continue;

                var vertices = info.meshInfo[character.materialReferenceIndex].vertices;
                int first = character.vertexIndex;
                float middle = (vertices[first].x + vertices[first + 2].x) / 2;
                var pivot = new Vector3(middle, character.baseLine, 0);

                float along = Mathf.Clamp(middle / radius, -1f, 1f);
                float angle = Mathf.Asin(along);
                var turn = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg);
                var lift = new Vector3(0, radius * (1 - Mathf.Cos(angle)), 0);

                for (int corner = 0; corner < 4; corner++)
                    vertices[first + corner] = pivot + lift + turn * (vertices[first + corner] - pivot);
            }
            _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
        }
    }
}

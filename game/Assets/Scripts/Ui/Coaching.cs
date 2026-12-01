using UnityEngine;
using UnityEngine.UI;

namespace Starflare.Ui
{
    /// <summary>
    /// What a coached game and the teacher over it share: you can walk away from a lesson at any
    /// time (gdd.md: you can walk out of any venue at any time), so a game's way out is never
    /// locked, sits above the teacher's shade, and using it ends the lesson.
    /// </summary>
    public static class Coaching
    {
        /// <summary>The id every coached game gives its way out (Leave in the game header).</summary>
        public const string Leave = "get_up";

        /// <summary>The story's canvas: a teacher's shade takes every tap below it.</summary>
        public const int TeacherLayer = 10;

        /// <summary>
        /// Lifts a control above the teacher's shade while a lesson's on, so a tap reaches it
        /// rather than carrying the teacher on; back into its own canvas once the lesson's over.
        /// </summary>
        public static void KeepAboveTeacher(RectTransform control, bool on)
        {
            if (control == null) return;
            var canvas = control.GetComponent<Canvas>();
            if (canvas == null)
            {
                if (!on) return;
                canvas = control.gameObject.AddComponent<Canvas>();
                // A nested canvas needs its own raycaster for its button to take taps.
                control.gameObject.AddComponent<GraphicRaycaster>();
            }
            canvas.overrideSorting = on;
            canvas.sortingOrder = on ? TeacherLayer + 1 : 0;
        }
    }
}

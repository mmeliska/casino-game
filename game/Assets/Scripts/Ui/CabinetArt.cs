using System;
using UnityEngine;

namespace Starflare.Ui
{
    /// <summary>
    /// A machine's front as one picture, with its window cut clear, so the game draws behind the
    /// glass and every machine is only a picture swap (Mike, 2026-12-08): a slot's reels turn in
    /// it, a video poker machine's screen shows in it. Shared by both, so it sits here. Drawn in
    /// ChatGPT on flat magenta; tools/import_slots.py keys the magenta out and measures the
    /// window. Either a
    /// cutout, the cabinet alone, which stands over the venue's plate; or a full scene, the
    /// machine in front of its own wall (Mike, 2026-12-08: Lucky Lanes against the alley's
    /// brick), which fills the screen in the plate's place.
    /// </summary>
    public sealed class CabinetArt
    {
        public CabinetArt(Sprite picture, Rect window, bool fullScene = false)
        {
            Picture = picture != null ? picture : throw new ArgumentNullException(nameof(picture));
            Window = window;
            FullScene = fullScene;
        }

        public Sprite Picture { get; }

        /// <summary>The reel window, as shares of the picture from its bottom-left corner.</summary>
        public Rect Window { get; }

        /// <summary>The picture is the whole view, wall and all, not a cabinet cut out to stand over the plate.</summary>
        public bool FullScene { get; }

        /// <summary>The picture's width over its height.</summary>
        public float Aspect => Picture.rect.width / Picture.rect.height;

        [Serializable]
        sealed class WindowFile
        {
            public float x, y, width, height;
            public bool full;
        }

        /// <summary>
        /// Reads the measurement tools/import_slots.py writes beside the picture
        /// (<c>{"x":0.21,"y":0.18,"width":0.58,"height":0.42,"full":false}</c>): the window, and
        /// whether the picture is a full scene. False when it isn't one: missing, empty or the
        /// window reaching outside the picture.
        /// </summary>
        public static bool TryParse(string json, out Rect window, out bool fullScene)
        {
            window = default;
            fullScene = false;
            if (string.IsNullOrWhiteSpace(json)) return false;
            WindowFile file;
            // Unity's JSON reader throws on text that isn't JSON; that's no window, not a crash.
            try { file = JsonUtility.FromJson<WindowFile>(json); }
            catch (Exception) { return false; }
            if (file == null || file.width <= 0 || file.height <= 0 || file.x < 0 || file.y < 0
                || file.x + file.width > 1.0001f || file.y + file.height > 1.0001f)
                return false;
            window = new Rect(file.x, file.y, file.width, file.height);
            fullScene = file.full;
            return true;
        }

        /// <summary>The least of a full scene's width and of its height that stays on screen.</summary>
        public const float LeastShown = 0.65f;

        /// <summary>
        /// Where the picture goes on a screen of this size, in the screen's units from its
        /// bottom-left, as big as it can be (Mike, 2026-12-08, from his mock-ups: the machine
        /// fills the screen and the bars overlap its topper and base). A full scene covers the
        /// screen, but never so zoomed in that less than <see cref="LeastShown"/> of it shows; a
        /// cutout is as big as fits on the screen. Either way its window is centred in the
        /// machine's space between the header and the bar, and never so big or so far over that
        /// the window leaves that space. Where the picture can't cover the screen and keep its
        /// window whole, the window wins, and the plate shows round the picture's edges.
        /// </summary>
        public static Rect Place(Vector2 screen, Rect space, float aspect, Rect window, bool cover)
        {
            float width;
            if (cover)
            {
                width = Mathf.Max(screen.x, screen.y * aspect);
                // A tall scene on a wide screen would lose its topper under the header (its wide copy is for that).
                width = Mathf.Min(width, screen.x / LeastShown, screen.y * aspect / LeastShown);
            }
            else width = Mathf.Min(screen.x, screen.y * aspect);
            float fit = Mathf.Min(space.width / (window.width * width), space.height * aspect / (window.height * width));
            if (fit < 1) width *= fit;
            float height = width / aspect;

            float x = Settle(space.center.x - window.center.x * width,
                space.xMin - window.xMin * width, space.xMax - window.xMax * width, screen.x - width);
            float y = Settle(space.center.y - window.center.y * height,
                space.yMin - window.yMin * height, space.yMax - window.yMax * height, screen.y - height);
            return new Rect(x, y, width, height);
        }

        /// <summary>
        /// One edge of the picture: nearest the centred place that keeps the window in its space
        /// (low to high) and, where it can as well, keeps the picture's edge at or past the
        /// screen's: covering it when the picture's bigger, inside it when it's smaller.
        /// </summary>
        static float Settle(float centred, float low, float high, float spare)
        {
            float from = Mathf.Max(low, Mathf.Min(0, spare)), to = Mathf.Min(high, Mathf.Max(0, spare));
            if (from <= to) return Mathf.Clamp(centred, from, to);
            return Mathf.Clamp(centred, Mathf.Min(low, high), Mathf.Max(low, high));
        }
    }
}

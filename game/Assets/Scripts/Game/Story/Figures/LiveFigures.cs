using System;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>How a character on stage is shown.</summary>
    public enum FigureStyle
    {
        /// <summary>A picture for each pose, crossfaded.</summary>
        Painted,

        /// <summary>Ink shapes made in code (<see cref="DrawnKasia"/>).</summary>
        Drawn,

        /// <summary>A 3D model skinned with the paintings (<see cref="ModelKasia"/>).</summary>
        Model,
    }

    /// <summary>
    /// An experiment (Mike, 2026-12-22): characters who move, made in code, instead of a painted
    /// pose for each expression. Kasia is the only one so far, as a drawing and as a 3D model.
    /// She's painted until the debug panel picks one, and this device remembers the pick, like the
    /// art style. The painted poses stay as they are: everyone else uses them, and so do the face
    /// squares over a game and in Contacts.
    /// </summary>
    public static class LiveFigures
    {
        const string Key = "debug.art.drawn";

        public static FigureStyle Style
        {
            get
            {
                int saved = PlayerPrefs.GetInt(Key, 0);
                return Enum.IsDefined(typeof(FigureStyle), saved) ? (FigureStyle)saved : FigureStyle.Painted;
            }
            set
            {
                PlayerPrefs.SetInt(Key, (int)value);
                PlayerPrefs.Save();
            }
        }

        /// <summary>How this character is shown now: whoever has no moving figure is always painted.</summary>
        public static FigureStyle StyleFor(string who) => who == StoryContract.People.Kasia ? Style : FigureStyle.Painted;
    }

    /// <summary>
    /// What Kasia looks like, for <see cref="LiveKasia"/> to move: give it a pose and it draws her
    /// standing that way into its texture.
    /// </summary>
    public interface IKasiaLook : IDisposable
    {
        Texture Texture { get; }

        /// <summary>
        /// Draws her as <paramref name="shown"/>, on her way to the pose <paramref name="tag"/>:
        /// <paramref name="arrived"/> is how much of the move's time has gone, 1 once she's there.
        /// </summary>
        void Draw(KasiaPose shown, string tag, float arrived);
    }
}

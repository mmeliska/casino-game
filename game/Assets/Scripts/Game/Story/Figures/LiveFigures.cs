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

        /// <summary>A 3D model skinned with the paintings (<see cref="ModelFigure"/>).</summary>
        Model,
    }

    /// <summary>
    /// An experiment (Mike, 2026-12-22): characters who move, made in code, instead of a painted
    /// pose for each expression. Everyone with painted poses is there in 3D (<see cref="FigureBuild.For"/>),
    /// and Kasia as a drawing too.
    /// They're painted until the debug panel picks one, and this device remembers the pick, like the
    /// art style. The painted poses stay as they are: the 3D ones are made from them, and so are the face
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

        /// <summary>How this character is shown now: painted, if they aren't made in the style that's picked.</summary>
        public static FigureStyle StyleFor(string who)
        {
            var build = FigureBuild.For(who);
            return build == null || Style == FigureStyle.Drawn && !build.IsDrawn ? FigureStyle.Painted : Style;
        }
    }

    /// <summary>
    /// What a character looks like, for <see cref="LiveFigure"/> to move: give it a pose and it draws her
    /// standing that way into its texture.
    /// </summary>
    public interface IFigureLook : IDisposable
    {
        Texture Texture { get; }

        /// <summary>Draws her as <paramref name="shown"/>, which is the pose <paramref name="tag"/> and whatever she's moved since.</summary>
        void Draw(FigurePose shown, string tag);
    }
}

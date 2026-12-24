using System;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// What makes one character's moving figure theirs: the poses they have, and where their joints
    /// are, in the pixels of their own paintings with y down. Left and right are the viewer's.
    /// Everything that moves a figure (<see cref="LiveFigure"/>, <see cref="FigureSkeleton"/>,
    /// <see cref="ModelFigure"/>) is the same for all of them. Someone new needs one of these, and
    /// their outlines in tools/make_figure_3d.py.
    /// </summary>
    public sealed class FigureBuild
    {
        public string Who;

        /// <summary>Their pose tags, the everyday one first.</summary>
        public string[] Tags;

        /// <summary>The pose for a tag; the everyday one for a tag they don't have.</summary>
        public Func<string, FigurePose> PoseFor;

        /// <summary>There's a drawing of them too, not only the 3D model. Only Kasia has one.</summary>
        public bool IsDrawn;

        /// <summary>The page they're drawn on: wider than the painting, with its middle in the same place, so an arm has room to swing.</summary>
        public float Left, Width, Height;

        /// <summary>The base of the neck, where the head turns, the waist, where the back leans, and the shoulders, in the everyday pose.</summary>
        public Vector2 NeckBase, Waist, ShoulderL, ShoulderR;

        /// <summary>The line down the middle of the chest, and where a shrug starts at the neck and is all there.</summary>
        public float Middle, NeckL, NeckR, ShrugsL, ShrugsR;

        // Heights where one part of them becomes the next: the head above the chin and none of it
        // below the collar, and so on down.
        public float Chin, Collar, ShoulderTop, ShoulderEnd, ChestEnd, WaistEnd;

        /// <summary>From here down the hips' shift dies away, to nothing at the feet; and the same for a turn.</summary>
        public float HipsEnd, FeetFrom, TurnsFrom, TurnsTo;

        /// <summary>Where they're seen from, on the page and in front of it. Far enough off that their hands aren't big.</summary>
        public Vector3 SeenFrom;

        /// <summary>The page's width beside its height.</summary>
        public float Aspect => Width / Height;

        /// <summary>How much a height goes with the head: all of it above the chin.</summary>
        public float OfHead(float y) => 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Chin, Collar, y));

        /// <summary>How much a height moves with the hips: none at the feet, all of it from the hips up.</summary>
        public float OverFeet(float y) => 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(HipsEnd, FeetFrom, y));

        /// <summary>How much a height leans with the back: none below the waist, all of it at the chest.</summary>
        public float OfChest(float y) => 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(ChestEnd, WaistEnd, y));

        /// <summary>A pose to read off a painting: how the body and the head are held, before the face and the arms.</summary>
        public static FigurePose Stand(float sway, float lean, float tilt, float turn, float nod, float headX = 0, float headY = 0) => new FigurePose
        {
            [Part.Sway] = sway, [Part.Lean] = lean, [Part.Tilt] = tilt, [Part.Turn] = turn, [Part.Nod] = nod,
            [Part.HeadX] = headX, [Part.HeadY] = headY,
        };

        /// <summary>Gives a pose an arm by where its painting has the elbow and the wrist (<see cref="FigureSkeleton.Reach"/>).</summary>
        public void Reach(FigurePose pose, bool left, Vector2 elbow, Vector2 wrist, float plant) =>
            new FigureSkeleton(this).Reach(pose, left, elbow, wrist, plant);

        /// <summary>The build of a character who can move, or null for everyone who's only painted.</summary>
        public static FigureBuild For(string who)
        {
            switch (who)
            {
                case StoryContract.People.Kasia: return KasiaFigure.Build;
                case StoryContract.People.Dot: return DotFigure.Build;
                case StoryContract.People.Juan: return JuanFigure.Build;
                case StoryContract.People.Jeff: return JeffFigure.Build;
                case StoryContract.People.Kristi: return KristiFigure.Build;
                case StoryContract.People.Gus: return GusFigure.Build;
                case StoryContract.People.Mitch: return MitchFigure.Build;
                case StoryContract.People.Sam: return SamFigure.Build;
                case StoryContract.People.Chris: return ChrisFigure.Build;
                case StoryContract.People.Curtis: return CurtisFigure.Build;
                case StoryContract.People.Jalen: return JalenFigure.Build;
                case StoryContract.People.Rosa: return RosaFigure.Build;
                case StoryContract.People.Ray: return RayFigure.Build;
                case StoryContract.People.Pete: return PeteFigure.Build;
                case StoryContract.People.Doreen: return DoreenFigure.Build;
                case StoryContract.People.Raffy: return RaffyFigure.Build;
                case MaidOfHonorFigure.Who: return MaidOfHonorFigure.Build;
                case BridesBrotherFigure.Who: return BridesBrotherFigure.Build;
                case TruckerFigure.Who: return TruckerFigure.Build;
                default: return null;
            }
        }
    }
}

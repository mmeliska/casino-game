using System.Collections.Generic;
using Starflare.Darts;
using UnityEngine;

namespace Starflare.Game
{
    /// <summary>
    /// Who plays darts at Kasia's Tap, and how well: faces from the crowd roster who drink there.
    /// Each throws the same every night, so you get to know them, and any night has one of each
    /// kind in: someone easy, someone decent and someone sharp. Who's which is proposed (Claude,
    /// 2026-12-31), to tune; none of them is in the story.
    /// </summary>
    public static class DartsRegulars
    {
        /// <summary>Liam, Eddie, Sol and Manny.</summary>
        static readonly string[] Easy = { "avatars-1_r1c1", "avatars-2_r2c2", "avatars-5_r2c2", "avatars-6_r2c1" };

        /// <summary>Marcus, Lourdes, Duane and Leon.</summary>
        static readonly string[] Decent = { "avatars-2_r1c2", "avatars-3_r1c1", "avatars-3_r1c2", "avatars-4_r2c2" };

        /// <summary>Russ and Alma.</summary>
        static readonly string[] Sharp = { "avatars-4_r1c2", "avatars-7_r2c2" };

        /// <summary>Everyone who might be in, for the roster's checks.</summary>
        public static IEnumerable<string> All
        {
            get
            {
                foreach (var kind in new[] { Easy, Decent, Sharp })
                    foreach (string id in kind) yield return id;
            }
        }

        /// <summary>Tonight's three, by the night, so a reload finds the same people in.</summary>
        public static DartsPlayer[] Tonight(int night, IEnumerable<CrowdFace> roster)
        {
            var names = new Dictionary<string, string>();
            foreach (var face in roster) names[face.id] = face.FirstName;
            DartsPlayer One(string kind, string[] ids, double spread)
            {
                string id = Crowd.Pick(night, $"{KasiasTap.PlaceId}/darts/{kind}", ids, null, 1)[0];
                return new DartsPlayer(names.TryGetValue(id, out string name) && !string.IsNullOrEmpty(name) ? name : "A regular", id, spread);
            }
            return new[]
            {
                One("easy", Easy, DartsPlayer.Easy),
                One("decent", Decent, DartsPlayer.Decent),
                One("sharp", Sharp, DartsPlayer.Sharp),
            };
        }

        public static Dictionary<string, Sprite> Faces(IEnumerable<DartsPlayer> players)
        {
            var faces = new Dictionary<string, Sprite>();
            foreach (var player in players) faces[player.Face] = Art.Face(player.Face);
            return faces;
        }
    }
}

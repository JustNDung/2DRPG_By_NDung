using UnityEngine;

namespace Ashfall
{
    // Direct references keep the original imports and the campaign's animation clips intact.
    public sealed class ExpeditionArt : ScriptableObject
    {
        public Font type;
        public Texture2D hero, icons, floor, brick, lamp, grass, door, rock, flag, redFlag;
        public Texture2D[] castle, grove, cat, ghost;
        public Texture2D runner, sprint, slash, warden, oracle, tide, regent, fire;
        public AudioClip music, hit, cut, dash, heal, pulse, death, click;
    }
}

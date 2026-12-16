using UnityEngine;

namespace Ashfall
{
    public sealed class ChapterAssets : ScriptableObject
    {
        public GameObject[] enemies;
        public GameObject[] props;
        public ItemData_Equipment[] weapons, coats, flasks;
        public ItemData_Equipment amulet;
        public ItemData[] materials;
        public Texture2D[] portraits, tiles, scenery, pulses;
        public AudioClip[] themes;
        public Texture2D burn;
    }
}

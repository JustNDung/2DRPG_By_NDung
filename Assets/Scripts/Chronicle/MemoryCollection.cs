using UnityEngine;

namespace Ashfall
{
    // Kept separate so loading the campaign doesn't load the whole artwork collection.
    public sealed class MemoryCollection : ScriptableObject
    {
        public Texture2D[] pictures;
        public AudioClip[] sounds;
    }
}

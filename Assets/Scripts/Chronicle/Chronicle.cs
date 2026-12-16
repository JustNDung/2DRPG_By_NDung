using System.Collections.Generic;

namespace Ashfall
{
    public enum Trial { Relay, Rescue, Siege, Hunt, Recall, Ascent, Breach, Escape, Vigil, Reckoning }
    public enum Cast { Hood, Shady, Spirit, Mage, Bringer }
    public enum FoeKind { Small, Medium, Big, Shady, Skeleton, Archer, Lizard, Fire, Dark, Bringer }

    public sealed class Tale
    {
        public readonly Trial Trial;
        public readonly string Title, Opening, Discovery, Objective, Tip;
        public readonly Cast Speaker;
        public readonly int Width;
        public readonly FoeKind[] Guard;
        public int Index => (int)Trial;
        public int Chapter => Index / 2;
        public string Act => Chronicle.Acts[Chapter];
        public string Voice => Chronicle.Voices[(int)Speaker];

        public Tale(Trial trial, string title, Cast speaker, string opening, string discovery,
            string objective, string tip, int width, params FoeKind[] guard)
        {
            Trial = trial;
            Title = title;
            Speaker = speaker;
            Opening = opening;
            Discovery = discovery;
            Objective = objective;
            Tip = tip;
            Width = width;
            Guard = guard;
        }
    }

    public static class Chronicle
    {
        public static readonly string[] Acts = { "The Missing Hour", "A Borrowed Face", "The Glass Orchard",
            "Ash in the Archive", "The Last Toll" };
        public static readonly string[] Voices = { "Red Hood", "Shady", "The keeper", "The fire wizard", "Bringer of Death" };
        public static readonly Tale[] Levels = {
            new Tale(Trial.Relay, "The unlit road", Cast.Hood,
                "The village bell rang twelve times. My brother vanished on the thirteenth. Light the old posts. He always follows the lamps home.",
                "A child's scarf hangs from the last post. Its shadow keeps walking. You follow it into the trees.",
                "Dash past the three lamps", "A/D move, Shift dash, Space jump, left click strike. Esc for skills.", 48,
                FoeKind.Small, FoeKind.Small, FoeKind.Medium),
            new Tale(Trial.Rescue, "Names in the moss", Cast.Shady,
                "Don't touch my hood. I can still hear her calling. The slimes swallowed our names. Find the three pieces of mine.",
                "The pieces spell Ivo. The little shade curls his hand around yours. A line of archers bars the bridge.",
                "Gather the three name fragments", "Jump onto the ledges. Q counters a strike and calls a mirage.", 49,
                FoeKind.Medium, FoeKind.Lizard, FoeKind.Big),
            new Tale(Trial.Siege, "The bell bridge", Cast.Hood,
                "Ivo knows the tune I used to whistle. Hold this bridge while I sing it. We have to know whether the other shades remember.",
                "Every shade on the river sings back. The gate captain orders the archers to aim at their own shadows.",
                "Break two waves of guards", "Counter at the warning flash. Hold right mouse, aim and release.", 30,
                FoeKind.Skeleton, FoeKind.Archer, FoeKind.Lizard, FoeKind.Archer),
            new Tale(Trial.Hunt, "A captain's oath", Cast.Shady,
                "The captain made a promise. No one would die in his ward. The bell keeps that promise by taking our shadows first.",
                "The captain drops the orchard key. A blue crystal inside it holds the sound of a heartbeat.",
                "Defeat the captain and his patrol", "The bouncing sword chains between nearby enemies.", 54,
                FoeKind.Archer, FoeKind.Shady, FoeKind.Skeleton, FoeKind.Skeleton),
            new Tale(Trial.Recall, "Two places at once", Cast.Spirit,
                "I grew these crystals from the last minute of every life. Leave one at the blue shrine. Take its fruit, then blink back to me.",
                "Inside the fruit you see the keeper winding the bell backwards. The missing hour has been stored here for years.",
                "Anchor a crystal and blink home", "F at blue, touch gold, then F again before the crystal fades.", 36,
                FoeKind.Shady, FoeKind.Lizard),
            new Tale(Trial.Ascent, "The keeper's harvest", Cast.Spirit,
                "My hands are empty now. Carry those minutes up the terraces. If the furnace takes them, Ivo will forget his sister's song.",
                "At the summit, a wizard feeds handwritten names into the furnace. He has kept one page aside.",
                "Collect four minutes on the stairs", "Jump between terraces. F sends a crystal after the closest foe.", 48,
                FoeKind.Lizard, FoeKind.Dark, FoeKind.Archer),
            new Tale(Trial.Breach, "The furnace ledger", Cast.Mage,
                "I burned the names to keep the dead from answering the bell. Yours is the last page. Read it before you judge me.",
                "Your name is signed beneath the captain's oath. In another turn of the hour you were the one who ordered the gates sealed.",
                "Ignite three seals and clear the guard", "Cast F beside each seal. Use the piercing sword through a line.", 49,
                FoeKind.Skeleton, FoeKind.Fire, FoeKind.Dark, FoeKind.Fire),
            new Tale(Trial.Escape, "A burning signature", Cast.Hood,
                "The ink caught fire when you touched it. Run! I'll carry Ivo. You take the page and keep that fire off our heels.",
                "You escape with half the page. The surviving words read 'until the keeper brings death back to the ward'.",
                "Outrun the fire to the east door", "Dash and jump. Cast crystals in bursts to cover the escape.", 64,
                FoeKind.Shady, FoeKind.Lizard, FoeKind.Shady, FoeKind.Skeleton),
            new Tale(Trial.Vigil, "Choir of the lost", Cast.Shady,
                "I remember my name now. The others need a little time. Hold the shadows in the tower until the last note fades.",
                "The shadows stand still. A tall figure sets a rusted bell clapper at your feet. He has been waiting for permission.",
                "Hold the moon dial for 16 seconds", "Stand in the blue circle. R traps foes. Press their letters.", 32,
                FoeKind.Shady, FoeKind.Skeleton, FoeKind.Dark, FoeKind.Archer, FoeKind.Fire, FoeKind.Shady),
            new Tale(Trial.Reckoning, "The thirteenth bell", Cast.Bringer,
                "You asked me to spare this town. I have obeyed you for a hundred winters. Break the oath in combat and choose what the bell remembers.",
                "The clapper lies between two hands. Red Hood offers to ring the bell for everyone. Ivo asks for just one more sunrise.",
                "Break the Bringer's oath", "Shift through the spell marks. R and the marked keys call allies.", 32,
                FoeKind.Bringer)
        };

        // Keys match the serialized skill tree, including its original spellings.
        public static IEnumerable<string> Skills(int i)
        {
            yield return "Dash";
            yield return "Dash - \"Here I am\"";
            yield return "Time mirage";
            if (i >= 1)
            {
                yield return "Parry";
                yield return "Parry - Hp/Energy";
                yield return "Parry with a mirage";
                yield return "Dodge";
                yield return "Dodge mirage";
            }
            if (i >= 2)
            {
                yield return "Sword throw";
                yield return "Dash - \"Actually here I am\"";
                yield return "Aggresive mirage";
            }
            if (i >= 3)
            {
                yield return "Time stop";
                yield return "Vulnerability";
                yield return i < 5 ? "Bouncy sword" : i < 8 ? "Bullet sword" : "Chainsaw sword";
            }
            if (i >= 4) yield return "Crystal";
            if (i == 4) yield return "Mirage blink";
            if (i >= 5)
            {
                yield return "Explosion";
                yield return "Controlled destruction";
                yield return i == 5 || i == 8 ? "Crystal mirage" : "Multiple mirage";
            }
            if (i == 6 || i == 7) yield return "Mutiple destruction";
            if (i >= 8) yield return "Blackhole";
        }
    }
}

using UnityEngine;
using static UnityEngine.TextAnchor;

namespace Ashfall
{
    internal enum Page { Title, Play, Pause, Draft, Victory, Defeat, Campaign, Confirm, Guide, Book }

    internal sealed class ExpeditionMenu : Landscape
    {
        private static readonly string[] StartRows = { "Story chapters", "Start expedition", "Classic campaign", "Field guide", "Quit" };
        private static readonly string[] ResultRows = { "Retry seed", "New expedition", "Title screen" };
        private static readonly int[] IconX = { 6, 9, 2, 0, 7, 4 }, IconY = { 5, 10, 8, 6, 17, 18 };
        public ExpeditionMenu(ExpeditionArt assets) : base(assets) { }

        public static int Count(Page page)
        {
            switch (page)
            {
                case Page.Title: return StartRows.Length;
                case Page.Book: return Chronicle.Levels.Length;
                case Page.Pause: return 4;
                case Page.Draft: case Page.Confirm: return 2;
                case Page.Guide: return 1;
                default: return 3;
            }
        }

        private static Rect Bounds(Page p, int i)
        {
            switch (p)
            {
                case Page.Title: return new Rect(54, 149 + i * 30, 210, 27);
                case Page.Book: return new Rect(207 + i % 2 * 196, 87 + i / 2 * 40, 189, 33);
                case Page.Draft: return new Rect(79 + 248 * i, 119, 234, 134);
                case Page.Pause: return new Rect(183, 104 + 32 * i, 274, 28);
                case Page.Guide: return new Rect(210, 274, 220, 28);
                default: return new Rect(202, 166 + i * 33, 236, 28);
            }
        }

        public static int Hover(Page page, Vector2 pos)
        {
            for (int i = 0; i < Count(page); i++) if (Bounds(page, i).Contains(pos)) return i;
            return -1;
        }

        public void Render(Encounter b, Page page, int selected, int seed, bool mute)
        {
            BeginFrame();
            bool home = page == Page.Title || page == Page.Guide || page == Page.Campaign || page == Page.Confirm || page == Page.Book;
            if (home) Cover(); else World(b);
            if (page == Page.Play) Hud(b);
            else if (page == Page.Title)
            {
                Gem(60, 53, 4, Gold);
                Box(71, 53, 28, 1, Gold);
                Label("N D U N G    /    0 2", 108, 53, 194, 10, Gold);
                Label("ASHFALL", 50, 96, 330, 62, Paper, MiddleLeft, true);
                Label("T H E   T H I R T E E N T H   B E L L", 56, 132, 310, 11, Mint);
                Rows(page, selected, StartRows);
                Label(selected == 1 ? $"SEED  {seed:D6}     [R] Reroll    [0-9] Edit" :
                    selected == 0 ? "The Thirteenth Bell    /    5 chapters" : "Ashfall    /    The Ninth Gate", 55, 312, 351, 10, Paper);
                Label("Arrows to choose    Enter to select", 55, 334, 320, 9, Soft);
                Label(Screen.fullScreen ? "[F11] Windowed" : "[F11] Fullscreen", 453, 334, 148, 10, Paper, MiddleRight);
            }
            else
            {
                Box(0, 0, 640, 360, Alpha(Ink, .88f));
                if (page == Page.Book) Book(selected);
                else if (page == Page.Draft) Draft(b, selected);
                else if (page == Page.Guide)
                {
                    Heading("Field guide", "EXPEDITION");
                    string[] lines = {
                        "A / D       Move     Space to jump     S + Space to drop",
                        "J / Click   Hold for a three-hit chain, even in midair",
                        "Shift       Dash through a red ! to counter and recharge",
                        "K / RMB     At full charge, burst and erase projectiles",
                        "E           Enter the right gate after clearing the room",
                        "Esc         Pause, inspect relics or change settings",
                        "E at blue arches warps. Climb for the gold cache."
                    };
                    for (int i = 0; i < lines.Length; i++) Label(lines[i], 108, 115 + 20 * i, 462, 11, i == 6 ? Mint : Paper);
                    Rows(page, selected, "Back");
                }
                else if (page == Page.Pause)
                {
                    Heading("Paused", $"SEED  {b.Seed:D6}     /     ROOM  {b.Room.Index + 1} OF 9");
                    Rows(page, selected, "Resume", Calm ? "Motion       Reduced" : "Motion       Full",
                        mute ? "Sound        Off" : "Sound        On", "Leave run");
                    for (int i = 0; i < b.Ranks.Length; i++)
                        if (b.Ranks[i] > 0)
                        {
                            int x = 104 + i % 3 * 149, y = 254 + i / 3 * 27;
                            Icon(IconX[i], IconY[i], x, y - 10, 20);
                            Label($"{Encounter.Titles[i]} x{b.Ranks[i]}", x + 24, y, 122, 10, Paper);
                        }
                    Center("A/D Move   Space Jump   J Strike   Shift Dash   K Burst   E Gate", 318, 10, Soft);
                }
                else if (page == Page.Campaign || page == Page.Confirm)
                {
                    bool confirm = page == Page.Confirm;
                    Heading(confirm ? "Replace save?" : "Campaign", "ORIGINAL STORY");
                    Center(confirm ? "Starting over deletes your existing campaign save." : "Your expedition and campaign progress are separate.", 129, 11, confirm ? Red : Soft);
                    if (confirm) Rows(page, selected, "Cancel", "Delete and start over");
                    else Rows(page, selected, "Play campaign", "New campaign", "Back");
                }
                else
                {
                    Heading(page == Page.Victory ? "Dawn breaks" : "Fallen", $"SEED  {b.Seed:D6}    /    {Route.Regions[b.Room.Region].ToUpperInvariant()}");
                    Center($"Room {b.Room.Index + 1} of 9    /    {b.Kills} defeated", 126, 13, Gold);
                    Rows(page, selected, ResultRows);
                }
            }
            EndFrame();
        }

        public static readonly Rect MemoryButton = new Rect(446, 319, 158, 26);

        private void Book(int selected)
        {
            int cleared = ChapterSession.Cleared;
            Center("C A M P A I G N     /     " + cleared + " OF 10", 26, 10, Gold);
            Center("The Thirteenth Bell", 54, 27, Paper);
            for (int i = 0; i < Chronicle.Levels.Length; i++)
            {
                var r = Bounds(Page.Book, i);
                var t = Chronicle.Levels[i];
                if (i % 2 == 0)
                    Label($"{t.Chapter + 1}   {t.Act}", 30, r.center.y, 175, 11, Gold);
                bool focus = i == selected;
                bool locked = i > cleared;
                Box(r.x, r.y, r.width, r.height, focus ? Gold : C(0x1a2841));
                if (i < cleared) Gem(r.x + 11, r.center.y, 4, focus ? Ink : Mint);
                Label(locked ? "-  Sealed  -" : t.Title, r.x + 17, r.center.y, r.width - 20, 11,
                    focus ? Ink : locked ? C(0x8b9bb0) : Paper, MiddleLeft, focus);
            }
            Center(selected > cleared ? "Clear the previous passage to open this one." :
                Chronicle.Levels[selected].Objective, 305, 12, Mint);
            Label("Arrows   Choose      Enter   Play      Esc   Back", 31, 332, 398, 10, Soft);
            Box(446, 319, 158, 26, C(0x253e50));
            Label(MemoryGame.Restored(selected) ? "[Tab] Memory  +30 HP" : "[Tab] Memory pairs",
                446, 332, 158, 10, Mint, MiddleCenter);
        }

        private void Rows(Page page, int selected, params string[] labels)
        {
            for (int i = 0; i < labels.Length; i++)
            {
                var r = Bounds(page, i);
                bool focus = i == selected;
                Box(r.x, r.y, r.width, r.height, focus ? Gold : Alpha(C(0x18223a), .84f));
                Box(r.x, r.y, 2, r.height, focus ? Paper : C(0x465372));
                if (focus) Gem(r.x + 14, r.center.y, 4, Ink);
                Label(labels[i], r.x + 27, r.center.y, r.width - 36, 13, focus ? Ink : Paper, MiddleLeft, focus);
            }
        }

        private void Center(string s, int y, int size, Color c) => Label(s, 0, y, 640, size, c, MiddleCenter);
        private void Heading(string title, string kicker)
        {
            Center(kicker, 40, 10, Gold);
            Center(title, 73, 29, Paper);
        }

        private void Draft(Encounter b, int selected)
        {
            Heading("Choose your passage", $"NEXT    /    {Route.Regions[(b.Room.Index + 1) / 3].ToUpperInvariant()}");
            for (int i = 0; i < 2; i++)
            {
                var r = Bounds(Page.Draft, i);
                int pick = b.Offer(i == 1);
                Color accent = i == 0 ? Mint : Gold;
                Box(r.x, r.y, r.width, r.height, selected == i ? accent : C(0x394861));
                Box(r.x + 2, r.y + 2, r.width - 4, r.height - 4, C(0x111a30));
                Label(i == 0 ? "REFUGE   /   +22 HP" : "PERIL   /   +1 FOE", r.x, r.y + 17, r.width, 11, accent, MiddleCenter);
                Icon(IconX[pick], IconY[pick], r.center.x - 17, r.y + 29, 34);
                Label(Encounter.Titles[pick] + "  x" + (i + 1), r.x, r.y + 80, r.width, 14, Paper, MiddleCenter, true);
                Label(Encounter.Effects[pick], r.x, r.y + 105, r.width, 11, Soft, MiddleCenter);
                if (selected == i) Gem(r.center.x, r.yMax, 6, accent);
            }
            Center("Effects stack for this run. Peril grants two copies.", 280, 11, Soft);
            Center("A / D   Choose       Enter   Equip and travel", 310, 11, Paper);
        }

        private void Hud(Encounter b)
        {
            Box(12, 12, 191, 49, Alpha(Ink, .93f));
            Icon(0, 1, 19, 16, 18);
            Label($"{b.Hp} / {b.MaxHp}", 42, 24, 100, 11, Paper, MiddleLeft, true);
            Label(b.Cooldown <= 0 ? "DASH" : $"{b.Cooldown:0.0}s", 135, 24, 58, 10, b.Cooldown <= 0 ? Mint : Soft, MiddleRight);
            Bar(22, 36, 171, 7, (float)b.Hp / b.MaxHp, Red);
            Bar(22, 48, 171, 4, b.Energy / 100f, Mint);
            if (b.Energy >= 100)
            {
                Box(12, 63, 110, 17, Ink);
                Label("[K] BURST READY", 19, 71, 100, 10, Mint);
            }
            Box(422, 12, 206, 49, Alpha(Ink, .93f));
            Label(Route.Regions[b.Room.Region], 432, 25, 165, 12, Paper, MiddleLeft, true);
            Label($"{b.Room.Index + 1}/9", 582, 25, 35, 10, Gold, MiddleRight);
            for (int i = 0; i < 9; i++)
                Gem(437 + i * 11, 46, i % 3 == 2 ? 4 : 3, i < b.Room.Index ? Mint : i == b.Room.Index ? Gold : C(0x536077));
            Label(b.Clear ? "Gate >" : $"{b.Enemies.Count} left", 542, 45, 75, 10, b.Clear ? Mint : Soft, MiddleRight);
            if (b.Room.Boss && !b.Clear)
            {
                var boss = b.Enemies.Find(f => f.Boss);
                if (boss != null)
                {
                    Box(209, 12, 207, 39, Alpha(Ink, .92f));
                    Label(Route.Names[(int)boss.Kind], 209, 25, 207, 12, boss.Angry ? Red : Gold, MiddleCenter);
                    Bar(220, 37, 185, 5, (float)boss.Hp / boss.MaxHp, Red);
                }
            }
            Box(0, 330, 640, 30, Alpha(Ink, .94f));
            Center(b.AtGate ? "[E]   Cross the gate" : b.NearWest ? "[E]   Warp to the east balcony" :
                b.NearEast ? "[E]   Return to the west arch" : b.Clear ? (b.Room.GateY > 0 ?
                "Room clear   /   Jump up to the glowing gate on the right" : "Room clear   /   Find the gate on the right  >") :
                b.Room.Index == 0 ? "A/D Move   Space Jump   J Strike   Shift Dash   K Burst   Esc Pause" :
                "Dash through a red ! to counter    /    Green vials restore health", 345, 11, b.Clear ? Mint : Paper);
        }

        private void Bar(int x, int y, int w, int h, float ratio, Color color)
        {
            Box(x, y, w, h, C(0x303951));
            Box(x, y, w * Mathf.Clamp01(ratio), h, color);
        }
    }
}

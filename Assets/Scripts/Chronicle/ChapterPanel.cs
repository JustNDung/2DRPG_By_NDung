using UnityEngine;
using static UnityEngine.TextAnchor;

namespace Ashfall
{
    internal sealed class ChapterPanel : Canvas2D
    {
        private readonly ChapterAssets kit;
        public ChapterPanel(ExpeditionArt art, ChapterAssets kit) : base(art) { this.kit = kit; }

        public void Render(Tale t, StoryPage page, string status, string gear, bool choice,
            System.Collections.Generic.List<SpriteRenderer> marks, bool fruit)
        {
            BeginFrame(true);
            if (page == StoryPage.Play)
            {
                for (int i = 0; i < marks.Count; i++)
                {
                    if (!marks[i].enabled || (fruit && i == 1)) continue;
                    var where = Pointer(Camera.main.WorldToScreenPoint(marks[i].transform.position));
                    float y = where.y - 24 + 2 * Mathf.Sin(3 * Time.time + i);
                    if (y < 60 || where.x < -10 || where.x > 650) continue;
                    Color color = t.Trial == Trial.Recall && i == 0 ? Mint : Gold;
                    Glow(where.x, y, 40, Alpha(color, .68f));
                    Gem(where.x, y, 7, Ink);
                    Gem(where.x, y, 5, color);
                    Gem(where.x, y, 2, Paper);
                }
                Box(160, 9, 320, 36, Alpha(Ink, .91f));
                Label($"0{t.Chapter + 1}   /   {t.Title}     [Esc]", 162, 19, 316, 9, Gold, MiddleCenter);
                Label(status, 162, 34, 316, 11, Paper, MiddleCenter, true);
                EndFrame();
                return;
            }
            Box(0, 0, 640, 360, Alpha(Ink, .70f));
            Box(41, 41, 558, 276, Alpha(C(0x10192d), .96f));
            Box(41, 41, 558, 1, Gold);
            Label($"CHAPTER  {t.Chapter + 1}     /     {t.Act.ToUpperInvariant()}", 65, 64, 500, 10, Gold);
            string title = t.Title, speaker = t.Voice, body = t.Opening, task = t.Objective, hint = t.Tip;
            string keys = "Enter   Begin      /      M   Title";
            if (page == StoryPage.Pause || page == StoryPage.Lost)
            {
                title = page == StoryPage.Pause ? "The hour holds" : "The hour repeats";
                body = "A/D move    Space jump    Shift dash\nLeft click strike    Right click throw\nQ parry    F crystal    R black hole    1 flask\nC gear    B craft    K skills    O options";
                speaker = "Campaign controls";
                keys = page == StoryPage.Pause ? "Esc   Resume     /     T   Retry     /     M   Title" : "Enter   Retry     /     M   Title";
            }
            if (page == StoryPage.Cleared)
            {
                title = "Passage secured";
                speaker = t.Title;
                body = t.Discovery;
                task = t.Index < 9 ? "Next   /   " + Chronicle.Levels[t.Index + 1].Title : "The choice is yours";
                hint = "Your progress is saved in the chapter book.";
                keys = "Enter   Continue     /     M   Title";
            }
            if (page == StoryPage.Choice)
            {
                title = "Who rings the bell?";
                speaker = choice ? "Ivo" : "Red Hood";
                body = choice ? "Give me the clapper. I'll keep the hour safe. One morning is all I ask." :
                    "Let me sing the names as I ring it. Whatever comes next, no one has to go alone.";
                task = choice ? "<     Lend Ivo one sunrise     >" : "<     Let Red Hood ring     >";
                hint = "Left and right arrows change the ending.";
                keys = "Enter   Decide";
            }
            if (page == StoryPage.End)
            {
                title = choice ? "One more morning" : "The first true dawn";
                speaker = choice ? "Ivo" : "Red Hood";
                body = choice ? "Ivo eats hot bread on the bridge. When the sun sets he walks back to the tower alone. Years later the children still hear him whistle before the hour turns." :
                    "The bell rings once for each name. Ivo takes his sister's hand. For the first time in a century, the villagers see their own shadows lengthen in the dawn.";
                task = "The end    /    All ten passages unlocked";
                hint = "Replay the final duel to choose the other ending.";
                keys = "Enter   Return to title";
            }
            Label(title, 64, 93, 510, 23, Paper, MiddleLeft, true);
            Box(66, 116, 506, 1, C(0x324258));
            Cast role = page == StoryPage.Choice || page == StoryPage.End ? choice ? Cast.Shady : Cast.Hood : t.Speaker;
            Portrait(role);
            Label(speaker, 202, 136, 380, 12, Mint, MiddleLeft, true);
            float baseline = 157;
            foreach (var line in body.Split('\n'))
            {
                string rest = line;
                while (rest.Length > 0)
                {
                    int cut = rest.Length > 53 ? rest.LastIndexOf(' ', 53) : rest.Length;
                    if (cut < 1) cut = rest.Length;
                    Label(rest.Substring(0, cut), 202, baseline, 378, 11, Paper);
                    baseline += 15;
                    rest = rest.Substring(cut).TrimStart();
                }
            }
            Label(task, 65, 225, 509, 13, Gold, MiddleLeft, true);
            Label(hint, 65, 245, 510, 11, Paper);
            Label(gear, 65, 264, 510, 10, Soft);
            Box(41, 283, 558, 34, C(0x1f3144));
            Label(keys, 44, 300, 552, 11, Mint, MiddleCenter, true);
            EndFrame();
        }

        private void Portrait(Cast cast)
        {
            int n = (int)cast;
            var tex = kit.portraits[n];
            int frame = (int)(Time.unscaledTime * 5);
            Glow(126, 172, 128, Alpha(Mint, .42f));
            switch (cast)
            {
                case Cast.Hood: Image(tex, 3, 6, 238, 282, White, frame % 4, 12, 11); break;
                case Cast.Shady: Image(tex, 84, 126, 85, 85, White, frame % 2, 8, 9); break;
                case Cast.Spirit: Image(tex, 95, 112, 59, 104, White); break;
                case Cast.Mage: Image(tex, 20, 65, 207, 207, White, frame % 10, 10, 1); break;
                default: Image(tex, 80, 91, 181, 120, White, frame % 6, 8, 8, true); break;
            }
        }
    }
}

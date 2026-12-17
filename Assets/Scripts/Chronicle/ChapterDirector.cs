using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ashfall
{
    internal enum StoryPage { Intro, Play, Pause, Lost, Cleared, Choice, End }

    public sealed class ChapterDirector : MonoBehaviour
    {
        private Tale tale;
        private Player player;
        private ChapterAssets kit;
        private StageSet world;
        private Passage passage;
        private ChapterPanel panel;
        private StoryPage page;
        private Crystal_Skill crystal;
        private readonly List<SpriteRenderer> marks = new List<SpriteRenderer>();
        private readonly List<EnemyStats> patrol = new List<EnemyStats>();
        private int score, spawned;
        private float held, elapsed, nextBurn;
        private bool ready, anchor, fruit, opened, choice;
        private SpriteRenderer fire, gate;
        private string gear;
        private static readonly HashSet<string> CastleRoots = new HashSet<string> {
            "Grid", "CheckpointHolder", "Background", "Decorations", "BODFightArena", "EnemyHolder",
            "AreaSound", "Deadzone", "Particle System"
        };

        private IEnumerator Start()
        {
            tale = Chronicle.Levels[ChapterSession.Current];
            foreach (var go in gameObject.scene.GetRootGameObjects())
                if (CastleRoots.Contains(go.name)) go.SetActive(false);
            foreach (var enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None)) enemy.gameObject.SetActive(false);
            kit = Resources.Load<ChapterAssets>("Chapters");
            var art = Resources.Load<ExpeditionArt>("Ashfall");
            panel = new ChapterPanel(art, kit);
            player = PlayerManager.instance.player;
            player.transform.position = new Vector3(3, 1.5f);
            world = new StageSet(new GameObject(tale.Title).transform, tale, kit, art);
            BuildTrial(art);
            yield return new WaitUntil(() => SaveManager.isLoaded);
            yield return null;
            var skills = SkillManager.instance;
            skills.parry.cooldown = 1.25f;
            skills.blackHole.cooldown = 9;
            skills.dash.cooldown = .85f;
            crystal = skills.crystal;
            crystal.Cast += OnCast;
            crystal.Blink += OnBlink;
            Equip();
            PrepareRoom();
            AudioManager.instance.playBGM = false;
            var music = gameObject.AddComponent<AudioSource>();
            music.clip = kit.themes[tale.Index == 9 ? 5 : tale.Chapter];
            music.loop = true;
            music.volume = .2f;
            music.Play();
            ready = true;
            if (ChapterSession.Room == 0) Show(StoryPage.Intro);
            else BeginRoom();
        }

        private void PrepareRoom()
        {
            int room = ChapterSession.Room;
            passage = room < 2 ? new Passage(world, tale.Index, room, kit, Resources.Load<ExpeditionArt>("Ashfall")) : null;
            world.Frame(passage);
            world.Warp(player, new Vector2((passage?.Start ?? 0) + 3, 1.4f));
        }

        private void BeginRoom()
        {
            if (passage != null) passage.Populate(kit);
            else Spawn(tale.Trial == Trial.Siege || tale.Trial == Trial.Vigil ? 2 : tale.Guard.Length);
            Show(StoryPage.Play);
        }

        private void NextRoom()
        {
            ChapterSession.Room++;
            player.characterStats.IncreaseHealthBy(55);
            PrepareRoom();
            BeginRoom();
        }

        private void Equip()
        {
            var bag = Inventory.instance;
            var hero = player.characterStats;
            hero.maxHp.SetDefaultValue(MemoryGame.Restored(tale.Index) ? 330 : 300);
            hero.physicalDamage.SetDefaultValue(22);
            hero.magicalDamage.SetDefaultValue(17);
            var sword = kit.weapons[tale.Chapter];
            var flask = kit.flasks[tale.Index % 3];
            bag.EquipItem(sword);
            bag.EquipItem(kit.coats[tale.Chapter % 3]);
            bag.EquipItem(flask);
            if (tale.Index >= 3) bag.EquipItem(kit.amulet);
            foreach (var item in kit.materials)
                for (int i = 0; i < 4; i++) bag.AddItem(item);
            hero.currentHp = hero.GetMaxHp();
            hero.onHealthChanged?.Invoke();
            gear = sword.itemName + "   /   " + flask.itemName;
        }

        private void BuildTrial(ExpeditionArt art)
        {
            gate = world.Draw(kit.pulses[0], world.Exit, 1.1f, 2, 2, "FX", 3);
            gate.enabled = false;
            // Alternate high lanes in the final rooms leave the floor route clear.
            if (tale.Trial == Trial.Relay || tale.Trial == Trial.Breach || tale.Trial == Trial.Recall)
            {
                world.Ground(13, 2.25f, 5);
                world.Ground(19, 4.35f, 6);
                world.Ground(25, 2.25f, 5);
            }
            if (tale.Trial == Trial.Vigil || tale.Trial == Trial.Reckoning)
            {
                world.Ground(6, 2.2f, 6);
                world.Ground(tale.Width - 6, 2.2f, 6);
            }
            switch (tale.Trial)
            {
                case Trial.Relay:
                    foreach (float x in new[] { 9, 23, 38 })
                    {
                        world.Draw(art.lamp, x, 0, 1.35f, 3.4f, "Decoration Back", 6);
                        Mark(x, 2.2f);
                    }
                    break;
                case Trial.Rescue:
                    for (int i = 0; i < 3; i++)
                    {
                        int x = 10 + 13 * i;
                        world.Ground(x, 2.3f, 5);
                        Mark(x, 3);
                    }
                    break;
                case Trial.Recall:
                    world.Draw(kit.scenery[4], 9, 0, 2.4f, 1.2f, "Decoration Back", 4).color = StageSet.Blue;
                    Mark(9, .5f, true);
                    Mark(17, .5f);
                    break;
                case Trial.Ascent:
                    for (int i = 0; i < 4; i++)
                    {
                        float y = 2.15f * (i + 1);
                        world.Ground(9 + i * 6, y, 5.5f);
                        Mark(9 + i * 6, y + .5f);
                    }
                    world.Ground(35, 4.2f, 6);
                    break;
                case Trial.Breach:
                    foreach (float x in new[] { 10, 25, 39 }) Mark(x, .65f);
                    break;
                case Trial.Escape:
                    fire = world.Flames();
                    for (int i = 0; i < 4; i++) world.Ground(13 + 13 * i, 2.1f, 7);
                    break;
                case Trial.Vigil:
                    var dial = world.Draw(kit.pulses[1], 16, 0, 8, 2.2f, "Decoration Back", 8);
                    dial.color = StageSet.Blue;
                    break;
                case Trial.Reckoning:
                    world.Draw(art.redFlag, 16, 4.6f, 3, 6, "Decoration Back", 6);
                    break;
                default:
                    for (int x = 8; x < tale.Width - 2; x += 12) world.Ground(x, 2.5f, 6);
                    break;
            }
        }

        private void Mark(float x, float y, bool blue = false)
        {
            var r = world.Draw(kit.pulses[2], x, y, 1.3f, .75f, "FX", 3);
            r.color = blue ? StageSet.Blue : StageSet.Gold;
            marks.Add(r);
        }

        private void Spawn(int number)
        {
            for (int i = 0; i < number && spawned < tale.Guard.Length; i++)
            {
                var kind = tale.Guard[spawned];
                float x = Mathf.Lerp(12, tale.Width - 5, (float)spawned / Mathf.Max(1, tale.Guard.Length - 1));
                if (tale.Trial == Trial.Siege || tale.Trial == Trial.Vigil)
                    x = spawned < 2 ? 17 + i * 7 : (i == 0 ? 3 : tale.Width - 3);
                bool boss = kind == FoeKind.Bringer;
                if (boss) x = 24;
                if (tale.Trial == Trial.Recall) x = 24 + 6 * i;
                var go = Instantiate(kit.enemies[(int)kind], new Vector3(x, 1.6f), Quaternion.identity);
                var stats = go.GetComponent<EnemyStats>();
                bool captain = tale.Trial == Trial.Hunt && spawned == tale.Guard.Length - 1;
                stats.maxHp.SetDefaultValue(boss ? 1650 : captain ? 590 : 80 + tale.Index * 13);
                stats.physicalDamage.SetDefaultValue(boss ? 42 : 14 + tale.Index * 2);
                stats.magicalDamage.SetDefaultValue(boss ? 23 : 7);
                if (captain) go.transform.localScale *= 1.24f;
                if (boss) go.GetComponent<Enemy_BringerOfDeath>().BeginDuel(world.Arena);
                go.SetActive(true);
                patrol.Add(stats);
                spawned++;
            }
        }

        private void OnCast(Vector3 pos)
        {
            if (passage != null) return;
            if (tale.Trial == Trial.Recall)
            {
                anchor = Near(marks[0], pos);
                fruit = false;
            }
            if (tale.Trial == Trial.Breach)
                foreach (var r in marks) if (r.enabled && Near(r, pos)) Collect(r);
        }

        private void OnBlink(Vector3 from, Vector3 to)
        {
            if (passage != null || tale.Trial != Trial.Recall) return;
            if (anchor && fruit && Near(marks[0], to)) { Collect(marks[0]); Collect(marks[1]); }
            anchor = fruit = false;
        }

        private static bool Near(SpriteRenderer r, Vector3 p) =>
            Mathf.Abs(r.transform.position.x - p.x) < 2 && Mathf.Abs(r.transform.position.y - p.y) < 2.35f;

        private void Collect(SpriteRenderer r)
        {
            r.enabled = false;
            score++;
            if (tale.Trial == Trial.Relay)
                Instantiate(kit.props[1], r.transform.position + Vector3.up * 1.35f, Quaternion.identity);
            AudioManager.instance.PlaySFX(7, null);
            player.characterStats.IncreaseHealthBy(20);
        }

        private int Remaining()
        {
            int alive = tale.Guard.Length - spawned;
            foreach (var e in patrol) if (e && e.isActiveAndEnabled && !e.isDead) alive++;
            return alive;
        }

        private void Mission(Vector3 pos)
        {
            if (passage != null)
            {
                bool travel = Input.GetKeyDown(KeyCode.E) && player.stateMachine.currentState != player.blackHoleState;
                if (passage.Tick(player, travel)) NextRoom();
                return;
            }
            elapsed += Time.deltaTime;
            int left = Remaining();
            bool clear = false;
            switch (tale.Trial)
            {
                case Trial.Relay:
                case Trial.Rescue:
                case Trial.Ascent:
                    foreach (var r in marks)
                        if (r.enabled && Near(r, pos) && (tale.Trial != Trial.Relay || player.stateMachine.currentState == player.dashState))
                            Collect(r);
                    clear = score == marks.Count;
                    break;
                case Trial.Siege:
                    if (left == 2 && spawned == 2) Spawn(2);
                    clear = left == 0;
                    break;
                case Trial.Recall:
                    if (!crystal.HasAnchor) anchor = fruit = false;
                    if (anchor && Near(marks[1], pos)) fruit = true;
                    clear = score == 2;
                    break;
                case Trial.Breach:
                    clear = score == marks.Count && left == 0;
                    break;
                case Trial.Escape:
                    float front = Mathf.Min(tale.Width - 3, elapsed * 4.25f - 7);
                    fire.transform.position = new Vector3(front, 0);
                    world.AnimateFire(elapsed);
                    if (pos.x < front + 1 && elapsed >= nextBurn)
                    {
                        player.characterStats.TakeDamage(50);
                        nextBurn = elapsed + .6f;
                    }
                    clear = true;
                    break;
                case Trial.Vigil:
                    if (Mathf.Abs(pos.x - 16) <= 4) held += Time.deltaTime;
                    if (held >= 5 && spawned == 2 || held >= 11 && spawned == 4) Spawn(2);
                    clear = held >= 16;
                    break;
                default:
                    clear = left == 0;
                    break;
            }
            if (clear && !opened)
            {
                opened = true;
                gate.enabled = true;
                gate.color = StageSet.Blue;
                if (tale.Trial != Trial.Escape)
                    Instantiate(kit.props[2], new Vector3(world.Exit - 2.1f, .45f), Quaternion.identity);
            }
            if (opened && AtExit && Input.GetKeyDown(KeyCode.E) && !player.characterStats.isDead)
            {
                ChapterSession.Complete();
                Show(StoryPage.Cleared);
            }
        }

        private bool AtExit => Mathf.Abs(player.transform.position.x - world.Exit) < 2 && player.transform.position.y < 3.4f;
        private string Progress()
        {
            if (passage != null) return passage.Goal;
            if (opened && AtExit) return "[E]   Cross the threshold";
            if (tale.Trial == Trial.Escape) return "Outrun the fire    /    East door >";
            if (opened) return "Gate open    /    Travel east >";
            if (tale.Trial == Trial.Recall)
                return !anchor ? "F at the blue shrine" : fruit ? "F again to blink back!" : "Touch the gold fruit";
            if (tale.Trial == Trial.Vigil) return $"Hold the moon dial    {held:0.0} / 16";
            if (tale.Trial == Trial.Breach) return $"Seals  {score}/3     Guard  {Remaining()}";
            if (marks.Count > 0) return $"{tale.Objective}   {score}/{marks.Count}";
            return $"{tale.Objective}   {Remaining()}";
        }

        private void Show(StoryPage next)
        {
            page = next;
            ChapterSession.Blocking = page != StoryPage.Play;
            Time.timeScale = ChapterSession.Blocking ? 0 : 1;
        }

        private void Update()
        {
            if (!ready) return;
            bool accept = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
            bool escape = Input.GetKeyDown(KeyCode.Escape);
            if (page == StoryPage.Play)
            {
                if (player.characterStats.isDead) { Show(StoryPage.Lost); return; }
                if (Time.timeScale == 0) return;
                if (escape) { Show(StoryPage.Pause); return; }
                Mission(player.transform.position);
                return;
            }
            if (Input.GetKeyDown(KeyCode.M)) { ChapterSession.Leave(); return; }
            if ((page == StoryPage.Pause || page == StoryPage.Lost) && Input.GetKeyDown(KeyCode.T))
            {
                ChapterSession.Retry();
                return;
            }
            if (page == StoryPage.Choice && (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow)))
                choice = !choice;
            if (!accept && !(escape && page == StoryPage.Pause)) return;
            switch (page)
            {
                case StoryPage.Intro:
                    BeginRoom();
                    break;
                case StoryPage.Pause: Show(StoryPage.Play); break;
                case StoryPage.Lost: ChapterSession.Retry(); break;
                case StoryPage.Cleared:
                    if (tale.Index + 1 < Chronicle.Levels.Length) ChapterSession.Enter(tale.Index + 1);
                    else Show(StoryPage.Choice);
                    break;
                case StoryPage.Choice: Show(StoryPage.End); break;
                case StoryPage.End: ChapterSession.Leave(); break;
            }
        }

        private void LateUpdate()
        {
            if (world != null && player)
                world.Follow(player.transform.position.x, player.transform.position.y, Time.deltaTime);
        }

        private void OnGUI()
        {
            if (!ready || Event.current.type != EventType.Repaint) return;
            if (page == StoryPage.Play && Time.timeScale == 0) return;
            panel.Render(tale, page, Progress(), gear, choice, marks, fruit, passage);
        }

        private void OnDestroy()
        {
            if (crystal) { crystal.Cast -= OnCast; crystal.Blink -= OnBlink; }
            world?.Dispose();
            panel?.Dispose();
        }
    }
}

using System;
using UnityEngine;

namespace Ashfall
{
    // Keep the authored castle, its elevator triggers and its checkpoint IDs intact.
    public sealed class CastleVaults : MonoBehaviour
    {
        private Checkpoint[] stops;
        private Player hero;
        private ChapterAssets kit;
        private ExpeditionArt art;
        private ChapterPanel hud;
        private CastleWalks walks;
        private readonly Passage[] vaults = new Passage[2];
        private readonly StageSet[] sets = new StageSet[2];
        private readonly GameObject[] roots = new GameObject[2];
        private readonly bool[] cleared = new bool[2];
        private readonly Vector2[] hearths = new Vector2[2];
        private int inside = -1, near = -1;
        private Camera cam;
        private Behaviour brain;
        private Vector3 origin, cameraPosition;
        private float size;
        private Color sky;
        private CameraClearFlags flags;
        public Vector3 SavePosition => inside < 0 ? hero.transform.position : origin;

        private void Start()
        {
            stops = FindObjectsByType<Checkpoint>(FindObjectsSortMode.None);
            if (stops.Length != 2) { enabled = false; return; }
            Array.Sort(stops, (a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            hero = PlayerManager.instance.player;
            cam = Camera.main;
            foreach (var c in cam.GetComponents<Behaviour>())
                if (c.GetType().Name == "CinemachineBrain" && c.enabled) brain = c;
            kit = Resources.Load<ChapterAssets>("Chapters");
            art = Resources.Load<ExpeditionArt>("Ashfall");
            hud = new ChapterPanel(art, kit);
            for (int i = 0; i < stops.Length; i++) hearths[i] = stops[i].transform.position;
            walks = new CastleWalks(kit, art, hearths);
        }

        private void Travel(Vector3 position)
        {
            if (hero.sword) Destroy(hero.sword);
            hero.skillManager.crystal.DiscardAnchor();
            hero.stateMachine.ChangeState(hero.idleState);
            hero.rb.linearVelocity = Vector2.zero;
            hero.rb.position = position;
            hero.transform.position = position;
            AudioManager.instance.PlaySFX(7, null);
        }

        private void Enter(int i)
        {
            origin = hero.transform.position;
            cameraPosition = cam.transform.position;
            sky = cam.backgroundColor;
            flags = cam.clearFlags;
            size = cam.orthographicSize;
            if (brain) brain.enabled = false;
            inside = i;
            if (!roots[i])
            {
                int level = i == 0 ? 0 : 6;
                roots[i] = new GameObject(PassagePlan.Vaults[i].Name);
                sets[i] = new StageSet(roots[i].transform, Chronicle.Levels[level], kit, art, SetMode.Vault);
                vaults[i] = new Passage(sets[i], level, i, kit, art, true);
                vaults[i].Populate(kit, roots[i].transform);
            }
            roots[i].SetActive(true);
            cam.orthographicSize = 7.4f;
            sets[i].Frame(vaults[i]);
            Travel(new Vector3(vaults[i].Start + 3, 1.4f));
        }

        private void Return(bool won)
        {
            if (won)
            {
                cleared[inside] = true;
                hero.characterStats.IncreaseHealthBy(hero.characterStats.GetMaxHp());
                PlayerManager.instance.currency += 150 * (inside + 1);
            }
            if (won) roots[inside].SetActive(false);
            inside = -1;
            Travel(origin);
            cam.transform.position = cameraPosition;
            cam.orthographicSize = size;
            cam.backgroundColor = sky;
            cam.clearFlags = flags;
            if (brain) brain.enabled = true;
        }

        private void Update()
        {
            if (!SaveManager.isLoaded || Time.timeScale == 0 || hero.characterStats.isDead) return;
            bool canTravel = hero.stateMachine.currentState != hero.blackHoleState;
            if (inside >= 0)
            {
                var room = vaults[inside];
                if (room.Tick(hero, canTravel && Input.GetKeyDown(KeyCode.E))) Return(true);
                else if (canTravel && !hero.characterStats.isDead && Input.GetKeyDown(KeyCode.G)) Return(false);
                return;
            }
            walks.Tick(hero);
            if (hero.characterStats.isDead) return;
            near = Array.FindIndex(stops, s => s.activated && Vector2.Distance(s.transform.position, hero.transform.position) < 3);
            if (near < 0 || !canTravel) return;
            if (!cleared[near] && Input.GetKeyDown(KeyCode.G)) Enter(near);
            else if (stops[1 - near].activated && Input.GetKeyDown(KeyCode.T))
                Travel(stops[1 - near].transform.position);
        }

        private void LateUpdate()
        {
            if (inside >= 0) sets[inside].Follow(hero.transform.position.x, hero.transform.position.y, Time.deltaTime);
        }

        private void OnGUI()
        {
            if (hud == null || !SaveManager.isLoaded || Event.current.type != EventType.Repaint ||
                Time.timeScale == 0 || hero.characterStats.isDead) return;
            if (inside >= 0) hud.Castle(vaults[inside], null);
            else hud.Hearths(hearths, walks);
            if (inside < 0 && near >= 0)
            {
                string entry = cleared[near] ? "Vault cleared" : "[G] " + PassagePlan.Vaults[near].Name;
                hud.Castle(null, entry + (stops[1 - near].activated ? "    [T] Travel" : "    /    1 of 2"));
            }
        }

        private void OnDestroy()
        {
            foreach (var set in sets) set?.Dispose();
            walks?.Dispose();
            hud?.Dispose();
        }
    }
}

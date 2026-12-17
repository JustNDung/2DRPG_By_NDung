using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ashfall
{
    public sealed class ExpeditionPlayer : MonoBehaviour
    {
        private readonly Encounter run = new Encounter();
        private ExpeditionArt art;
        private ExpeditionMenu view;
        private Page page;
        private int selected, seed;
        private float accumulator;
        private Vector2 lastPointer;
        private bool editing, muted;
        private AudioSource audioFx, music;
        private string campaign;
        private SaveManager saves;
        private Command pending;
        private MemoryGame memories;
        private AudioSource memorySound;

        public void Initialize(string scene)
        {
            campaign = scene;
            saves = FindFirstObjectByType<SaveManager>();
            // Keep the campaign save service dormant throughout the expedition.
            if (saves) saves.gameObject.SetActive(false);
            art = Resources.Load<ExpeditionArt>("Ashfall");
            view = new ExpeditionMenu(art);
            run.Feedback += Feedback;
            seed = Random.Range(100000, 1000000);
            audioFx = gameObject.AddComponent<AudioSource>();
            memorySound = gameObject.AddComponent<AudioSource>();
            music = gameObject.AddComponent<AudioSource>();
            music.clip = art.music;
            music.loop = true;
            music.volume = .19f;
            music.Play();
            lastPointer = view.Pointer(Input.mousePosition);
        }

        private void Feedback(Cue cue, float x, float y)
        {
            view.Burst(cue, x, y);
            switch (cue)
            {
                case Cue.Cut: Sound(art.cut, .22f); break;
                case Cue.Dash: Sound(art.dash, .24f); break;
                case Cue.Hit: case Cue.Wound: Sound(art.hit, .36f); break;
                case Cue.Echo: case Cue.Heal: Sound(art.heal, .38f); break;
                case Cue.Pulse: Sound(art.pulse, .38f); break;
            }
        }

        private void Sound(AudioClip clip, float volume)
        {
            if (!muted && clip) audioFx.PlayOneShot(clip, volume);
        }

        private void Show(Page next)
        {
            page = next;
            selected = next == Page.Book ? ChapterSession.Available : 0;
            editing = false;
            pending = default;
            accumulator = 0;
        }

        private void StartRun()
        {
            run.Begin(seed);
            view.Reset();
            Show(Page.Play);
        }

        private void Choose()
        {
            Sound(art.click, .25f);
            switch (page)
            {
                case Page.Title:
                    if (selected == 0) Show(Page.Book);
                    else if (selected == 1) StartRun();
                    else if (selected == 2) Show(Page.Campaign);
                    else if (selected == 3) Show(Page.Guide);
                    else quitAfter = Time.unscaledTime + .15f;
                    break;
                case Page.Book: ChapterSession.Enter(selected); break;
                case Page.Guide: Show(Page.Title); break;
                case Page.Campaign:
                    if (selected == 0) SceneManager.LoadScene(campaign);
                    else Show(selected == 1 ? Page.Confirm : Page.Title);
                    break;
                case Page.Confirm:
                    if (selected == 0) Show(Page.Campaign);
                    else
                    {
                        saves.DeleteSaveData();
                        SceneManager.LoadScene(campaign);
                    }
                    break;
                case Page.Pause:
                    if (selected == 0) Show(Page.Play);
                    else if (selected == 1) view.Calm = !view.Calm;
                    else if (selected == 2) { muted = !muted; music.mute = audioFx.mute = muted; }
                    else Show(Page.Title);
                    break;
                case Page.Draft:
                    run.Advance(selected == 1);
                    view.Reset();
                    Show(Page.Play);
                    break;
                case Page.Defeat: case Page.Victory:
                    if (selected == 2) Show(Page.Title);
                    else
                    {
                        if (selected == 1) seed = Random.Range(100000, 1000000);
                        StartRun();
                    }
                    break;
            }
        }

        private static bool Press(KeyCode key) => Input.GetKeyDown(key);

        private float quitAfter;

        private void Update()
        {
            // Finish the menu click and release pointer capture before shutdown.
            if (quitAfter > 0f)
            {
                if (Time.unscaledTime >= quitAfter && !Input.GetMouseButton(0))
                {
                    quitAfter = 0f;
                    Application.Quit();
                }
                return;
            }
            if (memories != null)
            {
                if (!memories.Tick())
                {
                    memories.Dispose();
                    memories = null;
                    music.mute = muted;
                    lastPointer = view.Pointer(Input.mousePosition);
                }
                return;
            }
            float dt = Mathf.Min(Time.unscaledDeltaTime, .08f);
            if (page == Page.Play)
            {
                if (Press(KeyCode.Escape)) { Show(Page.Pause); return; }
                if (run.AtGate && Press(KeyCode.E))
                {
                    Show(run.Room.Index == Route.Count - 1 ? Page.Victory : Page.Draft);
                    Sound(art.heal, .4f);
                    return;
                }
                if (Press(KeyCode.E) && run.UseLift()) view.Snap(run);
                pending.Move = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
                    - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
                pending.Hold = Input.GetKey(KeyCode.Space);
                pending.Drop = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
                pending.Attack |= Input.GetKey(KeyCode.J) || Input.GetMouseButton(0);
                pending.Jump |= Press(KeyCode.Space);
                pending.Pulse |= Press(KeyCode.K) || Input.GetMouseButtonDown(1);
                pending.Dash |= Press(KeyCode.LeftShift) || Press(KeyCode.RightShift);
                accumulator += dt;
                while (accumulator >= Encounter.Step)
                {
                    run.Tick(pending);
                    pending.Jump = pending.Dash = pending.Pulse = false;
                    pending.Attack = Input.GetKey(KeyCode.J) || Input.GetMouseButton(0);
                    accumulator -= Encounter.Step;
                }
                if (run.Hp <= 0) { Sound(art.death, .4f); Show(Page.Defeat); }
            }
            else Navigate();
            if (page == Page.Play || page == Page.Title) view.Animate(run, dt);
        }

        private void Navigate()
        {
            if (Press(KeyCode.Escape))
            {
                if (page == Page.Pause || page == Page.Draft) Show(Page.Play);
                else Show(page == Page.Confirm ? Page.Campaign : Page.Title);
                return;
            }
            if (page == Page.Title && selected == 1)
            {
                if (Press(KeyCode.R)) { seed = Random.Range(100000, 1000000); editing = false; }
                foreach (char digit in Input.inputString)
                    if (digit >= '0' && digit <= '9')
                    {
                        seed = (editing ? seed % 100000 * 10 : 0) + digit - '0';
                        editing = true;
                    }
                if (Press(KeyCode.Backspace)) { seed /= 10; editing = true; }
            }
            Vector2 pointer = view.Pointer(Input.mousePosition);
            int hover = ExpeditionMenu.Hover(page, pointer);
            bool clicked = Input.GetMouseButtonDown(0) && hover >= 0;
            if (hover >= 0 && (pointer != lastPointer || clicked)) selected = hover;
            lastPointer = pointer;
            int count = ExpeditionMenu.Count(page);
            if (page == Page.Book)
            {
                if (Press(KeyCode.Tab) || Input.GetMouseButtonDown(0) && ExpeditionMenu.MemoryButton.Contains(pointer))
                {
                    music.mute = true;
                    memorySound.mute = muted;
                    memories = new MemoryGame(art, memorySound, selected);
                    return;
                }
                if (Press(KeyCode.UpArrow) || Press(KeyCode.W)) selected = (selected + count - 2) % count;
                if (Press(KeyCode.DownArrow) || Press(KeyCode.S)) selected = (selected + 2) % count;
                if (Press(KeyCode.LeftArrow) || Press(KeyCode.A)) selected = (selected + count - 1) % count;
                if (Press(KeyCode.RightArrow) || Press(KeyCode.D)) selected = (selected + 1) % count;
                if (clicked || Press(KeyCode.Return) || Press(KeyCode.KeypadEnter)) Choose();
                return;
            }
            if (Press(KeyCode.UpArrow) || Press(KeyCode.LeftArrow) || Press(KeyCode.W) || Press(KeyCode.A))
                selected = (selected + count - 1) % count;
            if (Press(KeyCode.DownArrow) || Press(KeyCode.RightArrow) || Press(KeyCode.S) || Press(KeyCode.D))
                selected = (selected + 1) % count;
            if (clicked || Press(KeyCode.Return) || Press(KeyCode.KeypadEnter)) Choose();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused && page == Page.Play) Show(Page.Pause);
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            if (memories != null) memories.Draw();
            else view?.Render(run, page, selected, seed, muted);
        }

        private void OnDestroy()
        {
            run.Feedback -= Feedback;
            memories?.Dispose();
            view?.Dispose();
        }
    }
}

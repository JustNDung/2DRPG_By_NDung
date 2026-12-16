
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class UI : MonoBehaviour, ISaveManager
{
    [Header("End Scene")]
    public UI_FadeScene fadeScene;
    [SerializeField] private GameObject endSceneText;
    [SerializeField] private GameObject restartButton;
    [Space]
    [SerializeField] private GameObject characterUI;
    [SerializeField] private GameObject skillTreeUI;
    [SerializeField] private GameObject craftUI;
    [SerializeField] private GameObject optionUI;
    [SerializeField] private GameObject inGameUI;
    public UI_ItemToolTip itemToolTip;
    public UI_StatToolTip statToolTip;
    public UI_CraftWindow craftWindow;
    public UI_SkillToolTip skillToolTip;

    [SerializeField] private UI_VolumeSlider[] volumeSettings;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake() {
        SwitchTo(skillTreeUI);
        fadeScene.gameObject.SetActive(true);
        // We need this to assign event on skill tree slots before we assign events on skill scripts
    }
    void Start()
    {
        SwitchTo(inGameUI);

        itemToolTip.gameObject.SetActive(false);
        statToolTip.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Ashfall.ChapterSession.Blocking) return;
        if (Input.GetKeyDown(KeyCode.C)) {
            SwitchWithKeyTo(characterUI);
        }

        if (Input.GetKeyDown(KeyCode.B)) {
            SwitchWithKeyTo(craftUI);
        }

        if (Input.GetKeyDown(KeyCode.K)) {
            SwitchWithKeyTo(skillTreeUI);
        }

        if (Input.GetKeyDown(KeyCode.O)) {
            SwitchWithKeyTo(optionUI);
        }
    }

    /// <summary>
    /// Switch to the given menu, and hide all other menus.
    /// </summary>
    /// <param name="menu">The menu to switch to. If null, all menus will be hidden.</param>
    public void SwitchTo(GameObject menu) {

        for (int i = 0; i < transform.childCount; i++) {
            bool isFadeScene = transform.GetChild(i).GetComponent<UI_FadeScene>() != null;
            // Keep the fade scene active.

            if (!isFadeScene) {

                transform.GetChild(i).gameObject.SetActive(false);

            }
        }

        if (menu != null) {
            if (AudioManager.instance != null)
                AudioManager.instance.PlaySFX(7, null);
            menu.SetActive(true);
        }

        if (GameManager.instance != null) {
            if (menu == inGameUI) {
                GameManager.instance.PauseGame(false);
            } else {
                GameManager.instance.PauseGame(true);
            }
        }
    }

    /// <summary>
    /// Toggles the visibility of the specified menu. If the menu is already active, it will be hidden.
    /// Otherwise, it switches to the specified menu by calling SwitchTo.
    /// </summary>
    /// <param name="menu">The menu to toggle visibility for.</param>
    public void SwitchWithKeyTo(GameObject menu) {
        if (menu != null && menu.activeSelf) {
            menu.SetActive(false);
            CheckForInGameUI();
            return;
        }

        SwitchTo(menu);
    }

    private void CheckForInGameUI() {
        for (int i = 0; i < transform.childCount; i++) {
            if (transform.GetChild(i).gameObject.activeSelf && transform.GetChild(i).GetComponent<UI_FadeScene>() == null) {
                return;
            }
        }
        SwitchTo(inGameUI);
    }

    public void SwitchOnEndScene() {
        fadeScene.FadeOut();    
        StartCoroutine(EndSceneCoroutine());
    }

    private IEnumerator EndSceneCoroutine() {
        yield return new WaitForSeconds(1f);
        endSceneText.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        restartButton.SetActive(true);
    }

    public void RestartGameButton() {
        GameManager.instance.RestartGame();
    }

    public void LoadData(GameData gameData)
    {
        foreach(KeyValuePair<string, float> slider in gameData.volumeSettings) {
            foreach(UI_VolumeSlider volumeSlider in volumeSettings) {
                if (volumeSlider.parameterName == slider.Key) {
                    volumeSlider.LoadSlider(slider.Value);
                }
            }
        }
    }

    public void SaveData(ref GameData gameData)
    {
        gameData.volumeSettings.Clear();

        foreach(UI_VolumeSlider slider in volumeSettings) {
            gameData.volumeSettings.Add(slider.parameterName, slider.slide.value);
        }
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class UI_MainMenu : MonoBehaviour
{
    [SerializeField] private string sceneName = "MainScene";
    [SerializeField] private GameObject continueButton;
    [SerializeField] private UI_FadeScene fadeScene;
    [SerializeField] private float fadeOutDelay = 1.5f;

    private void Awake() {
        var expedition = new GameObject("Ashfall").AddComponent<Ashfall.ExpeditionPlayer>();
        expedition.Initialize(sceneName);
        gameObject.SetActive(false);
    }

    public void ContinueGame() {
        StartCoroutine(LoadSceneWithFadeEffect(fadeOutDelay));
    }

    public void NewGame() { 
        SaveManager.instance.DeleteSaveData();
        StartCoroutine(LoadSceneWithFadeEffect(fadeOutDelay));
    }

    public void ExitGame() {
        Debug.Log("Exit game");
    }

    private IEnumerator LoadSceneWithFadeEffect(float delay) {
        fadeScene.FadeOut();

        yield return new WaitForSeconds(delay);

        SceneManager.LoadScene(sceneName);  
    }
}

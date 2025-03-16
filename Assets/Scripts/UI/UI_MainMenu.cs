using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_MainMenu : MonoBehaviour
{
    [SerializeField] private string sceneName = "MainScene";
    [SerializeField] private GameObject continueButton;

    private void Start() {
        if (!SaveManager.instance.HasSavedData()) {
            continueButton.SetActive(false);
        }
    }

    public void ContinueGame() {
        SceneManager.LoadScene(sceneName);
    }

    public void NewGame() {
        SaveManager.instance.DeleteSaveData();
        SceneManager.LoadScene(sceneName);
    }

    public void ExitGame() {
        Debug.Log("Exit game");
    }
}

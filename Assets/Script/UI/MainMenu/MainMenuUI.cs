using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public GameObject menuButtons;
    public GameObject settingsPanel;

    public void PlayGame()
    {
        SceneLoader.LoadScene("Store");
    }

    public void OpenSettings()
    {
        menuButtons.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        menuButtons.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}

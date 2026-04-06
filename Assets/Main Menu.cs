using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject mainMenuPanel; // the main menu UI panel
    public GameObject settingsPanel; // the settings menu UI panel

    public void StartGame()
    {
        SceneManager.LoadScene("Main Game"); // loads the main game scene
    }

    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false); // hide main menu
        settingsPanel.SetActive(true); // show settings menu
    }
    public void BackToMenu()
    {
        mainMenuPanel.SetActive(true); // show main menu again
        settingsPanel.SetActive(false); // hide settings menu
    }
    public void QuitGame()
    {
        Application.Quit(); // closes the game 
    }
    private void Start()
    {
        mainMenuPanel.SetActive(true); // make sure main menu is visible on start
        settingsPanel.SetActive(false); // hide settings by default
    }
}


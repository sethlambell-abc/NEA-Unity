using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenuUI; // the pause menu panel
    public SettingsMenu settingsMenu; // reference to the settings menu so we can open/close it
    private bool isPaused = false; // tracks whether the game is currently paused
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) // listen for the Escape key to toggle pause or close settings
        {
            if (settingsMenu != null && settingsMenu.settingsPanel.activeSelf) // if settings are open, close them and return to pause menu
            {
                settingsMenu.CloseSettings();
                OpenPauseMenu();
            }
            else
            {
                if (isPaused) // otherwise toggle pause state
                    Resume();
                else
                    Pause();
            }
        }
    }
    public void Pause()
    {
        pauseMenuUI.SetActive(true); // show pause menu
        Time.timeScale = 0f; // freeze the game
        isPaused = true;

        Cursor.lockState = CursorLockMode.None; // unlock cursor for UI
        Cursor.visible = true; // show cursor
    }
    public void Resume()
    {
        pauseMenuUI.SetActive(false); // hide pause menu
        Time.timeScale = 1f; // unfreeze the game
        isPaused = false;

        Cursor.lockState = CursorLockMode.Locked; // lock cursor back to center
        Cursor.visible = false; // hide cursor again
    }
    public void OpenSettings()
    {
        pauseMenuUI.SetActive(false); // hide pause menu
        settingsMenu.OpenSettings(); // show settings panel
    }
    public void OpenPauseMenu()
    {
        settingsMenu.CloseSettings(); // close settings panel
        pauseMenuUI.SetActive(true); // show pause menu again

        Cursor.lockState = CursorLockMode.None; // unlock cursor
        Cursor.visible = true; // show cursor
    }
    public void SaveGame()
    {
        Debug.Log("Game Saved"); // placeholder for save system
    }
    public void QuitGame()
    {
        Debug.Log("Quitting Game...");
        Application.Quit(); // quit the game (works in build)
    }
}

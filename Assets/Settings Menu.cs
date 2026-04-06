using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    public GameObject settingsPanel; // the whole settings menu panel
    public Slider masterVolumeSlider; // slider that controls the master volume
    public Toggle fullscreenToggle; // toggle for fullscreen mode
    public TMP_Dropdown resolutionDropdown; // dropdown for screen resolutions
    public AudioMixer mainMixer; // audio mixer that controls game volume
    private Resolution[] resolutions; // list of all supported screen resolutions

    private void Start()
    {
        LoadSettings(); // load saved settings from PlayerPrefs
        resolutions = Screen.resolutions; // get all available resolutions
        resolutionDropdown.ClearOptions(); // clear old dropdown options
        var options = new System.Collections.Generic.List<string>();
        int currentResolutionIndex = 0;
        // build the resolution list for the dropdown
        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = $"{resolutions[i].width} x {resolutions[i].height}";
            options.Add(option);

            // check which resolution matches the current screen
            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }
        resolutionDropdown.AddOptions(options); // add all resolution options
        resolutionDropdown.value = currentResolutionIndex; // set current resolution
        resolutionDropdown.RefreshShownValue(); // refresh UI
    }

    public void SetVolume(float volume)
    {
        mainMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20); // convert slider value to decibels
        PlayerPrefs.SetFloat("MasterVolume", volume); // save volume
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen; // apply fullscreen mode
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0); // save setting
    }

    public void SetResolution(int index)
    {
        Resolution res = resolutions[index]; // get selected resolution
        Screen.SetResolution(res.width, res.height, Screen.fullScreen); // apply it
        PlayerPrefs.SetInt("ResolutionIndex", index); // save selection
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true); // show the settings menu
    }
    public void CloseSettings()
    {
        settingsPanel.SetActive(false); // hide the settings menu
    }

    private void LoadSettings()
    {
        // load saved volume if it exists
        if (PlayerPrefs.HasKey("MasterVolume"))
        {
            float savedVolume = PlayerPrefs.GetFloat("MasterVolume");
            masterVolumeSlider.value = savedVolume;
            mainMixer.SetFloat("MasterVolume", Mathf.Log10(savedVolume) * 20);
        }

        // load fullscreen setting
        bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        fullscreenToggle.isOn = isFullscreen;
        Screen.fullScreen = isFullscreen;

        // load resolution setting
        int resIndex = PlayerPrefs.GetInt("ResolutionIndex", 0);
        resolutionDropdown.value = resIndex;
        resolutionDropdown.RefreshShownValue();
    }
}

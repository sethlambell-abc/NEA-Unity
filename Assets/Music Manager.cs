using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour // handles background music across scenes
{
    [Header("Audio Settings")] // header for audio-related fields
    public AudioClip menuMusic; // music clip played in the menu scene
    public AudioClip[] gameplayTracks; // array of music tracks used during gameplay
    public AudioSource audioSource; // audio source component that plays the clips

    [Header("UI")] // header for UI-related fields
    public NowPlayingUI nowPlayingUI; // reference to UI element that shows currently playing track

    private int currentTrackIndex = -1; // index of the current gameplay track (-1 means none yet)
    private static MusicManager instance; // singleton instance to ensure only one MusicManager exists
    private bool isGameplayScene = false; // flag to check if the current scene is gameplay or menu

    void Awake() // called when the object is first created
    {
        if (instance != null && instance != this) // if another MusicManager already exists
        {
            Destroy(gameObject); // destroy this duplicate
            return; // stop execution
        }

        instance = this; // set this as the active instance
        DontDestroyOnLoad(gameObject); // keep this object when loading new scenes

        if (audioSource == null) // if no audio source assigned
            audioSource = GetComponent<AudioSource>(); // try to get one from this GameObject

        SceneManager.sceneLoaded += OnSceneLoaded; // subscribe to scene load event
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) // called when a new scene loads
    {
        if (scene.name == "Main Game") // if the scene is the menu
        {
            isGameplayScene = false; // mark as not gameplay
            PlayMenuMusic(); // play menu music
        }
        else // for all other scenes
        {
            isGameplayScene = true; // mark as gameplay
            PlayNextGameplayTrack(); // start a gameplay track
        }
    }

    private void Update() // called every frame
    {
        // if in gameplay, audio is not playing, and there are tracks available
        if (isGameplayScene && !audioSource.isPlaying && gameplayTracks.Length > 0)
        {
            PlayNextGameplayTrack(); // play the next track
        }
    }

    private void PlayMenuMusic() // plays looping menu music
    {
        if (menuMusic == null) return; // do nothing if no menu music assigned

        audioSource.loop = true; // loop menu music
        PlayTrack(menuMusic); // play the menu track
    }

    private void PlayNextGameplayTrack() // plays the next gameplay track
    {
        if (gameplayTracks.Length == 0) return; // do nothing if no tracks assigned

        audioSource.loop = false; // gameplay tracks should not loop

        currentTrackIndex = (currentTrackIndex + 1) % gameplayTracks.Length; // cycle through tracks
        PlayTrack(gameplayTracks[currentTrackIndex]); // play the selected track
    }

    private void PlayTrack(AudioClip clip) // helper method to play a given track
    {
        if (clip == null) return; // do nothing if clip is missing

        audioSource.clip = clip; // assign clip to audio source
        audioSource.Play(); // start playback

        if (nowPlayingUI != null) // if UI is assigned
            nowPlayingUI.ShowNowPlaying(clip.name); // update UI with track name
    }
}

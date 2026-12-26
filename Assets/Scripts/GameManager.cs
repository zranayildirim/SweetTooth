using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject winTextObject;
    public TextMeshProUGUI winText;
    public GameObject mainMenu;
    public GameObject replayMenu;

    [Header("Audio")]
    public Slider volumeSlider;
    public AudioSource winAudioSource;
    public AudioSource loseAudioSource;

    // ✅ Only true after Wave1 + Wave2 + BossMinions are done
    public bool bossCanBeDamaged = false;

    // True only while the player is in a round (not in the menu or on the result screen)
    public bool IsPlaying { get; private set; }

    // Set by Replay so the reloaded scene starts straight away instead of showing the menu
    private static bool skipMenu = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (winTextObject != null) winTextObject.SetActive(false);
        if (replayMenu != null) replayMenu.SetActive(false);

        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume; // keeps its setting after Replay
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (skipMenu)
        {
            skipMenu = false;
            StartGame();
        }
        else
        {
            Time.timeScale = 0f; // wait for Play
        }
    }

    void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    // Called by the Play button
    public void StartGame()
    {
        if (mainMenu != null) mainMenu.SetActive(false);
        Time.timeScale = 1f;
        IsPlaying = true;
    }

    public void ShowWin()
    {
        ShowResult("YOU WIN!", winAudioSource);
    }

    public void ShowLose()
    {
        ShowResult("YOU LOSE!", loseAudioSource);
    }

    void ShowResult(string message, AudioSource sound)
    {
        if (!IsPlaying) return;
        IsPlaying = false;

        if (winTextObject != null) winTextObject.SetActive(true);
        if (winText != null) winText.text = message;
        if (replayMenu != null) replayMenu.SetActive(true);
        if (sound != null) sound.Play();

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        skipMenu = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

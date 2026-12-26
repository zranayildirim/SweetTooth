using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject winTextObject;
    public TextMeshProUGUI winText;

    // ✅ Only true after Wave1 + Wave2 + BossMinions are done
    public bool bossCanBeDamaged = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowWin()
    {
        ShowResult("YOU WIN!");
    }

    public void ShowLose()
    {
        ShowResult("YOU LOSE!");
    }

    void ShowResult(string message)
    {
        if (winTextObject != null) winTextObject.SetActive(true);
        if (winText != null) winText.text = message;

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverMenu : MonoBehaviour
{
    public static bool IsGameOver { get; private set; }

    [Header("UI")]
    public GameObject container;
    public TMP_Text titleText;
    public TMP_Text killsText;
    public TMP_Text damageTakenText;
    public TMP_Text bulletsUsedText;

    [Header("Disable On End")]
    public MonoBehaviour[] scriptsToDisable;

    void Awake()
    {
        IsGameOver = false;
        if (container != null)
            container.SetActive(false);
    }

    public void ShowGameOver(string outcomeTitle = "GAME OVER")
    {
        if (IsGameOver) return;
        IsGameOver = true;

        if (titleText != null)
            titleText.text = outcomeTitle;

        if (killsText != null)
            killsText.text = $"Kills: {GameStats.kills}";

        if (damageTakenText != null)
            damageTakenText.text = $"Damage Taken: {Mathf.RoundToInt(GameStats.damageTaken)}";

        if (bulletsUsedText != null)
            bulletsUsedText.text = $"Bullets Used: {GameStats.bulletsUsed}";

        if (container != null)
            container.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (scriptsToDisable != null)
        {
            foreach (var script in scriptsToDisable)
            {
                if (script != null)
                    script.enabled = false;
            }
        }
    }

    public void RestartButton()
    {
        GameStats.ResetStats();
        IsGameOver = false;
        MatchTimer.isGameOver = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitButton()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}

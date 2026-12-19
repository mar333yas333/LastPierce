using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject container;
    // Drag your camera look / scope aim script here so it stops moving while paused
    public MonoBehaviour[] scriptsToDisableOnPause;
    public static bool IsPaused { get; private set; }

    private bool isPaused = false;

    void Start()
    {
        SetPaused(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetPaused(!isPaused);
        }
    }

    public void SetPaused(bool pause)
    {
        isPaused = pause;

        if (container != null)
            container.SetActive(isPaused);

        Time.timeScale = isPaused ? 0f : 1f;

        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;

        if (scriptsToDisableOnPause != null)
        {
            foreach (var script in scriptsToDisableOnPause)
            {
                if (script != null)
                    script.enabled = !isPaused;
            }
        }
    }

    public void ResumeButton()
    {
        SetPaused(false);
    }

    public void RestartButton()
    {
        GameStats.ResetStats();
        MatchTimer.isGameOver = false;
        isPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

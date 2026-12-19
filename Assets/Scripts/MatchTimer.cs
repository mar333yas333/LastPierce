using UnityEngine;
using TMPro;

public class MatchTimer : MonoBehaviour
{
    public static MatchTimer instance;
    public static bool isGameOver = false;

    [Header("Timer Settings")]
    public float durationSeconds = 300f; // 5 minutes
    public float remainingTime = 300f;
    public bool countDown = true;

    [Header("Optional UI")]
    public TMP_Text timerText;

    void Awake()
    {
        instance = this;
        isGameOver = false;
        remainingTime = Mathf.Max(0f, durationSeconds);
        UpdateTimerUI();
    }

    void Update()
    {
        if (isGameOver) return;

        if (countDown)
        {
            remainingTime -= Time.deltaTime;
            if (remainingTime <= 0f)
            {
                FindAnyObjectByType<GameOverMenu>().ShowGameOver("BACK UP CAME");
                remainingTime = 0f;
                isGameOver = true;
                UpdateTimerUI();
                Debug.Log("WON");
                return;
            }
        }
        else
        {
            remainingTime += Time.deltaTime;
            if (remainingTime >= durationSeconds)
            {
                remainingTime = durationSeconds;
                isGameOver = true;
                UpdateTimerUI();
                Debug.Log("Time up! Game Over.");
                return;
            }
        }

        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        if (timerText == null) return;

        int totalSeconds = Mathf.CeilToInt(remainingTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}

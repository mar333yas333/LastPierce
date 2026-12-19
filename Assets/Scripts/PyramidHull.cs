using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PyramidHull : MonoBehaviour
{
    public static PyramidHull instance;

    public float currentValue = 50f;
    public float maxValue = 50f;

    [Header("Right Bar UI")]
    public Image rightBarFill;
    public TMP_Text rightBarText;

    void Awake()
    {
        instance = this;
        maxValue = Mathf.Max(1f, maxValue);
        currentValue = Mathf.Clamp(currentValue, 0f, maxValue);
    }

    void Start()
    {
        UpdateUI();
    }
    void Update()
    {
        if(currentValue<=0)
        {
            FindAnyObjectByType<GameOverMenu>().ShowGameOver("PYRAMID BREACHED");
        }
    }

    // public void TakeDamage(float amount)
    // {
    //     currentValue = Mathf.Max(0f, currentValue - amount);
    //     UpdateUI();
    // }
    public float TakeDamage(float amount)
    {
        float previousValue = currentValue;
        currentValue = Mathf.Max(0f, currentValue - amount);
        UpdateUI();
        return previousValue - currentValue;
    }
    public void SetValue(float newValue)
    {
        currentValue = Mathf.Clamp(newValue, 0f, maxValue);
        UpdateUI();
    }

    public void AddValue(float amount)
    {
        SetValue(currentValue + amount);
    }

    void UpdateUI()
    {
        if (rightBarFill != null && maxValue > 0f)
            rightBarFill.fillAmount = Mathf.Clamp01(currentValue / maxValue);

        if (rightBarText != null)
            rightBarText.text = Mathf.RoundToInt(currentValue).ToString();
    }
}

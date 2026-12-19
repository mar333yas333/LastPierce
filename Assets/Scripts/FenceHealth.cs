using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class FenceHealth : MonoBehaviour
{
    public static FenceHealth instance;
    public bool Electric = false;
    public float hp = 1000f;
    public float maxHp = 1000f;
    [Header("Left Bar UI")]
    public Image leftBarFill;
    public TMP_Text leftBarText;



    void Awake()
    {
        instance = this;
        maxHp = Mathf.Max(1f, maxHp > 0f ? maxHp : hp);
        UpdateUI();
    }
    public float TakeDamage(float amount)
    {
        float previousHp = hp;
        hp = Mathf.Max(0f, hp - amount);
        float actualDamage = previousHp - hp;

        Debug.Log("Taken " + actualDamage + " Damage");
        if (hp <= 0f)
        {
            UpdateUI();
            gameObject.SetActive(false);
            return actualDamage;
        }
        UpdateUI();
        return actualDamage;
    }
    // public void TakeDamage(float amount)
    // {
    //     hp -= amount;
    //     Debug.Log("Taken "+amount+" Damage");
    //     if (hp<= 0f)
    //     {
    //         hp=0f;
    //         UpdateUI();
    //         gameObject.SetActive(false);
    //         return;
    //     }
    //     UpdateUI();
    // }

    public void Heal(float amount)
    {
        hp = Mathf.Min(maxHp, hp + amount);
        UpdateUI();
    }

    public void SetHealth(float newHp)
    {
        hp = newHp;
        hp = Mathf.Clamp(newHp, 0f, maxHp);
        UpdateUI();
    }
    void UpdateUI()
    {
        if (leftBarFill != null)
            leftBarFill.fillAmount = Mathf.Clamp01(hp / maxHp);

        if (leftBarText != null)
            leftBarText.text = Mathf.RoundToInt(hp).ToString();
    }
}
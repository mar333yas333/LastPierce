using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AmmoSkill : MonoBehaviour
{
    [Header("Timing (Seconds)")]
    public float activeDuration = 13f;
    public float cooldownDuration = 53f;
    public KeyCode activateKey = KeyCode.E;

    [Header("UI (Image Type = Filled)")]
    public Image activeRing;        // 0 while cooling down, snaps to 1 when ready, drains 1 -> 0 when active
    public Image cooldownPoint;     // 0 on start/activate, fills 0 -> 1 over cooldownDuration

    [Header("Colors")]
    public Color ringIdleColor = new Color(1f, 0.85f, 0.2f, 0.65f);
    public Color ringActiveColor = new Color(1f, 0.95f, 0.35f, 1f);

    public static bool IsActive { get; private set; }
    public bool IsOnCooldown { get; private set; }

    private Coroutine activeCoroutine;
    private Coroutine cooldownCoroutine;
    public AudioSource audioSource;

    private void Start()
    {
        // Game starts on cooldown: can't activate yet
        IsActive = false;
        IsOnCooldown = true;

        if (activeRing != null)
        {
            activeRing.fillAmount = 0f;
            activeRing.color = ringIdleColor;
        }

        if (cooldownPoint != null)
            cooldownPoint.fillAmount = 0f;

        cooldownCoroutine = StartCoroutine(CooldownFillRoutine());
    }

    private void Update()
    {
        if (PauseMenu.IsPaused || GameOverMenu.IsGameOver || Time.timeScale == 0f)
            return;

        if (Input.GetKeyDown(activateKey) && !IsActive && !IsOnCooldown)
        {
            ActivateSkill();
            audioSource.PlayOneShot(audioSource.clip);
            
        }
    }

    public void ActivateSkill()
    {
        if (activeCoroutine != null) StopCoroutine(activeCoroutine);
        if (cooldownCoroutine != null) StopCoroutine(cooldownCoroutine);

        IsActive = true;
        IsOnCooldown = true;

        if (cooldownPoint != null)
            cooldownPoint.fillAmount = 0f;

        if (activeRing != null)
        {
            activeRing.fillAmount = 1f;
            activeRing.color = ringActiveColor;
        }

        activeCoroutine = StartCoroutine(ActiveDrainRoutine());
        cooldownCoroutine = StartCoroutine(CooldownFillRoutine());
    }

    private IEnumerator ActiveDrainRoutine()
    {
        float t = 0f;
        while (t < activeDuration)
        {
            t += Time.deltaTime;
            if (activeRing != null)
                activeRing.fillAmount = Mathf.Clamp01(1f - (t / activeDuration));
            yield return null;
        }

        if (activeRing != null)
        {
            activeRing.fillAmount = 0f;
            activeRing.color = ringIdleColor;
        }

        IsActive = false;
        activeCoroutine = null;
    }

    private IEnumerator CooldownFillRoutine()
    {
        float t = 0f;
        while (t < cooldownDuration)
        {
            t += Time.deltaTime;
            if (cooldownPoint != null)
                cooldownPoint.fillAmount = Mathf.Clamp01(t / cooldownDuration);
            yield return null;
        }

        if (cooldownPoint != null)
            cooldownPoint.fillAmount = 1f;

        IsOnCooldown = false;
        cooldownCoroutine = null;

        if (!IsActive && activeRing != null)
        {
            activeRing.fillAmount = 1f;
            activeRing.color = ringIdleColor;
        }
    }
}

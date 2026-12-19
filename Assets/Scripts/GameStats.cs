using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStats : MonoBehaviour
{
    public static GameStats instance;

    public static int kills = 0;
    public static float damageTaken = 0f;
    public static int bulletsUsed = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ResetOnPlayStart()
    {
        ResetStats();
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        ResetStats();
    }

    void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => ResetStats();

    public static void ResetStats()
    {
        kills = 0;
        damageTaken = 0f;
        bulletsUsed = 0;
    }

    public static void AddKill() => kills++;
    public static void AddDamageTaken(float amount) { if (amount > 0f) damageTaken += amount; }
    public static void AddBulletUsed() => bulletsUsed++;
}
// using UnityEngine;

// public class GameStats : MonoBehaviour
// {
//     public static GameStats instance;

//     public static int kills = 0;
//     public static float damageTaken = 0f;
//     public static int bulletsUsed = 0;

//     void Awake()
//     {
//         if (instance != null && instance != this)
//         {
//             Destroy(gameObject);
//             return;
//         }
//         instance = this;
//         ResetStats();
//     }
//     public static void ResetStats()
//     {
//         kills = 0;
//         damageTaken = 0f;
//         bulletsUsed = 0;
//     }

//     public static void AddKill()
//     {
//         kills++;
//     }

//     public static void AddDamageTaken(float amount)
//     {
//         if (amount > 0f)
//             damageTaken += amount;
//     }

//     public static void AddBulletUsed()
//     {
//         bulletsUsed++;
//     }
// }

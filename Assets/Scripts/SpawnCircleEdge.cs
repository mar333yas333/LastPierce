using UnityEngine;


public class SpawnCircleEdge : MonoBehaviour
{
    public GameObject Enemy;
    public Transform Tower;
    public MatchTimer matchTimer;

    public float startInterval = 5.5f;
    public float endInterval = 2.2f;

    private float R =120;
    private Vector3 SpawnPos;
    private Quaternion Toward_Tower_Rotation;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (matchTimer == null)
        {
            if (MatchTimer.instance != null)
                matchTimer = MatchTimer.instance;
            else
                matchTimer = FindAnyObjectByType<MatchTimer>();
        }

        Invoke("SpawnTick", startInterval);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void SpawnTick()
    {
        if (PauseMenu.IsPaused || GameOverMenu.IsGameOver || MatchTimer.isGameOver)
        {
            Invoke("SpawnTick", 0.5f);
            return;
        }

        if (Enemy != null && Tower != null)
        {
            Spawn_Ent();
        }

        float t = GetProgress01();
        float nextDelay = Mathf.Max(0.1f, Mathf.Lerp(startInterval, endInterval, t));
        Invoke("SpawnTick", nextDelay);
    }
    float GetProgress01()
    {
        if (matchTimer != null && matchTimer.durationSeconds > 0f)
            return Mathf.Clamp01(1f - (matchTimer.remainingTime / matchTimer.durationSeconds));

        return Mathf.Clamp01(Time.timeSinceLevelLoad / 300f);
    }
    void OnDisable()
    {
        CancelInvoke("SpawnTick");
    }
    private void Spawn_Ent()
    {
        Vector3 pos = Generate_Pos_Circle_Edge();
        Quaternion rot = Get_Toward_Tower_Rotation(pos);
        Instantiate(Enemy , pos , rot);
    }

    public Quaternion Get_Toward_Tower_Rotation(Vector3 spawnPos)
    {
        Vector3 direction = Tower.position - spawnPos;
        direction.y = 0f;
        Toward_Tower_Rotation = Quaternion.LookRotation(direction);
        return Toward_Tower_Rotation;
    }
    private Vector3 Generate_Pos_Circle_Edge()
    {
        float x,y,z;
        x=Random.Range(0,R);
        y = 6.5f;
        z = Mathf.Sqrt( Mathf.Max (0, ( (R*R) - (x*x) ) ) );

        int Chosen_Quarter=Random.Range(1,5);

        switch (Chosen_Quarter)
        {
            case 1:
                x*= 1;
                z*= 1;
                break;
            case 2:
                x*= -1;
                z*= 1;
                break;
            case 3:
                x*= -1;
                z*= -1;
                break;
            case 4:
                x*= 1;
                z*= -1;
                break;
            default:
            break;
        }

        SpawnPos=new Vector3(x,y,z);
        return SpawnPos;
    }
}

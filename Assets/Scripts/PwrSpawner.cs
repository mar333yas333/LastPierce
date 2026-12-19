using UnityEngine;

public class PwrSpawner : MonoBehaviour
{
    public GameObject PwrPrefab;
    private Vector3 spawnpos= new Vector3(0,1,0);
    // private float spawnRange=9f;

    private float C_Time;
    private float L_Time;
    private float Res_C_Down=60f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        L_Time=Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        C_Time=Time.time;
        if(C_Time>L_Time+Res_C_Down)
        {
            spawnPwr();     
            L_Time=C_Time;       
        }    
    }
    private void spawnPwr()
    {
        Vector3 center=new Vector3(0,0,0);
        spawnpos=GeneratePos(center);
        Instantiate(PwrPrefab,spawnpos,PwrPrefab.transform.rotation);
    }
    public Vector3 GeneratePos(Vector3 center, float minRadius = 35f, float maxRadius = 60f, float y = 3f)
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);

        // Square-root weighting gives uniform area distribution across the ring (annulus)
        float minSq = minRadius * minRadius;
        float maxSq = maxRadius * maxRadius;
        float radius = Mathf.Sqrt(Random.Range(minSq, maxSq));

        float x = center.x + Mathf.Cos(angle) * radius;
        float z = center.z + Mathf.Sin(angle) * radius;

        return new Vector3(x, y, z);
    }
    // private Vector3 generatelocation(float y=.2f)
    // {
    //     Vector3 Genspawnpos;
    //     float spawnPosX = Random.Range( -spawnRange, spawnRange);
    //     float spawnPosY = y;
    //     float spawnPosZ = Random.Range( -spawnRange, spawnRange);
    //     Genspawnpos= new Vector3(spawnPosX,spawnPosY,spawnPosZ);
    //     return Genspawnpos;
    // }
}

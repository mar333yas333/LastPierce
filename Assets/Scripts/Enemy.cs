using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Enemy : MonoBehaviour
{
    public Animator animator;

    public SpawnCircleEdge spawnCircleEdge;


    public FenceHealth fenceHealth;
    public PyramidHull pyramidHull;
    public float damage = 10f;
    public float attackInterval = 1f;
    private float timer = 0f;

    // public float Speed = 3;
    //public static float SpeedMul=1;
    public float Health =100;
    private bool FreeToMove=true;
    private bool Touching=false;

    private bool isDead = false;

    public MatchTimer matchTimer;

    [Header("Time-Based Speed")]
    public float startSpeed = 3f;
    public float endSpeed = 9f;
    public float minSpeed = 1f;
    public float maxSpeed = 8f; // Hard clamp
    public float SpeedMul = 1f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Awake()
    {
        // Search for "Spawner" and get its SpawnCircleEdge component
        GameObject spawnerObj = GameObject.Find("Spawner");
        if (spawnerObj != null)
        {
            spawnerObj.TryGetComponent(out spawnCircleEdge);
        }

        if (spawnCircleEdge == null)
        {
            spawnCircleEdge = FindAnyObjectByType<SpawnCircleEdge>();
        }

        // Use FenceHealth.instance directly if available, otherwise search for "Fence"
        if (FenceHealth.instance != null)
        {
            fenceHealth = FenceHealth.instance;
        }
        else
        {
            GameObject fenceObj = GameObject.Find("Fence");
            if (fenceObj != null)
            {
                fenceObj.TryGetComponent(out fenceHealth);
            }

            if (fenceHealth == null)
            {
                fenceHealth = FindAnyObjectByType<FenceHealth>();
            }
        }
        // Assign pyramidHull from singleton if available
        if (PyramidHull.instance != null)
        {
            // Assigned instance to pyramidHull field instead of class name
            pyramidHull = PyramidHull.instance;
        }
        else
        {
            // Searched for "Pyramid" object instead of "Fence"
            GameObject pyramidObj = GameObject.Find("Pyramid");
            if (pyramidObj != null)
            {
                // Retrieved PyramidHull component instead of FenceHealth
                pyramidObj.TryGetComponent(out pyramidHull);
            }

            if (pyramidHull == null)
            {
                // Fallback search for PyramidHull component
                pyramidHull = FindAnyObjectByType<PyramidHull>();
            }
        }
    }
    
    void Start()
    {
        if (matchTimer == null)
        {
            if (MatchTimer.instance != null)
                matchTimer = MatchTimer.instance;
            else
                matchTimer = FindAnyObjectByType<MatchTimer>();
        }
        FreeToMove=true;
        Touching=false;
        StartCoroutine(FixRot());
        isDead = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;
        
        if (fenceHealth != null && !fenceHealth.gameObject.activeInHierarchy && animator != null)
        {
            animator.SetBool("Attacking", false);
        }          
        if (Health <= 0)
        {
            Die();
            FreeToMove=false;
            return;
        }
        if (FreeToMove)
        {
            float currentSpeed = GetClampedSpeed();
            transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
        }
    }
    float GetProgress01()
    {
        if (matchTimer != null && matchTimer.durationSeconds > 0f)
            return Mathf.Clamp01(1f - (matchTimer.remainingTime / matchTimer.durationSeconds));

        return Mathf.Clamp01(Time.timeSinceLevelLoad / 300f);
    }

    float GetClampedSpeed()
    {
        float t = GetProgress01();
        float scaledSpeed = Mathf.Lerp(startSpeed, endSpeed, t) * SpeedMul;
        return Mathf.Clamp(scaledSpeed, minSpeed, maxSpeed);
    }
    public void TakeDamage(int damage, float range)
    {
        if (isDead) return;
        Health -= damage;
        Debug.Log($"{name} took {damage} damage. Health is now {Health}");
    }
    public void Die()
    {
        if (isDead) return;
        isDead = true;
        FreeToMove = false;
        GameStats.AddKill();
        animator.SetTrigger("Die");

        Vector3 deathPos = transform.position;
        //Destroy(gameObject);
        if (TryGetComponent<Rigidbody>(out var rb))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.useGravity = false;
            rb.detectCollisions = false;
        }
        if (TryGetComponent<BoxCollider>(out var BC))
        {
            BC.enabled = false;
        }
        transform.position = deathPos;
        // Destroy(gameObject, 5f);
    }
    void OnCollisionStay(Collision collision)
    {
        if (isDead || Health <= 0f) return;
        if (collision.gameObject.CompareTag("Fence") || collision.gameObject.CompareTag("Pyramid"))
        {
            animator.SetBool("Attacking",true);
            timer = timer - Time.deltaTime;
            if (timer <= 0f)
            {
                if(collision.gameObject.CompareTag("Fence"))
                {
                    if (FenceHealth.instance != null)
                        {
                            // FenceHealth.instance.TakeDamage(damage);
                            // GameStats.AddDamageTaken(damage);
                            float dealt = FenceHealth.instance.TakeDamage(damage);
                            GameStats.AddDamageTaken(dealt);
                        }
                }
                else if(collision.gameObject.CompareTag("Pyramid"))
                {
                    if (PyramidHull.instance != null)
                        {   
                            // PyramidHull.instance.TakeDamage(damage);
                            // GameStats.AddDamageTaken(damage);
                            float dealt = PyramidHull.instance.TakeDamage(damage);
                            GameStats.AddDamageTaken(dealt);
                        }
                }
                timer = attackInterval;
            }
        }
    }
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Fence") || collision.gameObject.CompareTag("Pyramid"))
        {
            if (animator != null)
            {
                animator.SetBool("Attacking", false);
            }
        }
    }
    IEnumerator FixRot()
    {
        while (!isDead)
        {
            if (spawnCircleEdge != null)
            {
                Vector3 pos = transform.position;
                Quaternion rot = spawnCircleEdge.Get_Toward_Tower_Rotation(pos);
                transform.rotation = rot;
            }
            //Debug.Log("rot again after 0.5s");

            // Pause 0.5 seconds, then repeat the loop
            yield return new WaitForSeconds(Random.Range(0f, 0.5f));
            // yield return new WaitForSeconds(0.5f);
        }
    }
}

using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class CamGun : MonoBehaviour
{
    [Header("Reload Effect")]
    // Added Volume reference for the vigi post-processing volume
    public Volume reloadVolume;
    // Changed default intensity from 77.5f to 0.775f (0..1 scale)
    public float reloadEffectIntensity = 0.775f;
    // Changed active reload intensity from 100f to 1f (100% on 0..1 scale)
    public float activeReloadIntensity = 1f;
    // Store idle Vignette intensity so reload can restore it cleanly
    private float baseReloadIntensity = 0.775f;
    // Cache Vignette override from the Volume profile
    private Vignette vignetteOverride;



    [Header("Scope UI")]
    public Image rifleAmmoFill;          // Left arc fill
    public Image pocketAmmoFill;         // Right arc fill
    public TMP_Text rifleAmmoText;       // Bottom end of left arc
    public TMP_Text pocketAmmoText;      // Bottom end of right arc
    public Image[] pocketBalls;          // Optional threshold balls
    public int[] ballThresholds = { 8, 16, 24, 32 };

    [Header("Audio")]
    public AudioClip Ambient_SFX;
    public AudioSource ambientSource;
    [Range(0f, 1f)] public float ambientVolume = 0.35f;
    public AudioSource source;
    public AudioClip Shoot_SFX;
    public AudioClip Recoil_SFX;
    public AudioClip Reload_SFX;

    public float minShootPitch = 0.95f;
    public float maxShootPitch = 1.05f;

    //public Camera Cam;

    public int damage=100;
    public float range=300;

    public int ammoBase=16;
    public int ammoCurrent=0;
    public int ammoMax=40;
    public int ammoMin=0;

    public int ammoRifleBase=0;
    public int ammoRifleCurrent=8;
    public int ammoRifleMax=8;
    public int ammoRifleMin=8;

    public float ReloadTime=3;
    private Coroutine reloadCoroutine;
    public bool isReloading=false;
    
    public float RecoilTime= 2f;
    private Coroutine shootCoroutine;
    public bool isRecoiling=false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Awake()
    {
        if (ambientSource != null && Ambient_SFX != null)
        {
            ambientSource.clip = Ambient_SFX;
            ambientSource.loop = true;
            ambientSource.spatialBlend = 0f; // Static / 2D
            ambientSource.pitch = 1f;
            ambientSource.volume = ambientVolume;
            ambientSource.Play();
        }
        
        //source = GetComponent<AudioSource>();
        
        baseReloadIntensity = reloadEffectIntensity;
        reloadVolume.profile.TryGet(out vignetteOverride);
        
        SetReloadIntensity(baseReloadIntensity);
    }

    void Start()
    {
        ammoCurrent=ammoBase;
        ammoRifleCurrent=ammoRifleBase;
        UpdateRifleAmmoUI();
        UpdatePocketAmmoUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (PauseMenu.IsPaused || GameOverMenu.IsGameOver || Time.timeScale == 0f)
        return;
        // print(transform.position);
        // print(transform.forward);
        UpdateRifleAmmoUI();
        UpdatePocketAmmoUI();
        if (Input.GetButtonDown("Fire1") && ammoRifleCurrent > 0 && !isRecoiling)
        {
            if(isReloading )
            {
                StopReload_SFX();
                StopCoroutine(reloadCoroutine); 
                reloadCoroutine = null;  
                isReloading = false;  
                SetReloadIntensity(baseReloadIntensity);  
                Shoot();
                //Debug.Log("Interrupted shooted"+"\n"+ammoRifleCurrent+" || "+ammoCurrent+"\n"+isReloading);
                //recoil
            }
            else
            {
                
                Shoot();
                Debug.Log("shooted"+"\n"+ammoRifleCurrent+" || "+ammoCurrent+"\n"+isReloading);
                //recoil
            }
            
        }
        else if( !isReloading && ammoRifleCurrent < 1 && ammoCurrent > 0)
        {

            reloadCoroutine = StartCoroutine(ReloadRoutine());
            Debug.Log("Reloading"+"\n"+ammoRifleCurrent+" || "+ammoCurrent+"\n"+isReloading);
        }
        if(Input.GetKeyDown(KeyCode.R) && !isReloading && ammoCurrent>0)
        {
            if(ammoRifleCurrent<ammoRifleMax && !isReloading)
            {
                reloadCoroutine = StartCoroutine(ReloadRoutine());
                Debug.Log("Reloading"+"\n"+ammoRifleCurrent+" || "+ammoCurrent+"\n"+isReloading);
            }
        }
    }
    void Shoot()
    {
        Debug.Log("shoot 1st line");
        PlayShoot();
        ammoRifleCurrent-=1;
        GameStats.AddBulletUsed();

        UpdateRifleAmmoUI();
        UpdatePocketAmmoUI();
        
        shootCoroutine = StartCoroutine(ShootRoutine());

        if (ammoRifleCurrent == 0 && !isReloading && ammoCurrent > 0)
        {
            if (shootCoroutine != null)
            {
                StopCoroutine(shootCoroutine);
                shootCoroutine = null;
            }
            isRecoiling = false;
            reloadCoroutine = StartCoroutine(ReloadRoutine());
        }

        // if(ammoRifleCurrent>0)
        // {
        //     shootCoroutine=StartCoroutine("ShootRoutine");
        // }

        // if( ammoRifleCurrent == 0 && ! isReloading && ammoCurrent>0)
        // {
        //     reloadCoroutine = StartCoroutine(ReloadRoutine());
        //     Debug.Log("HIT Zero Reloading"+"\n"+ammoRifleCurrent+" || "+ammoCurrent+"\n"+isReloading);
        // }
        RaycastHit hit;
            // Collider[] everything = Physics.OverlapSphere(transform.position, 2000f, ~0, QueryTriggerInteraction.Collide);
            // Debug.Log("Total colliders in range: " + everything.Length);
            // for (int i = 0; i < Mathf.Min(everything.Length, 15); i++)
            //     Debug.Log("  " + everything[i].name + " at " + everything[i].transform.position);
        // Bitshift index 6 to get Layer 6, then invert (~) so everything EXCEPT Layer 6 is hit
        int layerMask = ~(1 << 6);
        Debug.Log(range);
            //         Debug.Log("Origin: " + transform.position + " | Dir: " + transform.forward + " | Object: " + gameObject.name);

            // // 1. Does the ray hit ANYTHING (ground, fence, zombie) on all layers?
            // RaycastHit[] all = Physics.RaycastAll(transform.position, transform.forward, range, ~0, QueryTriggerInteraction.Collide);
            // Debug.Log("RaycastAll hits: " + all.Length);
            // foreach (var h in all)
            //     Debug.Log("  hit: " + h.collider.name + " | layer: " + LayerMask.LayerToName(h.collider.gameObject.layer) + " | dist: " + h.distance);

            // // 2. Are there colliders around the ray's path?
            // Collider[] near = Physics.OverlapSphere(transform.position + transform.forward * 10f, 10f, ~0);
            // Debug.Log("Colliders near: " + near.Length);
            // foreach (var c in near)
            //     Debug.Log("  near: " + c.name + " | layer: " + LayerMask.LayerToName(c.gameObject.layer) + " | enabled: " + c.enabled);
        //if (Physics.Raycast(transform.position, transform.forward, out hit, range, ~0, QueryTriggerInteraction.Collide))
        if (Physics.Raycast(transform.position, transform.forward, out hit, range,layerMask))
        {
            
            Debug.Log(hit.transform.name+ "inside first if");
            
            

            if (hit.transform.gameObject != null &&  hit.transform.gameObject.CompareTag("Target") )
            {
                Debug.Log(hit.transform.name+ "inside second target if");
                if (hit.transform.gameObject.TryGetComponent<Enemy>(out Enemy target))
                {
                    Debug.Log(hit.transform.name+ "Got his script ad damaged him");
                    target.TakeDamage(damage, range);
                    
                    if(AmmoSkill.IsActive)
                    {
                        ammoCurrent+=4;
                        ammoCurrent=Mathf.Clamp(ammoCurrent,ammoMin,ammoMax);
                        UpdatePocketAmmoUI();    
                    }
                    

                    Debug.Log("HIT Enemey"+"\n"+ammoRifleCurrent+" || "+ammoCurrent+"\n"+isReloading);
                         
                }
                
            }
            else if(hit.transform.gameObject != null && hit.transform.gameObject.CompareTag("Pwr"))
            {
                if(hit.transform.gameObject.TryGetComponent<Destroy_After_Time>(out Destroy_After_Time pwr))
                {
                    pwr.activate();
                }
            }
        }else{Debug.Log("hit nothing");}
    }

    private IEnumerator ReloadRoutine()
    {
        StopReCoil_SFX();
        PlayReload_SFX();
        isReloading=true;
        SetReloadIntensity(activeReloadIntensity);

        yield return new WaitForSeconds(ReloadTime);

        Reload();
        //Debug.Log("Reloaded"+"\n"+ammoRifleCurrent+" || "+ammoCurrent+"\n"+isReloading);
        isReloading = false; 
        reloadCoroutine = null;
        SetReloadIntensity(baseReloadIntensity);
    }
    private IEnumerator ShootRoutine()
    {
        PlayRecoil_SFX();
        isRecoiling=true;
        yield return new WaitForSeconds(RecoilTime);

        isRecoiling=false;
        shootCoroutine = null;
    }
    void Reload()
    {
        int Missing = (ammoRifleMax-ammoRifleCurrent) ;
        if( ammoCurrent >= Missing )
        {
            ammoCurrent-=Missing;
            ammoRifleCurrent= ammoRifleMax;
            UpdateRifleAmmoUI();
            UpdatePocketAmmoUI();
            //Debug.Log("Reloading"+"\n"+"ammo more than miss");
        }
        else if( ammoCurrent < Missing && ammoCurrent > 0 )
        {
            ammoRifleCurrent+= ammoCurrent;
            ammoCurrent=0;
            UpdateRifleAmmoUI();
            UpdatePocketAmmoUI();
           // Debug.Log("Reloading"+"\n"+"ammo less than miss");
        }
    }
    public void PlayShoot()
    {
        source.pitch = Random.Range(minShootPitch, maxShootPitch);
        source.PlayOneShot(Shoot_SFX);
    }

    public void PlayRecoil_SFX()
    {
        source.pitch = 1f;
        source.clip = Recoil_SFX;
        source.Play();
    }
    public void StopReCoil_SFX()
    {
        if (source.clip == Recoil_SFX && source.isPlaying)
        {
            source.Stop();
        }
    }

    // public void PlayReload()
    // {
    //     source.pitch = 1f;
    //     source.PlayOneShot(Reload_SFX);
    // }
    public void PlayReload_SFX()
    {
        source.pitch = 1f;
        source.clip = Reload_SFX;
        source.Play();
    }

    public void StopReload_SFX()
    {
        if (source.clip == Reload_SFX && source.isPlaying)
        {
            source.Stop();
        }
    }
    // void UpdatePocketAmmoUI()
    // {
    //     for (int i = 0; i < pocketDots.Length; i++)
    //     {
    //         // How many bullets belong to this specific dot (each dot = 8 rounds)
    //         int ammoInThisDot = Mathf.Clamp(ammoCurrent - (i * ammoRifleMax), 0, ammoRifleMax);
    //         pocketDots[i].fillAmount = (float)ammoInThisDot / ammoRifleMax;
    //     }
    // }
    void UpdateRifleAmmoUI()
    {
        if (rifleAmmoFill != null && ammoRifleMax > 0)
        {
            float targetFill = (float)ammoRifleCurrent / ammoRifleMax;
            rifleAmmoFill.fillAmount = Mathf.Clamp01(targetFill);
        }

        if (rifleAmmoText != null)
        {
            rifleAmmoText.text = ammoRifleCurrent.ToString();
        }
    }
    void UpdatePocketAmmoUI()
    {
        // 1. Right bar fill (0 to ammoMax)
        if (pocketAmmoFill != null && ammoMax > 0)
        {
            pocketAmmoFill.fillAmount = Mathf.Clamp01((float)ammoCurrent / ammoMax);
        }

        // 2. Bottom-right text (shows exact reserve ammo)
        if (pocketAmmoText != null)
        {
            pocketAmmoText.text = ammoCurrent.ToString();
        }

        // 3. Optional 4 threshold balls (full at 8, 16, 24, 32)
        if (pocketBalls != null && ballThresholds != null)
        {
            int count = Mathf.Min(pocketBalls.Length, ballThresholds.Length);
            for (int i = 0; i < count; i++)
            {
                if (pocketBalls[i] == null) continue;

                pocketBalls[i].fillAmount = (ammoCurrent >= ballThresholds[i]) ? 1f : 0f;
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawRay(transform.position, transform.forward * range);
    }
    public void SetReloadIntensity(float value)
    {
    reloadEffectIntensity = Mathf.Clamp01(value);
        if (vignetteOverride != null)
            vignetteOverride.intensity.value = reloadEffectIntensity;
    }
}

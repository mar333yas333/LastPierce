using System;
using UnityEngine;

public class Destroy_After_Time : MonoBehaviour
{
    
    private float Health=100;
    private float C_Time;
    private float L_Time;
    private float Life_Time=9f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        
    }
    void Start()
    {
        L_Time=Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        C_Time=Time.time;
        if(C_Time>L_Time+Life_Time)
        {
            Destroy(gameObject);     
            L_Time=C_Time;       
        } 
    }

    public void activate()
    {
        if (FenceHealth.instance == null) return;

        FenceHealth.instance.Heal(Health);
        Destroy(gameObject);
    }

}

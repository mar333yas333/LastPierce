using UnityEngine;

public class Rotate_Object : MonoBehaviour
{
    private Vector3 Rot_Speed=new Vector3(0f,-360f,0f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.Rotate(Rot_Speed*Time.deltaTime);
    }
}

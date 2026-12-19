using UnityEngine;

public class SimpleRingSpawn : MonoBehaviour
{
    public GameObject[] trees;
    public int count = 300;
    public float minRadius = 110f;
    public float maxRadius = 170f;
    public float groundY = 0f;

    [ContextMenu("Spawn")]
    void Spawn()
    {
        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float dist = Random.Range(minRadius, maxRadius);

            Vector3 pos = new Vector3(
                transform.position.x + Mathf.Cos(angle) * dist,
                groundY,
                transform.position.z + Mathf.Sin(angle) * dist
            );

            Quaternion rot = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            GameObject t = Instantiate(trees[Random.Range(0, trees.Length)], pos, rot, transform);
            t.transform.localScale = Vector3.one * Random.Range(0.85f, 1.25f);
        }
    }

    [ContextMenu("Clear")]
    void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            DestroyImmediate(transform.GetChild(i).gameObject);
    }
}
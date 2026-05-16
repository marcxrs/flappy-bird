using UnityEngine;

public class Spawner : MonoBehaviour
{
    public float queueTime = 1.5f;
    private float time = 0f;

    public GameObject Obstacle;

    public float height;
    
    void Update()
    {
        if (time > queueTime)
        {
            GameObject go = Instantiate(Obstacle);
            go.transform.position = transform.position + new Vector3(0, Random .Range(-height, height), 0);
            time = 0;
        }
        
        time += Time.deltaTime;
    }
}

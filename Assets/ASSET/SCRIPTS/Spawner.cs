using UnityEngine;

public class Spawner : MonoBehaviour
{
    private Transform tf;
    [SerializeField] private GameObject entity;
    private float spawnDelay = 0.1f;
    private float timer = 0f;
    void Awake()
    {
        tf = GetComponentInParent<Transform>();
        timer = 0f;
    }
    private Vector2 GetRandomPos()
    {
        float x = Random.Range(-2f,2f);
        return new Vector2(x,tf.position.y);
    }
    void Update()
    {
        timer += Time.deltaTime;
        if(timer >= spawnDelay){
            Instantiate(entity,GetRandomPos(),Quaternion.identity);
            timer = 0f;
        }
    }
}

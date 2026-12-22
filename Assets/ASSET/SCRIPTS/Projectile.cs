using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private Collider2D cd;
    public float damage = 50f;
    void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("DeadZone")) Destroy(gameObject, 1f);
    }
}

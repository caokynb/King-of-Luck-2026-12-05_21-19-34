using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private float hp = 100f;
    private Collider2D cd;
    void Awake()
    {
        cd = GetComponentInParent<Collider2D>();
    }
    public void TakeDamage(float damage)
    {
        hp-=damage;
        if(hp<=0f) Die();
    }
    public void Die()
    {
        Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Projectile"))
        {
            if (collider.TryGetComponent(out Projectile projectile))
            {
                TakeDamage(projectile.damage);
            }
        }
    }
}

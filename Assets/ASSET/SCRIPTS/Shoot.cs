using UnityEngine;

public class Shoot : MonoBehaviour
{
    [SerializeField] private GameObject projectile;
    [SerializeField] private Transform tf;
    [SerializeField] private BoxCollider2D attackZone;
    [SerializeField] private float projectileSpeed;
    [SerializeField] public float attackSpeed;
    void Update()
    {
        
    }
    public void Attack(Collider2D cd)
    {
        Quaternion rotation = GetRotation(
            tf.position,
            projectileSpeed,
            cd.transform.position,
            cd.attachedRigidbody != null
                ? cd.attachedRigidbody.linearVelocity
                : Vector2.zero
        );
        GameObject bullet = Instantiate(
            projectile,
            tf.position,
            rotation
        );
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        Vector2 direction = rotation * Vector3.right;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle+90f);
        bulletRb.linearVelocity = direction * projectileSpeed;
    }
    private Quaternion GetRotation(Vector2 posProj, float velProj, Vector2 posDummy, Vector2 velDummy)
    {   
        Vector2 d = posDummy - posProj;
        float a = velDummy.sqrMagnitude - velProj * velProj;
        float b = 2f * Vector2.Dot(d, velDummy);
        float c = d.sqrMagnitude;
        float t = -1f;

        if (Mathf.Abs(a) < 1e-5f)
        {
            if (Mathf.Abs(b) > 1e-5f) t = -c / b;
        }
        else
        {
            float delta = b * b - 4f * a * c;
            if (delta >= 0f)
            {
                float sq = Mathf.Sqrt(delta);
                float t1 = (-b - sq) / (2f * a);
                float t2 = (-b + sq) / (2f * a);
                if (t1 > 0f && t2 > 0f) t = Mathf.Min(t1, t2);
                else if (t1 > 0f) t = t1;
                else if (t2 > 0f) t = t2;
            }
        }

        Vector2 dir = t > 0f ? posDummy + velDummy * t - posProj : d;
        float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        return Quaternion.Euler(0f, 0f, ang);
    }
}

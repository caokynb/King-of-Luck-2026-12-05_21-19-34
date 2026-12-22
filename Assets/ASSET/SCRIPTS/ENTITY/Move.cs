using UnityEngine;

public class Move : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    private Rigidbody2D rb;
    void Awake()
    {
        rb = GetComponentInParent<Rigidbody2D>();
        if(rb == null) Debug.Log("No RIGIDBODY GNG");
        rb.linearVelocityY = -speed;
    }
    void Update()
    {
        
    }
}

using UnityEngine;

public class AttackZone : MonoBehaviour
{
    private Shoot shoot;
    private float attackTimer = 0f;
    void Awake()
    {
        shoot = GetComponentInParent<Shoot>();
        attackTimer = shoot.attackSpeed;
    }

    void OnTriggerStay2D(Collider2D cd)
    {
        if(!cd.CompareTag("Enemy")) return;
        Debug.Log("Trigger: " + cd.name);
        if(attackTimer > 0) attackTimer -= Time.deltaTime;
        else
        {
            shoot.Attack(cd);
            attackTimer = shoot.attackSpeed;
        }
        
    }
}
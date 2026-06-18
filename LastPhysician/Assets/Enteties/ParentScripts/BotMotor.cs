using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BotMotor : MonoBehaviour
{

    public Rigidbody2D rb;
    public float speed;
    [SerializeField] public Animator anim;
    [SerializeField] public Transform attackPoint;
    [SerializeField] public float attackRange;
    [SerializeField] public float attackPointOffest;
    [SerializeField] public LayerMask enemyLayers;
    [SerializeField] public int damage;
    [SerializeField] public float hitStrngth;
    public bool canAttack = true;
    bool moving;
    Vector2 lookDirection = Vector2.down;

    public abstract void Move(Vector2 movementVector);
    public abstract IEnumerator Attack();

    void Start()
    {
        int diff = DifficultyManager.Instance.difficulty;
        
        switch (diff)
        {
            case 1:
            damage = 10;
            break;
            case 2:
            damage = 20;

            break;
            default:
            damage = 5;

            break;
        }

    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    //simple mobs
    public void AttackAnim()
    {
        anim.SetTrigger("Fire");
    }
    public void MoveAnim()
    {

        if (rb.velocity.magnitude > 0.1f)
        {
            moving = true;
        }
        else
        {
            moving = false;
        }
        anim.SetBool("Moving", moving);

    }

    //complex mobs

    public void AttackAnimC()
    {
        anim.SetTrigger("Attack1");
    }
    public void MoveAnimC(Vector2 moveDirection)
    {
        Vector2 inputDirection = moveDirection;

        if (inputDirection.magnitude > 0.1f && rb.velocity.magnitude > 0.1f)
        {
            moving = true;
            lookDirection = inputDirection;
        }
        else
        {
            moving = false;
        }

        anim.SetFloat("X", lookDirection.x);
        anim.SetFloat("Y", lookDirection.y);
        anim.SetBool("Moving", moving);
    }


    public abstract bool CanDealDamage();

}

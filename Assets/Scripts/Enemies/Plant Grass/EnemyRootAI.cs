using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRootAI : MonoBehaviour
{
    public Animator animator;
    public PlayerHealth playerHealth;
    public SpriteRenderer spriteFlip;
    public Transform[] patrolPoints;

    public float moveSpeed;
    public float attackSpeed = 2f;
    public float attackRange = 2f;

    public int patrolDestination;
    public int maxHealth = 100;
    public int damage;
    int currentHealth;

    public string newTag;

    private GameObject player;
    private float canAttack;


    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        currentHealth = maxHealth;   
    }

    void Update()
    {
        animator.SetTrigger("CanWalk");

        Slap();

        if(patrolDestination == 0)
        {
            transform.position = Vector2.MoveTowards(transform.position, patrolPoints[0].position, moveSpeed * Time.deltaTime);

            if(Mathf.Abs(transform.position.x - patrolPoints[0].position.x) < .2f)
            {
                patrolDestination = 1;
                Flip();
            }
        }

        if(patrolDestination == 1)
        {
            transform.position = Vector2.MoveTowards(transform.position, patrolPoints[1].position, moveSpeed * Time.deltaTime);

            if(Mathf.Abs(transform.position.x - patrolPoints[1].position.x) < .2f)
            {
                patrolDestination = 0;
                Flip();
            }
        }
    }

    private void Slap()
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);
        float positionDifference = transform.position.x - player.transform.position.x;

        if(distance <= attackRange)
        {
            if((positionDifference >= 0 && patrolDestination == 0) || (positionDifference < 0 && patrolDestination == 1))
            {
                if(attackSpeed <= canAttack && !playerHealth.isDead)
                {
                    animator.SetTrigger("Slap");
                    playerHealth.TakeDamage(damage);
                    canAttack = 0f;
                }

                else
                {
                    canAttack += Time.deltaTime;
                }
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        animator.SetTrigger("Hurt");

        if(currentHealth <=0)
        {
            Die();
        }
    }

    void Die()
    {
        animator.SetBool("IsDead", true);
        GetComponent<EnemyRootAI>().enabled = false;
        
        int EnemyGrass = LayerMask.NameToLayer("EnemyDead");
        gameObject.layer = EnemyGrass;

        gameObject.tag = newTag;
    }

    private void Flip()
    {
        transform.Rotate(0f,180f,0f);
    }
}

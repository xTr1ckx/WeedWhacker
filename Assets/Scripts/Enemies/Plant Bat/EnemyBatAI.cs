using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class EnemyBatAI : MonoBehaviour
{
    public Animator animator;
    public PlayerHealth playerHealth;
    public AIPath aiPath;
    public Transform player;

    public int maxHealth = 30;
    public int damage;
    int currentHealth;

    public float attackSpeed = 1f;
    public float attackRange = 10f;

    public string newTag;

    private float canAttack;


    private void Start()
    {
        currentHealth = maxHealth;   
    }

    private void Update()
    {
        if(Vector3.Distance(player.position, transform.position) < attackRange)
        {
            aiPath.canMove = true;
        }

        else
        {
            aiPath.canMove = false;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if(attackSpeed <= canAttack && !playerHealth.isDead)
            {
                animator.SetTrigger("Bite");
                playerHealth.TakeDamage(damage);
                canAttack = 0f;
            }

            else
            {
                canAttack += Time.deltaTime;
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

        GetComponent<EnemyBatAI>().enabled = false;
        GetComponent<AIDestinationSetter>().enabled = false;
        GetComponent<Seeker>().enabled = false;
        GetComponent<AIPath>().enabled = false;
        GetComponent<Rigidbody2D>().gravityScale = 3;

        int EnemyBat = LayerMask.NameToLayer("EnemyDead");
        gameObject.layer = EnemyBat;

        gameObject.tag = newTag;
    }
}

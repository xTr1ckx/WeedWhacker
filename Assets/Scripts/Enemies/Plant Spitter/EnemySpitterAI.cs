using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpitterAI : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer spriteFlip;
    public GameObject spit;
    public Transform spitSpawn;

    public int maxHealth = 80;
    int currentHealth;

    public string newTag;

    private GameObject player;
    private float timer;


    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        currentHealth = maxHealth;   
    }

    void Update()
    {
        Flip();
        
        float distance = Vector2.Distance(transform.position, player.transform.position);

        if(distance < 9 && !player.GetComponent<PlayerHealth>().isDead)
        {
            timer += Time.deltaTime;

            if(timer > 2)
            {
                animator.SetBool("Spit", true);
                timer = 0;
                Shoot();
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
        GetComponent<EnemySpitterAI>().enabled = false;
            
        int EnemyFlower = LayerMask.NameToLayer("EnemyDead");
        gameObject.layer = EnemyFlower;

        gameObject.tag = newTag;
    }

    private void Flip()
    {
        if(transform.position.x > player.transform.position.x)
            transform.rotation = Quaternion.AngleAxis(0, Vector3.up);

        else
            transform.rotation = Quaternion.AngleAxis(180, Vector3.up);
    }

    void Shoot()
    {
        Instantiate(spit, spitSpawn.position, Quaternion.identity);
    }
}
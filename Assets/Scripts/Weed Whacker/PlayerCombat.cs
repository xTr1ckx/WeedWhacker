using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Animator animator;
    public Transform attackPoint;
    public LayerMask enemyLayers;

    public float attackRange = 0.5f;
    public float attackRate = 2f;
    public float attackDelay = 0f;
    float nextAttackTime = 0f;
    
    public int attackDamage = 20;

    private int flower;
    private int bat;
    private int grass;

    void Awake()
    {
        flower = LayerMask.NameToLayer("EnemyFlower");
        bat = LayerMask.NameToLayer("EnemyBat");
        grass = LayerMask.NameToLayer("EnemyGrass");
    }

    void Update()
    {
        if(Time.time >= nextAttackTime)
        {
            if(Input.GetKeyDown(KeyCode.P))
            {
                StartCoroutine(Attack());
                    //Attack();
                    //InvokeRepeating("Attack", 2f, 0);
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }

    IEnumerator Attack()
    {
        animator.SetTrigger("Attack");
        
        yield return new WaitForSeconds(attackDelay);

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        if(hitEnemies.Length != 0)
        {
            int hitEnemyLayer = (hitEnemies[0].gameObject.layer);

            if(hitEnemyLayer == flower)
            {
                hitEnemies[0].GetComponent<EnemySpitterAI>().TakeDamage(attackDamage);
            }

            else if(hitEnemyLayer == bat)
            {
                hitEnemies[0].GetComponent<EnemyBatAI>().TakeDamage(attackDamage);
            }

            else if(hitEnemyLayer == grass)
            {
                hitEnemies[0].GetComponent<EnemyRootAI>().TakeDamage(attackDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if(attackPoint == null)
            return;

        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public Animator animator;
    public int maxHealth = 100;
    public int currentHealth;
    public bool isDead;

    public HealthBarScript healthBar;
    public DeathScreen gameManager;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
        isDead = false;
    }

    public void Heal(int damage)
    {
        currentHealth += damage;

        healthBar.SetHealth(currentHealth);

        if(currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        healthBar.SetHealth(currentHealth);

        animator.SetTrigger("Hurt");

        if(currentHealth <=0 && !isDead)
        {
            Die();
        }
    }

    void Die()
    {
        animator.SetBool("isDead", true);
        isDead = true;

        GetComponent<PlayerHealth>().enabled = false;
        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerCombat>().enabled = false;

        int WeedWhacker = LayerMask.NameToLayer("PlayerDead");
        gameObject.layer = WeedWhacker;

        healthBar.StopBeating();
        gameManager.gameOver();
    }
}

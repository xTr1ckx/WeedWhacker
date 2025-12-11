using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPickUp : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            var healthComponent = collision.GetComponent<PlayerHealth>();
            
            if(healthComponent != null)
            {
                healthComponent.Heal(15);
            }
        
        gameObject.SetActive(false);
        }
    }
}

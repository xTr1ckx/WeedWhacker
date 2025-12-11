using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompanionAI : MonoBehaviour
{
    public Animator animator;
    public Transform playerTransform;
    public Rigidbody2D rigidBody;
    public Transform target;
    public SpriteRenderer spriteFlip;
    public Vector3 velocity = Vector3.zero;

    public float moveSpeed;
    public float targetPosition;

    void Update()
    {
        TargetFollow();
        Flip();
    }

    void TargetFollow()
    {
        float currentdistance = Mathf.Abs(target.position.x - transform.position.x);

        if (currentdistance > targetPosition) 
        {
            animator.SetBool("Walk", true);
            float move = ((target.position.x - transform.position.x) > 0 ? 1 : -1) * moveSpeed * Time.fixedDeltaTime; 

            Vector3 targetVelocity = new Vector2(move, rigidBody.velocity.y);
			rigidBody.velocity = targetVelocity; 
        }

        else
        {
            animator.SetBool("Walk", false);
            Vector3 targetVelocity = new Vector2(0, rigidBody.velocity.y);
            rigidBody.velocity = targetVelocity;
        }
    }

    private void Flip()
    {
        if(playerTransform.position.x > transform.position.x)
            spriteFlip.flipX = false;

        else
            spriteFlip.flipX = true;
    }

}

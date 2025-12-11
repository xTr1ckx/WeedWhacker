using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerController2D controller;
    public Animator animator;
    public CapsuleCollider2D wwcollider;

    public float runSpeed = 25f;
    float horizontalMove = 0f;

    bool jump = false;
    bool crouch = false;

    Vector2 colliderSizeStanding = new Vector2(1.308469f, 2.074082f);
    Vector2 colliderOffsetStanding = new Vector2(0.05814648f, 0.03672868f);
    Vector2 colliderSizeCrouching = new Vector2(1.308469f, 1.50f);
    Vector2 colliderOffsetCrouching = new Vector2(0.05814648f, -0.2398334f);


    void Update()
    {
            horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;
        
            animator.SetFloat("Speed", Mathf.Abs(horizontalMove));

        if(Input.GetKeyDown(KeyCode.Space))
        {
            jump = true;
            animator.SetBool("isJumping", true);
        }

        if(Input.GetKeyDown(KeyCode.C))
        {
            if(crouch)
            {
                wwcollider.size = colliderSizeStanding;
                wwcollider.offset = colliderOffsetStanding;
            }

            else
            {
                wwcollider.size = colliderSizeCrouching;
                wwcollider.offset = colliderOffsetCrouching;
            }

            crouch = !crouch;
        }
    }

    public void OnLanding()
    {
        animator.SetBool("isJumping", false);
    }

    public void OnCrouching(bool isCrouching)
    {
        animator.SetBool("isCrouching", isCrouching);
    }
    
    void FixedUpdate()
    {
            controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump);
            jump = false;

    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationStateController : MonoBehaviour
{
    private Animator animator;
    private PlayerController playerController;
    int velocityHash;
    float velocity;
    public float acceleration = 0.1f;

    void Awake()
    {
        animator = GetComponent<Animator>();
        playerController = GetComponentInParent<PlayerController>();
    }

    void Start()
    {
        velocityHash = Animator.StringToHash("Velocity");
    }

    void Update()
    {
        MoveAnimations();

    }

    private void MoveAnimations()
    {
        //TODO SABIT SAYIYLA ISLEM VAR DEGISTIRMEYI UNUTMA!!!

        if (playerController.isMoving == true && velocity <= 1f)
        {
            velocity = playerController.moveSpeed / PlayerController.maxSpeed;
        }

        if(playerController.isMoving == false && velocity >= 0f)
        {
            velocity = 0f;
        }

        animator.SetFloat(velocityHash, velocity);
    }
}

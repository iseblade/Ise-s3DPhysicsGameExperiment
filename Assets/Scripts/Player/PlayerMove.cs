using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    //[SerializeField]
    //private Object camera;

    [SerializeField]
    private Animator animator;
    [SerializeField]
    private float jumpFoce;
    [SerializeField]
    private float rollDuration;
    [SerializeField]
    private float rollSpeed;
    [SerializeField]
    private float deadZone;

    private Vector3 moving;
    private Vector3 lastInput;
    private CharacterController characterController;
    private DateTime rollStartTime;
    private bool isNotRolling;
    private int OrientationSwitch;

    // Start is called before the first frame update
    void Start()
    {
        OrientationSwitch = 0;
        isNotRolling = true;
        moving = Vector3.zero;
        lastInput = Vector3.zero;
        moving.y = -0.5f;
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        characterController.Move(moving * Time.deltaTime * 10);

        if (!characterController.isGrounded)
        {
            moving.y += Physics.gravity.y * Time.deltaTime;
            lastInput.y = moving.y;
        }
        else
        {
            if (isNotRolling)
            {
                animator.SetTrigger("Land");
                moving.y = -0.5f;
                UpdateMove(lastInput);
            }
        }

        if((DateTime.Now - rollStartTime).TotalSeconds > rollDuration)
        {
            isNotRolling = true;
        }
    }

    private void UpdateMove(Vector3 newInput)
    {
        moving = newInput;
    }

    public void MoveInput(Vector2 move)
    {
        if(deadZone > Math.Abs(move.x) && deadZone > Math.Abs(move.y))
        {
            lastInput = new Vector3(0, moving.y, 0);
            animator.SetFloat("Walk",0);
        }
        else
        {
            animator.SetFloat("Walk",1);
            switch (OrientationSwitch)
            {
                case 0:
                    lastInput = new Vector3(move.x, moving.y, move.y);
                    break;
                case 1:
                    lastInput = new Vector3(move.y, moving.y, -move.x);
                    break;
                case 2:
                    lastInput = new Vector3(-move.x, moving.y, -move.y);
                    break;
                case 3:
                    lastInput = new Vector3(-move.y, moving.y, move.x);
                    break;
            }
            
            //Debug.Log("Movement: " + lastInput);
            //moving = new Vector3(1, moving.y, 1);
        }
    }

    public void JumpInput()
    {
        if (characterController.isGrounded && isNotRolling)
        {
            animator.ResetTrigger("Land");
            animator.SetTrigger("Jump");
            lastInput.y = jumpFoce;
        }
    }

    public void Roll()
    {
        if (characterController.isGrounded && isNotRolling)
        {
            UpdateMove(moving* rollSpeed);
            rollStartTime = DateTime.Now;
            isNotRolling = false;
        }
    }

    public void ForceMove(Vector3 moveDirection)
    {
        UpdateMove(moveDirection);
    }

    public void ChangeOrientation(int newOrientation)
    {
        OrientationSwitch = newOrientation;
    }
    
}

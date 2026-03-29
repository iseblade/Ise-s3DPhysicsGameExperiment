using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

public class PlayerInput : MonoBehaviour
{
    [SerializeField]
    private AudioSource m_AudioSource;
    [SerializeField]
    private AudioClip m_AudioClip;
    [SerializeField]
    private float throwDelay;

    private PlayerControls playerControls;
    private PlayerMove playerMove;
    private PlayerTarget playerTarget;
    private PlayerThrow playerThrow;

    private bool inputUnLock;
    private DateTime timeOfPress;
    private DateTime firstType;
    private DateTime secondType;
    private DateTime thirdType;
    private DateTime fourghtType;
    private int throwType;
    private float m_AudioPitch;


    private void Awake()
    {
        inputUnLock = true;
        throwType = 0;
        m_AudioPitch = Random.Range(0.5f, 1.5f);
        playerControls = new PlayerControls();
        playerMove = GetComponent<PlayerMove>();
        playerTarget = GetComponentInChildren<PlayerTarget>();
        playerThrow = GetComponentInChildren<PlayerThrow>();

        playerControls.Gameplay.move.performed += ctx => playerMove.MoveInput(ctx.ReadValue<Vector2>());
        //playerControls.Gameplay.move.performed += ctx => playerMove.MoveInput(Vector2.one);
        playerControls.Gameplay.move.canceled += ctx => playerMove.MoveInput(Vector2.zero);

        playerControls.Gameplay.jump.performed += ctx => playerMove.JumpInput();

        playerControls.Gameplay.roll.performed += ctx => playerMove.Roll();

        playerControls.Gameplay.target.performed += ctx => playerTarget.PlayerDirection(ctx.ReadValue<Vector2>());

        playerControls.Gameplay.standardthrow.started += ctx => ThrowButtonPress(1);
        playerControls.Gameplay.standardthrow.canceled += ctx => ThrowRelease(1);

        playerControls.Gameplay.highthrow.started += ctx => ThrowButtonPress(2);
        playerControls.Gameplay.highthrow.canceled += ctx => ThrowRelease(2);

        playerControls.Gameplay.shortthrow.started += ctx => ThrowButtonPress(3);
        playerControls.Gameplay.shortthrow.canceled += ctx => ThrowRelease(3);

        playerControls.Gameplay.drop.started += ctx => ThrowButtonPress(4);
        playerControls.Gameplay.drop.canceled += ctx => ThrowRelease(4);
    }

    private void ThrowButtonPress(int type)
    {
        if (inputUnLock)
        {
            m_AudioSource.pitch = m_AudioPitch;
            m_AudioSource.PlayOneShot(m_AudioClip);
            m_AudioPitch = Random.Range(0.5f, 1.5f);
            inputUnLock = false;
            timeOfPress = DateTime.Now;
            throwType = type;
        }
    }

    private void ThrowRelease(int type)
    {
        if(!inputUnLock && throwType == type)
        {
            switch (throwType)
            {
                case 1:
                    if ((DateTime.Now - firstType).TotalSeconds > throwDelay)
                    {
                        firstType = DateTime.Now;
                        playerThrow.ThrowExplosiv(new Vector3(0, 5f, 15f));
                    }
                    break;
                case 2:
                    if ((DateTime.Now - secondType).TotalSeconds > throwDelay)
                    {
                        secondType = DateTime.Now;
                        playerThrow.ThrowExplosiv(new Vector3(0, 10f, 5f));
                    }
                    break;
                case 3:
                    if ((DateTime.Now - thirdType).TotalSeconds > throwDelay)
                    {
                        thirdType = DateTime.Now;
                        playerThrow.ThrowExplosiv(new Vector3(0, 1f, 20f));
                    }
                    break;
                case 4:
                    if ((DateTime.Now - fourghtType).TotalSeconds > throwDelay)
                    {
                        fourghtType = DateTime.Now;
                        playerThrow.ThrowExplosiv(new Vector3(-3.13f, -0.2f, 0f));
                    }
                    break;
            }

            

            inputUnLock = true;
            throwType = 0;
        }
    }

    private void OnEnable()
    {
        playerControls.Gameplay.Enable();
    }

    private void OnDisable()
    {
        playerControls.Gameplay.Disable();
    }
}

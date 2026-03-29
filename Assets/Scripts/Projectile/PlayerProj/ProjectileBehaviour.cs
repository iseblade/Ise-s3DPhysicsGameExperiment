using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileBehaviour : MonoBehaviour
{
    [SerializeField]
    private AudioSource audioSource;

    private float pitch;
    private Vector3 throwDirection;
    private Rigidbody rb;

    void Awake()
    {
        pitch = Random.Range(0.5f, 1f);
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
    }

    public void SetProjectileSpeed(Vector3 throwDirection)
    {
        rb.velocity = transform.TransformDirection(throwDirection);
        audioSource.pitch = pitch;
        audioSource.Play();
    }

    public void GravityOff()
    {
        rb.useGravity = false;
    }
}

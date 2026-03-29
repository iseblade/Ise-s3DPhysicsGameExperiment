using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjMovement : MonoBehaviour
{
    [SerializeField]
    private float forwardSpeed;
    [SerializeField]
    private float verticalSpeed;
    [SerializeField]
    private bool hasGravity;

    private Rigidbody rb;

    // Start is called before the first frame update
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (hasGravity)
        {
            rb.useGravity = true;
        }
        rb.velocity = transform.TransformDirection(0, verticalSpeed, forwardSpeed);
        //rb.angularVelocity = new Vector3( 0, verticalSpeed, forwardSpeed);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

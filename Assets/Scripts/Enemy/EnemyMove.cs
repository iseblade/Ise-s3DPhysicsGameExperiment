using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : MonoBehaviour
{
    [SerializeField]
    private NavMeshAgent agent;
    [SerializeField]
    private Transform player;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        Debug.Log(other.transform.tag);
    }

    public void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }

    public void ForceMove(Vector3 forceMove)
    {
        gameObject.GetComponent<Rigidbody>().velocity = forceMove * Time.deltaTime * 10;
        gameObject.GetComponent<Rigidbody>().angularVelocity = forceMove * Time.deltaTime * 10;
    }
}

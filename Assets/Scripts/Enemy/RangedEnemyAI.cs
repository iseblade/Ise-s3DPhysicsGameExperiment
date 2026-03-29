using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class RangedEnemyAI : MonoBehaviour
{
    [SerializeField]
    private NavMeshAgent agent;
    [SerializeField]
    private Transform player;
    [SerializeField]
    private LayerMask isPlayer;
    [SerializeField]
    private LayerMask isGround;

    [SerializeField]
    private float attackCooldown;
    private bool hasAttacked;

    [SerializeField]
    private GameObject projectile;
    [SerializeField]
    private float agroRange;
    [SerializeField]
    private float attackRange;
    private bool enemyInAgroedRange;
    private bool enemyInAttackRange;


    // Start is called before the first frame update
    void Awake()
    {
        hasAttacked = false;
        enemyInAgroedRange = false;
        enemyInAttackRange = false;
    }

    // Update is called once per frame
    void Update()
    {
        enemyInAgroedRange = Physics.CheckSphere(transform.position, agroRange, isPlayer);
        enemyInAttackRange = Physics.CheckSphere(transform.position, attackRange, isPlayer);

        if (enemyInAttackRange)
        {
            Shoot();
        }
        else if (enemyInAgroedRange)
        {
            ChasePlayer();
        }
    }

    private void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }

    private void Shoot()
    {
        agent.SetDestination(transform.position);

        transform.LookAt(player);

        if (!hasAttacked)
        {
            Instantiate(projectile, new Vector3(transform.position.x,transform.position.y,transform.position.z + transform.localScale.z/2), transform.rotation);
            hasAttacked = true;
            Invoke(nameof(ShootReset), attackCooldown);
        }
    }

    private void ShootReset()
    {
        hasAttacked = false;
    }
    public void ForceMove(Vector3 forceMove)
    {
        gameObject.GetComponent<Rigidbody>().velocity = forceMove * Time.deltaTime * 10;
        gameObject.GetComponent<Rigidbody>().angularVelocity = forceMove * Time.deltaTime * 10;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, agroRange);
    }
}

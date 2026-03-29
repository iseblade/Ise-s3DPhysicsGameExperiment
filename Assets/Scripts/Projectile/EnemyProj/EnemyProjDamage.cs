using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjDamage : MonoBehaviour
{
    [SerializeField]
    private float damage;
    [SerializeField]
    private LayerMask isPlayer;
    [SerializeField]
    private LayerMask isTeraing;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider col)
    {
        //Debug.Log(col.gameObject);
        if (col.gameObject.layer == 8)
        {
            Destroy(gameObject);
        }
        else if (col.gameObject.layer == 6)
        {
            Destroy(gameObject);
            col.gameObject.GetComponentInParent<PlayerHealth>().TakeDamage(damage);
        }
    }

    
}

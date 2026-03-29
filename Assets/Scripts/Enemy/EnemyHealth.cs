using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField]
    private float enemyMaxHealth;
    [SerializeField]
    private GameObject dore;
    [SerializeField]
    private bool hasDore;
    [SerializeField]
    private bool hasEndScene;

    private float enemyHealth;

    // Start is called before the first frame update
    void Start()
    {
        enemyHealth = enemyMaxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(float damage)
    {
        enemyHealth -= damage;
        if(enemyHealth <= 0)
        {
            Destroy(gameObject);
            if (hasDore)
            {
                dore.GetComponent<OpenDore>().EnemyKilled();
            }
            else if (hasEndScene)
            {
                dore.GetComponent<ResetLevel>().EnemyKilled();
            }
        }
    }
}

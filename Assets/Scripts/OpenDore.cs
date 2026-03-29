using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenDore : MonoBehaviour
{
    [SerializeField]
    private int EnemyCount;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnemyKilled()
    {
        EnemyCount--;
        if(EnemyCount == 0)
        {
            Object.Destroy(gameObject);
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

public class PlayerProjectileExplosion : MonoBehaviour
{
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private GameObject visualExplosion;
    [SerializeField]
    private float explosionDamage;
    [SerializeField]
    private float explosionAOE;
    [SerializeField]
    private float explosionForce;
    [SerializeField]
    private float explosionVerticalMod;

    private float pitch;
    private bool hasNotExploalded;
    // Start is called before the first frame update
    void Start()
    {
        hasNotExploalded = true;
        pitch = Random.Range(0.5f, 1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider col)
    {
        
        if (col.gameObject.layer != 6 && hasNotExploalded && col != null)
        {
            try
            {
                hasNotExploalded = false;
                GameObject explosion = Instantiate(visualExplosion, transform.position, transform.rotation);
                explosion.GetComponent<ProjExplosionVisual>().StartExplosion(explosionAOE);
                audioSource.pitch = pitch;
                //audioSource.Play();
                pitch = Random.Range(0.5f, 1.5f);
                //GetComponent<ProjectileBehaviour>().SetProjectileSpeed(Vector3.zero);
                //GetComponent<ProjectileBehaviour>().GravityOff();
                //transform.localScale = new Vector3(explosionAOE, explosionAOE, explosionAOE);
                Collider[] hitColliders = Physics.OverlapSphere(gameObject.transform.position, explosionAOE);

                foreach (Collider hitCollider in hitColliders)
                {
                    if(hitCollider != null)
                    {
                        if (hitCollider.gameObject.layer == 7)
                        {
                            Debug.Log(hitCollider.gameObject.layer);
                            hitCollider.gameObject.GetComponent<EnemyHealth>().TakeDamage(explosionDamage);

                            Vector3 direction = hitCollider.transform.position - transform.position;
                            direction = Vector3.Normalize(direction);
                            direction.y += explosionVerticalMod;
                            if (hitCollider.tag == "RangedEnemy")
                            {
                                hitCollider.gameObject.GetComponent<RangedEnemyAI>().ForceMove(direction * explosionForce);
                            }
                        }
                        else if (hitCollider.gameObject.layer == 6 && hitCollider.gameObject.tag == "Player")
                        {
                            Vector3 direction = (hitCollider.transform.position + new Vector3(0, 0.5f, 0)) - transform.position;
                            //direction.x += 0.5f;
                            //direction.z += 0.5f;
                            //Debug.Log("Pre normalize " + direction);
                            //direction.x = direction.normalized.x;
                            //direction.y = direction.normalized.y;
                            //direction.z = direction.normalized.z;
                            direction = Vector3.Normalize(direction);
                            direction.y += explosionVerticalMod;
                            hitCollider.gameObject.GetComponent<PlayerMove>().ForceMove(direction * explosionForce);
                            Debug.Log(direction + " bomb position" + transform.position);
                        }
                    }
                    
                }

                Destroy(gameObject);
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
            
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionAOE);
    }
}

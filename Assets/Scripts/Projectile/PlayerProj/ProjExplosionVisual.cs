using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class ProjExplosionVisual : MonoBehaviour
{
    [SerializeField]
    private float explosionDuration;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private AudioClip audioClip;

    private float pitch;
    private float timer;
    // Start is called before the first frame update
    void Start()
    {
        pitch = Random.Range(0.5f, 1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > explosionDuration)
        {
            Destroy(gameObject);
        }
    }

    public void StartExplosion(float size)
    {
        timer = 0;
        //audioSource.pitch = pitch;
        //audioSource.Play();
        //pitch = Random.Range(0.5f, 1.5f);

        transform.localScale = new Vector3(size, size, size);
    }
}

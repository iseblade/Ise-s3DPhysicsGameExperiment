using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField]
    private CinemachineVirtualCamera vcam1;
    [SerializeField]
    private CinemachineVirtualCamera vcam2;
    [SerializeField]
    private GameObject player;

    [SerializeField]
    private float PlayerOrientation;
    [SerializeField]
    private int orientation;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(vcam1.Priority != 0 && other.gameObject.layer == 6)
        {
            vcam1.Priority = 0;
            vcam2.Priority = 1;
            
            player.transform.Rotate(0, PlayerOrientation, 0);

            player.GetComponent<PlayerMove>().ChangeOrientation(orientation);
            player.GetComponentInChildren<PlayerTarget>().ChangeOrientation(orientation);
        }
        
    }
}

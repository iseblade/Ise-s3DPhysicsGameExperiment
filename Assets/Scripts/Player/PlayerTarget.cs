using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerTarget : MonoBehaviour
{
    [SerializeField]
    private float deadZone;

    float orientation;
    Quaternion rotation;
    private int OrientationSwitch;
    // Start is called before the first frame update
    void Start()
    {
        orientation = 0;
        OrientationSwitch = 0;
    }

    // Update is called once per frame
    void Update()
    {
        rotation = Quaternion.Euler(0, orientation, 0);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 10f);
    }

    public void PlayerDirection(Vector2 direction)
    {
        if (deadZone < Math.Abs(direction.x) || deadZone < Math.Abs(direction.y))
        {
            switch (OrientationSwitch)
            {
                case 0:
                    orientation = Vector2.SignedAngle(direction, new Vector2(0, 1));
                    break;
                case 1:
                    orientation = Vector2.SignedAngle(direction, new Vector2(0, 1)) + 90;
                    break;
                case 2:
                    orientation = Vector2.SignedAngle(direction, new Vector2(0, 1)) + 180;
                    break;
                case 3:
                    orientation = Vector2.SignedAngle(direction, new Vector2(0, 1)) - 90;
                    break;
            }
        }
    }

    public void ChangeOrientation(int newOrientation)
    {
        OrientationSwitch = newOrientation;
    }
}

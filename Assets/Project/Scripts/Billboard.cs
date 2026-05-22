using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Billboard : MonoBehaviour
{
    void LateUpdate()
    {
        Transform cam = Camera.main.transform;

        transform.LookAt(cam);
        transform.Rotate(0,180,0);
    }
}

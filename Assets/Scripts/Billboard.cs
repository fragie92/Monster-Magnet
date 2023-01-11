using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] Transform _cam;

    void LateUpdate()
    {
        transform.LookAt(transform.position + _cam.forward);
    }
}

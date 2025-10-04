using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinPropellerX : MonoBehaviour
{
    public float rotateSpeed;

    // Update is called once per frame
    void Update()
    {
        // Rotate the propeller around the Z-axis
        transform.Rotate(Vector3.forward * rotateSpeed * Time.deltaTime);
    }
}

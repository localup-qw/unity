using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class more : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float Acceleration;

    private void Start()
    {
        rb.AddForce(Vector3.up * Acceleration, ForceMode.Acceleration);


    }

}

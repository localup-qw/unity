using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class moremo : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float  VelocityChange;

    private void Start()
    {
        rb.AddForce(Vector3.up * VelocityChange, ForceMode.VelocityChange);


    }

}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class and : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float impulse;

    private void Start()
    {
        rb.AddForce(Vector3.up * impulse, ForceMode.Impulse);


    }

}


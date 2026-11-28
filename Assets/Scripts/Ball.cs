using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float force;

    private bool active = false;

    private void Start()
    {
        active = false;
    }

    private void Update()
    {
        rb.AddForce(Vector3.left * force, ForceMode.Force);

        if (active == true)
        {
            rb.AddForce(Vector3.up * force, ForceMode.Force);
        }
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.name == "red")
        {
            active = true;
            print("+");


        }

    }
}


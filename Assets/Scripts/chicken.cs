using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class chicken : MonoBehaviour
{
    [SerializeField] private GameObject red;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float impulse;
    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.name == "red")
        {
            rb.AddForce(Vector3.up * impulse, ForceMode.Impulse);
            


        }
 
        }
    }


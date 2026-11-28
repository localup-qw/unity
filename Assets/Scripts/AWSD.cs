using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor.Timeline.Actions;
using UnityEngine;

public class AWSD : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    private Vector3 moveInput;

    private bool activeMove;
    


    // Update is called once per frame
    private void Update()
    {
        
    }
    private void FixedUpdate()
    {
        
        {
            float x = Input.GetAxis("Horizontal");
            float z = Input.GetAxis("Vertical");
            moveInput = new Vector3(x, 0F, z).normalized;
            rb.AddForce(moveInput * 20, ForceMode.Force);
                
            
        }


    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("start"))
        {
            print("Старт");
        }
        if(other.CompareTag("finish"))
        {
            print("Финиш");
        }
        
            
    }
    
    }






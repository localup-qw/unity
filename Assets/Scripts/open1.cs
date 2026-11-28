using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class open1 : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            animator.SetBool("Booll", true);
        }


    }



}

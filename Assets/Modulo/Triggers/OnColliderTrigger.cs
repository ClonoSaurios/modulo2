using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnColliderTrigger : MonoBehaviour
{
    [SerializeField]
    string colliderTag;

    [SerializeField]
    Modulo onTriggerCollider;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(colliderTag))
        {
            onTriggerCollider.Execute();
        }
    }
}

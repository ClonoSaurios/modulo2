using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodyOnCollisionEnterWithMagnitude : MonoBehaviour
{
    [SerializeField]
    FloatReference magnitude;

    [SerializeField]
    Modulo moduloToExecute;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude > magnitude.GetFloatValue())
        {
            moduloToExecute.Execute();
        }
    }
}

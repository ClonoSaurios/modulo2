using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodyAddVectorForce : RigidbodyBase
{
    [SerializeField]
    Vector3Reference forceVectorAdded;

    public override void Execute()
    {
        base.Execute();
        AddRigidodyForce();
    }

    void AddRigidodyForce()
    {
        rbdyToModify.AddForce(forceVectorAdded.GetVector3Value());
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodyAddForce : RigidbodyBase
{
    [SerializeField]
    FloatReference forceAdded;

    public override void Execute()
    {
        base.Execute();
        AddRigidodyForce();
    }

    void AddRigidodyForce()
    {
        rbdyToModify.AddForce(rbdyToModify.transform.forward * forceAdded.GetFloatValue());
    }
}

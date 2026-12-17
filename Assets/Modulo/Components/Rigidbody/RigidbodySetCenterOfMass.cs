using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodySetCenterOfMass : RigidbodyBase
{
    [SerializeField]
    Vector3Reference newCenterOfMass;
    public override void Execute()
    {
        base.Execute();
        rbdyToModify.centerOfMass = newCenterOfMass.GetVector3Value();
    }
}

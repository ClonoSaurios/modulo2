using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodySetVelocity : RigidbodyBase
{
    [SerializeField]
    Vector3Reference speed;
    public override void Execute()
    {
        base.Execute();
        rbdyToModify.linearVelocity = speed.GetVector3Value();
    }
}

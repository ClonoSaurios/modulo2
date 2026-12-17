using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodySetRotation : RigidbodyBase
{
    [SerializeField]
    bool rotation;
    public override void Execute()
    {
        base.Execute();
        rbdyToModify.freezeRotation = rotation;
    }
   
}

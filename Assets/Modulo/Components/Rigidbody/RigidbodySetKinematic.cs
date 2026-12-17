using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigidbodySetKinematic : RigidbodyBase
{
    [SerializeField]
    bool kinematic;

    public override void Execute()
    {
        base.Execute();
        rbdyToModify.isKinematic = kinematic;   
    }
}

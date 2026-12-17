using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformRotate : TransformBase
{
    [SerializeField]
    Vector3Reference rotatingVector;

    public override void Execute()
    {
        base.Execute();
        trToModify.GetTransformValue().Rotate(rotatingVector.GetVector3Value());
    }

}

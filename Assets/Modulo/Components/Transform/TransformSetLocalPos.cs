using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformSetLocalPos : TransformBase
{
    [SerializeField]
    Vector3Reference pos;

    public override void Execute()
    {
        base.Execute();
        trToModify.GetTransformValue().localPosition = pos.GetVector3Value();
    }
}

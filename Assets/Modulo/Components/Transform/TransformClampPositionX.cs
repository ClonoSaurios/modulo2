using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformClampPositionX : TransformBase
{
    [SerializeField]
    TransformReference[] trPoints = new TransformReference[2];

    public override void Execute()
    {
        base.Execute();

        Vector3 pos = trToModify.GetTransformValue().position;
        pos = new Vector3(Mathf.Clamp(pos.x, trPoints[0].GetTransformValue().position.x, trPoints[1].GetTransformValue().position.x), pos.y, pos.z);

        trToModify.GetTransformValue().position = pos;
    }
}

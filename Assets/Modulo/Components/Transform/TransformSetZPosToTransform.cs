using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformSetZPosToTransform : TransformBase
{
    [SerializeField]
    TransformReference trToCopy;

    [SerializeField]
    FloatReference zOffset;

    public override void Execute()
    {
        base.Execute();
        Vector3 newPos = new Vector3(trToModify.GetTransformValue().position.x, trToModify.GetTransformValue().position.y, trToCopy.GetTransformValue().position.z - zOffset.GetFloatValue());
        trToModify.GetTransformValue().position = newPos;
    }


}

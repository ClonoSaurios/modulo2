using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformSetPositionToTransform : TransformBase
{
    [SerializeField]
    TransformReference trToCopyPositionFrom;

    public override void Execute()
    {
        base.Execute();
        trToModify.GetTransformValue().position = trToCopyPositionFrom.GetTransformValue().position;
    }

}

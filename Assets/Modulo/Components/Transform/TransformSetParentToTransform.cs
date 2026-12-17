using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformSetParentToTransform : TransformBase
{
    [SerializeField]
    TransformReference trToParentTo;

    public override void Execute()
    {
        base.Execute();
        trToModify.GetTransformValue().SetParent(trToParentTo.GetTransformValue());

    }
    
}

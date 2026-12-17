using UnityEngine;

public class TransformSetRotationToTransform : TransformBase
{
    [SerializeField]
    TransformReference trToCopyRotationTo;

    public override void Execute()
    {
        base.Execute();
        trToModify.GetTransformValue().rotation = trToCopyRotationTo.GetTransformValue().rotation;
    }
}

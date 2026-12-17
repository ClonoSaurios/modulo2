using UnityEngine;

public class TransformSetPosition : TransformBase
{
    [SerializeField]
    Vector3Reference posVector;

    public override void Execute()
    {
        base.Execute();
        trToModify.GetTransformValue().position = posVector.GetVector3Value();
    }

}
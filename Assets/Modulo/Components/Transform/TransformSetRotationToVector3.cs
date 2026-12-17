
using UnityEngine;

public class TransformSetRotationToVector3 : TransformBase
{
    [SerializeField]
    Vector3Reference rotationVector;

    public override void Execute()
    {
        base.Execute();
        trToModify.GetTransformValue().localRotation = Quaternion.Euler(rotationVector.GetVector3Value());
    }
}

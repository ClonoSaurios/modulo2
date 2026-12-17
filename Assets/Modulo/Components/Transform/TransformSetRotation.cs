
using UnityEngine;

public class TransformSetRotation : TransformBase
{
    [SerializeField]
    Vector3 rotationVector;

    public override void Execute()
    {
        base.Execute();
        trToModify.GetTransformValue().localRotation = Quaternion.Euler(rotationVector);
    }
}

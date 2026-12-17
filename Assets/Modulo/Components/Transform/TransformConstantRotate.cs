using UnityEngine;

public class TransformConstantRotate : TransformBase
{
    [SerializeField]
    Vector3Reference rotatingVector;

    public override void Execute()
    {
        base.Execute();
        trToModify.GetTransformValue().Rotate(rotatingVector.GetVector3Value() * Time.deltaTime);
    }

}

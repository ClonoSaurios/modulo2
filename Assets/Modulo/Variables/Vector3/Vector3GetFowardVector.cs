using UnityEngine;

public class Vector3GetFowardVector : Vector3Component
{
    [SerializeField]
    TransformReference trReference;

    [SerializeField]
    FloatReference multiplier;
    public override void Execute()
    {
        base.Execute();
        Vector3 newVector = GetFowardVector();
        AssignVector3(newVector);
    }

    Vector3 GetFowardVector()
    {
        Vector3 foward = trReference.GetTransformValue().forward;
        foward = foward * multiplier.GetFloatValue();

        return trReference.GetTransformValue().position + foward;

    }
}

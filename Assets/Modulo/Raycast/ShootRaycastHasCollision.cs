using UnityEngine;

public class ShootRaycastHasCollision : Modulo
{
    [SerializeField]
    Modulo[] onHasCollision;

    [SerializeField]
    Modulo[] onNotHasCollision;

    [SerializeField]
    FloatReference distanceRef;

    [SerializeField]
    TransformReference rayOriginTR;

    public override void Execute()
    {
        base.Execute();
        ShootRay();
    }

    void ShootRay()
    {
        Ray ray = new Ray(rayOriginTR.GetTransformValue().position, rayOriginTR.GetTransformValue().forward);

        if (Physics.Raycast(ray, out RaycastHit hitActual, distanceRef.GetFloatValue()))
        {
            ExecuteModules(onHasCollision);
        }
        else
        {
            ExecuteModules(onNotHasCollision);
        }
    }

    void ExecuteModules(Modulo[] actualModulos)
    {
        foreach (Modulo actualModulo in actualModulos)
        {
            actualModulo.Execute();
        }
    }
}

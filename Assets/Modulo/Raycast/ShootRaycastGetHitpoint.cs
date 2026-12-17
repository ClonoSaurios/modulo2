using UnityEngine;

public class ShootRaycastGetHitpoint : Modulo
{
    [SerializeField]
    FloatReference distanceRayFloat;

    [SerializeField]
    TransformReference rayOriginTR;

    [SerializeField]
    Vector3Reference hitVector3;


    public override void Execute()
    {
        base.Execute();
        ShootRayCast();
    }

    void ShootRayCast()
    {
        Ray ray = new Ray(rayOriginTR.GetTransformValue().position, rayOriginTR.GetTransformValue().forward);

        if (Physics.Raycast(ray, out RaycastHit hitActual, distanceRayFloat.GetFloatValue()))
        {
            Debug.Log(hitActual.point);
            hitVector3.WriteVector3Value(hitActual.point);
        }

    }

}

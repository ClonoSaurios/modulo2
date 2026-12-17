using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootRaycastGetHitPointAlways : Modulo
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
            hitVector3.WriteVector3Value(hitActual.point);
        }
        else
        {
            hitVector3.WriteVector3Value(rayOriginTR.GetTransformValue().position + (rayOriginTR.GetTransformValue().forward * distanceRayFloat.GetFloatValue()));
        }

    }
}

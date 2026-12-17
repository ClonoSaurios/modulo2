using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootRaycastTriggerHitteable : Modulo
{
    [SerializeField]
    HiteablesMaterialListSO hitteablesMaterialList;

    [SerializeField]
    FloatReference distanceRayFloat;

    public TransformReference rayOriginTR;


    public override void Execute()
    {
        base.Execute();
        ShootRay();

    }

    void ShootRay()
    {
        Ray ray = new Ray(rayOriginTR.GetTransformValue().position, rayOriginTR.GetTransformValue().forward);

        if (Physics.Raycast(ray, out RaycastHit hit, distanceRayFloat.GetFloatValue()))
        {
            Debug.Log(hit.collider.sharedMaterial);
            hitteablesMaterialList.CheckIfHitted(hit.collider.sharedMaterial, hit.point);
        }
    }

    public override string ToString()
    {
        return "ShootRaycastTriggerHitteable";
    }
}

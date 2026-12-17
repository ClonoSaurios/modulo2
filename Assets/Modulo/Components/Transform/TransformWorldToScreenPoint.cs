using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformWorldToScreenPoint : TransformBase
{
    [SerializeField]
    Vector3Reference screenPointVector3;

    [SerializeField]
    Camera cam;

    public override void Execute()
    {
        base.Execute();

        screenPointVector3.WriteVector3Value(cam.WorldToScreenPoint(trToModify.GetTransformValue().position));
    }
}

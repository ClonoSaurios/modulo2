using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vector3StoreTransformRotation: Modulo
{
    [SerializeField]
    TransformReference trToCopyRotation;

    [SerializeField]
    Vector3Reference vector3Reference;
    public override void Execute()
    {
        base.Execute();
        vector3Reference.WriteVector3Value(trToCopyRotation.GetTransformValue().rotation.eulerAngles);
    }
}

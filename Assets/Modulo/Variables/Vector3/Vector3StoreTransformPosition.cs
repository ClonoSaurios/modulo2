using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vector3StoreTransformPosition : Modulo
{
    [SerializeField]
    TransformReference trToCopyPosition;

    [SerializeField]
    Vector3Reference vector3Reference;
    public override void Execute()
    {
        base.Execute();
        vector3Reference.WriteVector3Value(trToCopyPosition.GetTransformValue().position);
    }
}

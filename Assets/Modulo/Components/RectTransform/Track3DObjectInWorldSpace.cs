using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Track3DObjectInWorldSpace : Modulo
{
    [SerializeField]
    TransformReference targetReference;                 // 3D object to track

    [SerializeField]
    RectTransform uiElement;           // Image RectTransform

    [SerializeField]
    Canvas canvas;

    public override void Execute()
    {
        base.Execute();
        Track3DObject();
    }


    void Track3DObject()
    {
        Transform target = targetReference.GetTransformValue();

        Vector3 worldPos = target.position + Vector3.up * 0.5f;
        Vector3 localPos = canvas.transform.InverseTransformPoint(worldPos);

        uiElement.localPosition = localPos;
    }
}

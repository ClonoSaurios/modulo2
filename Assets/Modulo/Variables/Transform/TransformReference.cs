
using System;
using UnityEngine;

[System.Serializable]
struct TransformComponentStruct
{

    public bool useComponent;
    public TransformComponent transformComponent;
}

[System.Serializable]
public class TransformReference
{
    [SerializeField]
    TransformComponentStruct TransformComponentStruct;

    [SerializeField]
    Transform transformValue;


    public Transform GetTransformValue()
    {
        if (TransformComponentStruct.useComponent)
        {
            return TransformComponentStruct.transformComponent.GetTransformVariable();
        }
        else
        {
            return transformValue;
        }

    }

    public void SetTransformValue(Transform newTr)
    {
        if (TransformComponentStruct.useComponent)
        {
            TransformComponentStruct.transformComponent.SetTransformVariable(newTr);
        }
        else
        {
            transformValue = newTr;
        }

    }
}
using System;
using UnityEngine;

[System.Serializable]
struct Vector2ComponentStruct
{

    public bool useComponent;
    public Vector2Component vector2Component;
}

[System.Serializable]
public class Vector2Reference
{
    [SerializeField]
    Vector2ComponentStruct Vector2ComponentStruct;

    [SerializeField]
    Vector2 vector2Value;


    public Vector2 GetVector2Value()
    {
        if (Vector2ComponentStruct.useComponent)
        {
            return Vector2ComponentStruct.vector2Component.GetVectorVariable();
        }
        else
        {
            return vector2Value;
        }

    }

    public void WriteVector2Value(Vector2 newVector2)
    {
        if (Vector2ComponentStruct.useComponent)
        {
            Vector2ComponentStruct.vector2Component.AssignVector2(newVector2);
        }
        else
        {
            vector2Value = newVector2;
        }
    }
}

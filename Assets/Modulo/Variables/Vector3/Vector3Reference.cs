using System;
using UnityEngine;

[System.Serializable]
struct Vector3ComponentStruct
{

    public bool useComponent;
    public Vector3Component vector3Component;
}

[System.Serializable]
public class Vector3Reference
{
    [SerializeField]
    Vector3ComponentStruct Vector3ComponentStruct;

    [SerializeField]
    Vector3 vector3Value;


    public Vector3 GetVector3Value()
    {
        if (Vector3ComponentStruct.useComponent)
        {
            return Vector3ComponentStruct.vector3Component.GetVectorVariable();
        }
        else
        {
            return vector3Value;
        }

    }

    public void WriteVector3Value(Vector3 newVector3)
    {
        if (Vector3ComponentStruct.useComponent)
        {
            Vector3ComponentStruct.vector3Component.AssignVector3(newVector3);
        }
        else
        {
            vector3Value = newVector3;
        }
    }
}
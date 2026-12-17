using System;
using UnityEngine;

[System.Serializable]
struct RigidbodyComponentStruct
{

    public bool useComponent;
    public RigidbodyComponent rigidbodyComponent;
}

[System.Serializable]
public class RigidbodyReference
{
    [SerializeField]
    RigidbodyComponentStruct rigidbodyComponentStruct;

    [SerializeField]
    Rigidbody rigidbodyValue;


    public Rigidbody GetRigidbodyValue()
    {
        if (rigidbodyComponentStruct.useComponent)
        {
            return rigidbodyComponentStruct.rigidbodyComponent.GetRigidbodyValue();
        }
        else
        {
            return rigidbodyValue;
        }
    }

    public void WriteRigidbodyValue(Rigidbody newRigidbody)
    {
        if (rigidbodyComponentStruct.useComponent)
        {
            rigidbodyComponentStruct.rigidbodyComponent.AssignRigidbody(newRigidbody);
        }
        else
        {
            rigidbodyValue = newRigidbody;
        }
    }
}

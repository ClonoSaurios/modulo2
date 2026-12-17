using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
class FloatReferenceResetter
{
    [SerializeField]
    FloatReference floatReference;

    float defaultValue;

    public void InitFloat()
    {
        defaultValue = floatReference.GetFloatValue();
    }

    public void ResetFloat()
    {
        floatReference.WriteFloatValue(defaultValue);
    }
}

public class FloatResetMultipleFloatReferences : Modulo
{
    [SerializeField]
    FloatReferenceResetter[] floatResetter;
}

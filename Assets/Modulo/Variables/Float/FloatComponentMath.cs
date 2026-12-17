
using UnityEngine;
using System;

[System.Serializable]
class FloatMathOperation
{
    private enum OpType { Multiply, Add, Subtract, Divide, ClampMin, ClampMax};

    [SerializeField]
    private OpType actualOperation;

    [SerializeField]
    FloatReference yReference;

    public float GetOperatedFloat(float x)
    {
        float y = yReference.GetFloatValue();

        switch(actualOperation)
        {
            case OpType.Multiply:
                x =  x*y;
                break;
            case OpType.Add:
                x = x + y;
                break;
            case OpType.Subtract:
                x = x - y;
                break;
            case OpType.Divide:
                x = x / y;
                break;
            case OpType.ClampMin:
                x = Mathf.Clamp(x, y, x);
                break;
            case OpType.ClampMax:
                x = Mathf.Clamp(x, x, y);
                break;
        }

        return x;
    }
}

public class FloatComponentMath : FloatComponent
{
    [SerializeField]
    FloatMathOperation[] floatOperationList;

    public override float GetFloatVariable()
    {
        
        float actualFloat = base.GetFloatVariable();

        foreach (FloatMathOperation actualFloatOperation in floatOperationList)
        {
            actualFloat = actualFloatOperation.GetOperatedFloat(actualFloat);
        }
        return actualFloat;
    }

}

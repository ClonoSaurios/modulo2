
using UnityEngine;
using System;

[System.Serializable]
class IntMathOperation
{
    private enum OpType { Multiply, Add, Subtract, Divide, ClampMin, ClampMax };

    [SerializeField]
    private OpType actualOperation;

    [SerializeField]
    IntReference yReference;

    public int GetOperatedInt(int x)
    {
        int y = yReference.GetIntValue();

        switch (actualOperation)
        {
            case OpType.Multiply:
                x = x * y;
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

public class IntComponentMath : IntComponent
{
    [SerializeField]
    IntMathOperation[] intOperationList;

    public override int GetIntVariable()
    {

        int actualInt = base.GetIntVariable();

        foreach (IntMathOperation actualIntOperation in intOperationList)
        {
            actualInt = actualIntOperation.GetOperatedInt(actualInt);
        }
        return actualInt;
    }

    public override void Execute()
    {
        base.Execute();
        AssignInt(GetIntVariable());
        
    }

}

using UnityEngine;
using System;

[System.Serializable]
class Vector3Operation
{
    private enum OpType { Multiply, Add, Subtract, Divide, ClampMin, ClampMax };

    [SerializeField]
    private OpType actualOperation;

    [SerializeField]
    Vector3Reference yReference;

    public Vector3 GetOperatedVector(Vector3 x)
    {
        Vector3 y = yReference.GetVector3Value();

        switch (actualOperation)
        {
            case OpType.Add:
                x = x + y;
                break;
            case OpType.Subtract:
                x = x - y;
                break;
        }
        return x;
    }
}

public class Vector3ComponentOperation : Vector3Component
{
    [SerializeField]
    Vector3Operation[] vector3OperationList;

    public override Vector3 GetVectorVariable()
    {

        Vector3 actualVector3 = base.GetVectorVariable();

        foreach (Vector3Operation actualVectortOperation in vector3OperationList)
        {
            actualVector3 = actualVectortOperation.GetOperatedVector(actualVector3);
        }
        return actualVector3;
    }

}
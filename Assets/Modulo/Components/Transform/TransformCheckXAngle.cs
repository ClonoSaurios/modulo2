using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformCheckXAngle : TransformBase
{
    [SerializeField]
    FloatReference xAngleToCheck;

    [SerializeField]
    FloatReference threshold;

    [SerializeField]
    ModuloEvent onIsInAngle;

    [SerializeField]
    ModuloEvent onIsNotInAngle;

    private void Awake()
    {
        onIsInAngle.InitializeEvent();
        onIsNotInAngle.InitializeEvent();
    }

    public override void Execute()
    {
        base.Execute();

        Vector3 currentRot = trToModify.GetTransformValue().rotation.eulerAngles;
        Vector3 rotToCompareTo = new Vector3(xAngleToCheck.GetFloatValue(), currentRot.y, currentRot.z);


        float margin = threshold.GetFloatValue();

        if (margin != 0)
        {
            margin = margin / 2; //para evitar divisiones por cero (explota todo)
        }

        //chequeamos si está en rangos

        if (currentRot.x >= rotToCompareTo.x - margin && currentRot.x <= rotToCompareTo.x + margin)
        {
            onIsInAngle.CallModuloEvent();
            
        }
        else
        {
            onIsNotInAngle.CallModuloEvent();
        }

    }
}

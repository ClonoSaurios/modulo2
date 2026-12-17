using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformCheckDistanceToPoint : TransformBase
{
    [SerializeField]
    Vector3Reference pointToMeasure;

    [SerializeField]
    FloatReference distanceThreshold;

    [SerializeField]
    ModuloEvent OnIsAtDistance;

    [SerializeField]
    ModuloEvent OnIsNotAtDistance;

    private void Awake()
    {
        OnIsAtDistance.InitializeEvent();
        OnIsNotAtDistance.InitializeEvent();
    }

    public override void Execute()
    {
        base.Execute();

        Vector3 point = pointToMeasure.GetVector3Value();
        Vector3 currentTrPosition = trToModify.GetTransformValue().position;

        if (Vector3.Distance(currentTrPosition, point) > distanceThreshold.GetFloatValue())
        {
            OnIsAtDistance.CallModuloEvent();
        }
        else
        {
            OnIsNotAtDistance.CallModuloEvent();
        }
    }
}

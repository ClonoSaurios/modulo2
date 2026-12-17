using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformSetRotationToTransformTime : TransformBase
{
    [SerializeField]
    TransformReference transformToRotateTo;

    [SerializeField]
    FloatReference speed;

    [SerializeField]
    ModuloEvent onReachedTarget;

    private void Awake()
    {
        onReachedTarget.InitializeEvent();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    public override void Execute()
    {
        base.Execute();
        StartCoroutine(TransformRotate());
    }

    IEnumerator TransformRotate()
    {
        float actualSpeed = speed.GetFloatValue();
        Transform targetTR = transformToRotateTo.GetTransformValue();
        Transform selfTR = trToModify.GetTransformValue();

        while (Quaternion.Angle(targetTR.rotation, selfTR.rotation) > 0.05f)
        {
            selfTR.rotation = Quaternion.Lerp(selfTR.rotation, targetTR.rotation, actualSpeed * Time.deltaTime);
            yield return null;
        }

        onReachedTarget.CallModuloEvent();
    }
}

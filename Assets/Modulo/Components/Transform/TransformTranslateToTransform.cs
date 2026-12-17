using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformTranslateToTransform : TransformBase
{
    [SerializeField]
    TransformReference transformToTranslateTo;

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
        StartCoroutine(TransformTranslate());
    }

    IEnumerator TransformTranslate()
    {
        float actualSpeed = speed.GetFloatValue();
        Transform targetTR = transformToTranslateTo.GetTransformValue();
        Transform selfTR = trToModify.GetTransformValue();

        while (Vector3.Distance(selfTR.position, targetTR.position) > 0.05f)
        {
            selfTR.position = Vector3.Lerp(selfTR.position, targetTR.position, actualSpeed * Time.deltaTime);
            yield return null;
        }



        onReachedTarget.CallModuloEvent();
    }
}

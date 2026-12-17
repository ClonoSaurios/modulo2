
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformGraduallyMoveToTransformPosAndRotWithSpeed : Modulo
{
    [SerializeField]
    TransformReference transformToMove;

    [SerializeField]
    TransformReference transformToMoveAndRotateTo;

    [SerializeField]
    FloatReference speed;

    [SerializeField]
    ModuloEvent onReachedPosAndRot;

    private void Awake()
    {
        onReachedPosAndRot.InitializeEvent();
    }

    public override void Execute()
    {
        base.Execute();
        gameObject.SetActive(true);
        StartCoroutine(MoveToTransform(transformToMove.GetTransformValue(), transformToMoveAndRotateTo.GetTransformValue(), speed.GetFloatValue()));
    }
    IEnumerator MoveToTransform(Transform from, Transform to, float t)
    {
        Vector3 startPos = from.position;
        Quaternion startRot = from.rotation;

        float currentSpeed = t * Time.deltaTime;

        while (Vector3.Distance(from.position, to.position) > 0.03f || Quaternion.Angle(from.rotation, to.rotation) > 0.03f)
        {
            from.position = Vector3.Lerp(from.position, to.position, t);
            from.rotation = Quaternion.Slerp(from.rotation, to.rotation, t);
            yield return null;
        }

        // Snap exactly at the end to avoid tiny floating point errors
        from.position = to.position;
        from.rotation = to.rotation;

        onReachedPosAndRot.CallModuloEvent();
    }
}


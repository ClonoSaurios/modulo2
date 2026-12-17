using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformGraduallyMoveAndRotateToTransform : Modulo
{
    [SerializeField]
    TransformReference transformToMove;

    [SerializeField]
    TransformReference transformToMoveAndRotateTo;

    [SerializeField]
    FloatReference duration;

    [SerializeField]
    ModuloEvent onReachedPosAndRot;

    private void Awake()
    {
        onReachedPosAndRot.InitializeEvent();
    }

    public override void Execute()
    {
        base.Execute();
        StartCoroutine(MoveToTransform(transformToMove.GetTransformValue(), transformToMoveAndRotateTo.GetTransformValue(), duration.GetFloatValue()));
    }
    IEnumerator MoveToTransform(Transform from, Transform to, float duration)
    {
        Vector3 startPos = from.position;
        Quaternion startRot = from.rotation;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            from.position = Vector3.Lerp(startPos, to.position, t);
            from.rotation = Quaternion.Slerp(startRot, to.rotation, t);

            yield return null;
        }

        // Snap exactly at the end to avoid tiny floating point errors
        from.position = to.position;
        from.rotation = to.rotation;

        onReachedPosAndRot.CallModuloEvent();
    }
}


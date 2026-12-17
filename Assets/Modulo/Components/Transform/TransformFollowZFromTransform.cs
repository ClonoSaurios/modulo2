using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformFollowZFromTransform : TransformBase
{
    [SerializeField]
    TransformReference transformToFollow;

    [SerializeField]
    FloatReference distanceRef;

    [SerializeField]
    FloatReference speed;

    public override void Execute()
    {
        base.Execute();
        Vector3 currentPos = trToModify.GetTransformValue().position;
        Vector3 currentPosToFollow = transformToFollow.GetTransformValue().position;

        float distance = distanceRef.GetFloatValue();

        trToModify.GetTransformValue().position = new Vector3(currentPos.x, currentPos.y, Mathf.Lerp(currentPos.z,currentPosToFollow.z - distance, speed.GetFloatValue() * Time.deltaTime));
    }
}

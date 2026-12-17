using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformMoveHorizontalWithInput : TransformBase
{
    [SerializeField]
    FloatReference speed;
    public override void Execute()
    {
        base.Execute();
        MoveHorizontal();
    }

    void MoveHorizontal()
    {
        Vector3 actualPos = trToModify.GetTransformValue().position;
        Vector3 horizontal = trToModify.GetTransformValue().right;

        float x = (Input.GetAxis("Horizontal") * speed.GetFloatValue()) * Time.deltaTime;

        trToModify.GetTransformValue().position = actualPos + (horizontal * x);

    }
}

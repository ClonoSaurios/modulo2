using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformRotateWithMouseX : TransformBase
{
    [SerializeField]
    FloatReference speed;
    public override void Execute()
    {
        base.Execute();
        RotateWithMouseX();
    }

    public void RotateWithMouseX()
    {
        float mouseX = Input.GetAxis("Mouse X") * speed.GetFloatValue();

        trToModify.GetTransformValue().Rotate(new Vector3(0, mouseX * Time.deltaTime, 0));
    }
}

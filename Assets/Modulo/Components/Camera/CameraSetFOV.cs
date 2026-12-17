using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSetFOV : CameraBase
{
    [SerializeField]
    FloatReference fovReference;
    public override void Execute()
    {
        base.Execute();
        camToModify.fieldOfView = fovReference.GetFloatValue();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamSetEnabled : CameraBase
{
    [SerializeField]
    bool setEnabled;

    public override void Execute()
    {
        base.Execute();
        camToModify.enabled = setEnabled;
    }

    public void SetEnabled(bool enabled)
    {
        camToModify.enabled=enabled;
    }
}

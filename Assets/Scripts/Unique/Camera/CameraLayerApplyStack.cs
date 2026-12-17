using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
public class CameraLayerApplyStack : Modulo
{
    public CameraManager camManager;

    public List<CameraLayer> cameraLayers = new List<CameraLayer>();


    public override void Execute()
    {
        base.Execute();
        Initialize();
    }

    public virtual void Initialize()
    {
        camManager.SetCameraLayerCurrentStack(this);
    }

    public void CalculateEffects(out Vector3 position, out Quaternion rotation)
    {
        position = Vector3.zero;
        rotation = Quaternion.identity;

        foreach (CameraLayer layer in cameraLayers)
        {
            layer.ExecuteLayer();

            position += layer.GetPosOffset();
            rotation *= Quaternion.Euler(layer.GetRotOffset());
        }
    }
}

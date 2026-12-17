using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : Modulo
{
    [SerializeField] Transform camTransform;
    [SerializeField] CameraLayerApplyStack camLayerCurrentStack;

    [SerializeField] List<CameraLayerApplyStack> camLayerSecondaryEffectsList = new List<CameraLayerApplyStack>();

    Vector3 finalPosition;
    Quaternion finalRotation;

    public override void Execute()
    {
        base.Execute();

        ApplyPrimaryEffects();

        if (camLayerSecondaryEffectsList.Count > 0)
        {
            ApplySecondaryEffects();

        }

        UpdateCamera();
    }

    void ApplyPrimaryEffects()
    {
        finalPosition = Vector3.zero;
        finalRotation = Quaternion.identity;

        camLayerCurrentStack.CalculateEffects(out Vector3 pos, out Quaternion rot);

        finalPosition += pos;
        finalRotation *= rot;

    }

    void ApplySecondaryEffects()
    {
        foreach (CameraLayerApplyStack currentCamLayerSecondaryEffect in camLayerSecondaryEffectsList)
        {
            currentCamLayerSecondaryEffect.CalculateEffects(out Vector3 pos, out Quaternion rot);
            finalPosition += pos;
            finalRotation *= rot;
        }

    }

    void UpdateCamera()
    {
        camTransform.localPosition = finalPosition;
        camTransform.localRotation = finalRotation;
    }

    public void SetCameraLayerCurrentStack(CameraLayerApplyStack stack)
    {
        camLayerCurrentStack = stack;
    }
    public void AddCameraLayerSecondaryEffects(CameraLayerApplyStack stack)
    {
        camLayerSecondaryEffectsList.Add(stack);
    }

    public void RemoveCameraLayerSecondaryEffects(CameraLayerApplyStack stack)
    {
        camLayerSecondaryEffectsList.Remove(stack);
    }

}


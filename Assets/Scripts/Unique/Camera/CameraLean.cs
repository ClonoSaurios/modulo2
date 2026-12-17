using UnityEngine;

public class CameraLean : CameraLayer
{
    [SerializeField] Transform camTr;
    [SerializeField] Transform bikeVisual;
    [SerializeField] float leanMultiplier;
    [SerializeField] float maxCameraLean;

    [SerializeField] float smoothness;

    float currentLean;

    public override void ExecuteLayer()
    {
        base.ExecuteLayer();
        LeanCamera();
    }


    void LeanCamera()
    {
        // Get motorcycle lean
        float bikeLean = Mathf.DeltaAngle(0f, bikeVisual.localEulerAngles.z);

        // Calculate target lean
        float targetLean = Mathf.Clamp(bikeLean * leanMultiplier,-maxCameraLean,maxCameraLean);

        // Smooth lean
        currentLean = Mathf.Lerp(currentLean,targetLean,Time.deltaTime * smoothness);

        // Calculate rotation offset
        rotationOffset = new Vector3(0, 0, currentLean);
    }
}


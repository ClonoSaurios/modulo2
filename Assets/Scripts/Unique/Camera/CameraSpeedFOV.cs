using UnityEngine;

public class CameraSpeedFOV : Modulo
{
    [SerializeField]
    Camera cam;

    [SerializeField]
    FloatReference normalFOVRef;

    [SerializeField]
    FloatReference maxSpeedFOVRef;

    [SerializeField]
    FloatReference normalizedSpeedRef;

    [SerializeField]
    FloatReference fovSmoothnessRef;

    public override void Execute()
    {
        base.Execute();
        CamSetFov();
    }

    void CamSetFov()
    {
        float speed = normalizedSpeedRef.GetFloatValue();

        float normalFOV = normalFOVRef.GetFloatValue();
        float maxSpeedFOV = maxSpeedFOVRef.GetFloatValue();

        float fovSmoothness = fovSmoothnessRef.GetFloatValue();

        float targetFOV = Mathf.Lerp(normalFOV,maxSpeedFOV,speed);

        cam.fieldOfView = Mathf.Lerp( cam.fieldOfView, targetFOV, Time.deltaTime * fovSmoothness);


    }
}

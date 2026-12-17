using UnityEngine;

public class CameraShakeSpeed : CameraLayer
{

    [SerializeField]
    FloatReference speedRef;

    [Header("Shake Settings")]
    [SerializeField] private float maxShakePosition = 0.08f;
    [SerializeField] private float maxShakeRotation = 1.5f;
    [SerializeField] private float shakeFrequency = 15f;

    [Header("Smoothing")]
    [SerializeField] private float intensitySmoothness = 3f;

    private float shakeIntensity;
    private float noiseTime;

    [Header("Intensity Curve")]
    [SerializeField]
    private AnimationCurve shakeCurve = AnimationCurve.Linear(0, 0, 1, 1);

    public override void ExecuteLayer()
    {
        base.ExecuteLayer();
        float speed = speedRef.GetFloatValue();

        // Calculate shake intensity from normalized speed
        float targetIntensity = shakeCurve.Evaluate(speed);

        shakeIntensity = Mathf.Lerp(
            shakeIntensity,
            targetIntensity,
            Time.deltaTime * intensitySmoothness
        );

        noiseTime += Time.deltaTime * shakeFrequency;

        // Generate smooth noise
        float x = Mathf.PerlinNoise(noiseTime, 0f) * 2f - 1f;
        float y = Mathf.PerlinNoise(0f, noiseTime) * 2f - 1f;
        float z = Mathf.PerlinNoise(noiseTime, noiseTime) * 2f - 1f;

        // Calculate offsets
        positionOffset = new Vector3(x, y, z) * maxShakePosition * shakeIntensity;

        rotationOffset = new Vector3(x, y, z) * maxShakeRotation * shakeIntensity;

    }

}

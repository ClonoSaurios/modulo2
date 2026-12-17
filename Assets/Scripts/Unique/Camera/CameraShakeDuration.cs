using UnityEngine;

public class CameraShakeDuration : CameraLayer
{
    [Header("Shake Settings")]
    public float intensity = 1f;
    public FloatReference durationRef;

    [Header("Position")]
    public Vector3 positionStrength = new Vector3(0.15f, 0.15f, 0.15f);

    [Header("Rotation")]
    public Vector3 rotationStrength = new Vector3(2f, 2f, 2f);

    [Header("Noise")]
    public float shakeSpeed = 25f;

    private float shakeTimer;
    private float currentIntensity;

    bool shaking;

    public override void ExecuteLayer()
    {

        if (shaking == false)
        {
            shakeTimer = durationRef.GetFloatValue();
            currentIntensity = intensity;
            shaking = true;
        }

        if (shakeTimer <= 0)
        {
            positionOffset = Vector3.zero;
            rotationOffset = Vector3.zero;
            shaking = false;
            return;
        }

        shakeTimer -= Time.deltaTime;

        // Fade intensity as time runs out
        float fade = Mathf.Pow(Mathf.Clamp01(shakeTimer / durationRef.GetFloatValue()),2f);
        float strength = currentIntensity * fade;

        // Generate smooth random movement using Perlin noise
        float time = Time.time * shakeSpeed;

        positionOffset = new Vector3(Mathf.PerlinNoise(time, 0f) * 2f - 1f, Mathf.PerlinNoise(0f, time) * 2f - 1f, Mathf.PerlinNoise(time, time) * 2f - 1f);

        rotationOffset = new Vector3(Mathf.PerlinNoise(time + 10f, 0f) * 2f - 1f, Mathf.PerlinNoise(0f, time + 10f) * 2f - 1f,Mathf.PerlinNoise(time + 10f, time + 10f) * 2f - 1f);

        positionOffset = Vector3.Scale(positionOffset, positionStrength) * strength;
        rotationOffset = Vector3.Scale(rotationOffset, rotationStrength) * strength;
    }

}

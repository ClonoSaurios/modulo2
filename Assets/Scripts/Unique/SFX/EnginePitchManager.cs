using UnityEngine;

public class EnginePitchManager : AudioSourceBase
{
    [SerializeField] float maximumPitch;
    [SerializeField] float initialPitch;
    [SerializeField] FloatReference speedNormalized;

    public override void Execute()
    {
        base.Execute();
        SetPitch();
    }

    private void Awake()
    {
        audioSource.pitch = initialPitch;
        audioSource.Play();
    }

    void SetPitch()
    {
        float speed = speedNormalized.GetFloatValue();
        float currentPitch = Mathf.Lerp(initialPitch, maximumPitch, speed);

        audioSource.pitch = currentPitch;

    }
}

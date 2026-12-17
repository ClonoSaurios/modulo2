using UnityEngine;

public class AudioSourceAdjustPitchToNormalizedFloat : AudioSourceBase
{

    [SerializeField] float minPitch = 1;
    [SerializeField] float maxPitch = 1.5f;

    [SerializeField] FloatReference normalizedFloat;
    public override void Execute()
    {
        base.Execute();
        AdjustPitch();
    }

    void AdjustPitch()
    {
        float currentPitch = Mathf.Lerp(minPitch, maxPitch, normalizedFloat.GetFloatValue());
        audioSource.pitch = currentPitch;
    }
}

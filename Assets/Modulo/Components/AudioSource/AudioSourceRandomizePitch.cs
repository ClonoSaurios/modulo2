using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSourceRandomizePitch : AudioSourceBase
{
    [SerializeField]
    Vector2Reference minMaxPitchReference;

    Vector2 minMaxPitch;
    public override void Execute()
    {
        base.Execute();
        minMaxPitch = minMaxPitchReference.GetVector2Value();
        audioSource.pitch = Random.Range(minMaxPitch.x, minMaxPitch.y);
    }
}

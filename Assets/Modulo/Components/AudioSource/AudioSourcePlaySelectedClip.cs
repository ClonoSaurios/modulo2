using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSourcePlaySelectedClip : AudioSourceBase
{
    [SerializeField]
    AudioclipReference AudioclipReference;

    public override void Execute()
    {
        base.Execute();

        audioSource.clip = AudioclipReference.GetAudioclipValue();
        audioSource.Play();
    }
}

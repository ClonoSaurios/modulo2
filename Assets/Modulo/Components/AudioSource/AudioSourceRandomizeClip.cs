using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSourceRandomizeClip : AudioSourceBase
{
    [SerializeField]
    AudioClip[] audioClips;

    int size;


    private void Awake()
    {
        size = audioClips.Length;
    }

    public override void Execute()
    {
        base.Execute();
        RandomizeClip();
    }

    void RandomizeClip()
    {
        int i = Random.Range(0, size);
        audioSource.clip = audioClips[i];
    }
}

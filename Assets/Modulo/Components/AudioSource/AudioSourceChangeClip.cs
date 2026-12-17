using UnityEngine;

public class AudioSourceChangeClip : AudioSourceBase
{
    [SerializeField]
    AudioClip audioClip;


    public override void Execute()
    {
        base.Execute();
        ChangeClip();
    }

    void ChangeClip()
    {
        audioSource.clip = audioClip;
    }
}

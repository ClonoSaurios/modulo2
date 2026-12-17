using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSourceExecuteOnAudioStopPlaying : AudioSourceBase
{
    float clipDuration;

    [SerializeField]
    FloatReference delayInPlay;

    [SerializeField]
    ModuloEvent eventToExecute;
    
    private void Awake()
    {
        eventToExecute.InitializeEvent();
    }
    public override void Execute()
    {
        base.Execute();
        clipDuration = audioSource.clip.length;
        StartCoroutine(waitAudioToFinish());
    }

    IEnumerator waitAudioToFinish()
    {
        float duration = clipDuration + delayInPlay.GetFloatValue();    
        yield return new WaitForSecondsRealtime(duration);
        eventToExecute.CallModuloEvent();
    }
    
}

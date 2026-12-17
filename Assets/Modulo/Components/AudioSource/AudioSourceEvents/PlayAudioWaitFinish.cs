using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;


[Serializable]
class PlayAudioWaitFinish : AudioSourceEvent
{
    [SerializeField] AudioClip audioClip;

    float duration;

    public override async Task ExecuteTask(AudioSource audioSource, CancellationToken token)
    {
        duration = audioClip.length;

        int durationMiliseconds = (int)duration * 1000;

        audioSource.loop = false;
        audioSource.clip = audioClip;
        audioSource.Play();



        await Task.Delay(durationMiliseconds);

        try
        {
            while (audioSource.isPlaying)
            {
                token.ThrowIfCancellationRequested();
                await Task.Yield();
            }
        }
        catch (OperationCanceledException)
        {
            audioSource.Stop();
            throw;
        }

        audioSource.Stop();

    }
}
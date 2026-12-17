using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

[Serializable]
public class PlayAudioLoop : AudioSourceEvent
{
    [SerializeField] AudioClip audioClip;
    public override async Task ExecuteTask(AudioSource audioSource, CancellationToken token)
    {
        audioSource.clip = audioClip;

        audioSource.loop = true;
        audioSource.Play();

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

    }
}

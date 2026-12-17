using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class AudioSourceSequence : AudioSourceBase
{
    [SerializeReference] 
    public List<AudioSourceEvent> audioEvents = new List<AudioSourceEvent>();

    CancellationTokenSource cancellationSource;

    public override void Execute()
    {
        base.Execute();

        cancellationSource = new CancellationTokenSource();
        PlaySequence(cancellationSource.Token);
    }

    async void PlaySequence(CancellationToken token)
    {
        try
        {
            foreach (AudioSourceEvent currentAudioEvent in audioEvents)
            {
                token.ThrowIfCancellationRequested();

                await currentAudioEvent.ExecuteTask(audioSource, token);
            }
        }
        catch (OperationCanceledException)
        {
            // Sequence was interrupted.
        }
    }

    public void StopSequence()
    {
        cancellationSource?.Cancel();
        cancellationSource?.Dispose();
        cancellationSource = null;
    }
}

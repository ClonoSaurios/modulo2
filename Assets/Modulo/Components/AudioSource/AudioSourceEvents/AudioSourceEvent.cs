using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]
public class AudioSourceEvent
{
    public virtual async Task ExecuteTask(AudioSource audioSource, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
    }

}
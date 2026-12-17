using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
class SoundState
{
    [SerializeField]
    AudioSource audio;

    public void EnterSoundState()
    {
        audio.Play();
    }

    public void ExitSoundState()
    {
        audio.Stop();
    }
}

public class MotorBikeAudioEngine : MonoBehaviour
{
    [SerializeField]
    List<SoundState> sounds = new List<SoundState>();

    SoundState currentSoundState;

    public void SetCurrentSoundState(int stateID)
    {
        if (currentSoundState != null)
        {
            currentSoundState.ExitSoundState();

        }
        currentSoundState = sounds[stateID];
        currentSoundState.EnterSoundState();

    }
}

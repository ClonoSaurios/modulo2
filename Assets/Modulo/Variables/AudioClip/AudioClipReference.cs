
using UnityEngine;

[System.Serializable]
struct AudioclipComponentStruct
{
    public bool useComponent;
    public AudioClipComponent audioComponent;
}

[System.Serializable]
public class AudioclipReference
{
    [SerializeField]
    AudioclipComponentStruct audioclipComponentStruct;

    [SerializeField]
    AudioClip audioclipValue;


    public AudioClip GetAudioclipValue()
    {
        if (audioclipComponentStruct.useComponent)
        {
            return audioclipComponentStruct.audioComponent.GetAudioclipVariable();
        }
        else
        {
            return audioclipValue;
        }

    }

    public void SetAudioValue(AudioClip newAudioclip)
    {
        if (audioclipComponentStruct.useComponent)
        {
            audioclipComponentStruct.audioComponent.SetAudioclipVariable(newAudioclip);
        }
        else
        {
            audioclipValue = newAudioclip;
        }


    }
}

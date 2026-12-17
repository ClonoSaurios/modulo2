using UnityEngine;

public class AudioClipComponent : MonoBehaviour
{
    [SerializeField]
    AudioclipReference audioReference;

    public virtual AudioClip GetAudioclipVariable()
    {
        return audioReference.GetAudioclipValue();
    }
    public void SetAudioclipVariable(AudioClip newAudio)
    {
        audioReference.SetAudioValue(newAudio);
    }
}
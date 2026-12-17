using UnityEngine;

public class SpeedPasBySFXManager : Modulo
{
    [SerializeField] AudioClip[] wooshSounds;
    [SerializeField] AudioSource leftAudioSource;
    [SerializeField] AudioSource rightAudioSource;

    bool enabledSpeedPas;

    public void PassedByObject(Transform target, SideEar earPos)
    {
        if (enabledSpeedPas)
        {
            switch (earPos)
            {
                case SideEar.Left:
                    RandomizeAudioSource(leftAudioSource);
                    leftAudioSource.Play();
                    break;
                case SideEar.Right:
                    RandomizeAudioSource(rightAudioSource);
                    rightAudioSource.Play();
                    break;
            }
        }

        
    }

    private void OnEnable()
    {
        EnableSounds(true);
        enabledSpeedPas = true;
    }

    private void OnDisable()
    {
        EnableSounds(false);
        enabledSpeedPas = false;
    }


    void EnableSounds(bool enabled)
    {
        leftAudioSource.enabled = enabled;
        rightAudioSource.enabled = enabled;
    }

    void RandomizeAudioSource(AudioSource audioSourceToRandomize)
    {
        int randomClipId = Random.Range(0, wooshSounds.Length);
        audioSourceToRandomize.clip = wooshSounds[randomClipId];

    }

}

using System.Threading.Tasks;
using UnityEngine;

public class AudioSourcePlayClipFadeIn : AudioSourceBase
{
    [SerializeField] float targetVolume = 1.0f;
    [SerializeField] float fadeDuration = 0.5f;

    public override void Execute()
    {
        base.Execute();
        PlayWithFadeIn();
    }

    async Task PlayWithFadeIn()
    {
        audioSource.volume = 0f;
        audioSource.Play();

        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / fadeDuration);

            audioSource.volume = Mathf.Lerp(0f, targetVolume, t);

            await Task.Yield();
        }

        audioSource.volume = targetVolume;

    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageFade : ImageBase
{
    [SerializeField]
    FloatReference durationRef;

    Color color;

    float startAlpha;
    float endAlpha;

    public override void Execute()
    {
        base.Execute();
        SetStartingPoint();
        StartCoroutine(DelayedFade());

    }

    IEnumerator DelayedFade()
    {
        yield return new WaitForSecondsRealtime(.1f);
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {

        float duration = durationRef.GetFloatValue();

        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            color.a = Mathf.Lerp(startAlpha, endAlpha, t);
            imageToModify.color = color;

            yield return null;
        }

        // Ensure final alpha
        color.a = endAlpha;
        imageToModify.color = color;
    }

    void SetStartingPoint()
    {
        color = imageToModify.color;
        startAlpha = 0f;
        endAlpha = 1f;


        // Ensure starting alpha
        color.a = startAlpha;
        imageToModify.color = color;
    }
}

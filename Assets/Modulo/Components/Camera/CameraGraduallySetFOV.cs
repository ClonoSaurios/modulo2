using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraGraduallySetFOV : CameraBase
{
    [SerializeField]
    FloatReference targetFov;

    [SerializeField]
    FloatReference durationRef;

    public override void Execute()
    {
        base.Execute();
        StartCoroutine(GraduallySetFov(targetFov.GetFloatValue(), durationRef.GetFloatValue()));
    }

    IEnumerator GraduallySetFov(float targetFov, float duration)
    {

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            camToModify.fieldOfView = Mathf.Lerp(camToModify.fieldOfView,targetFov,t);

            yield return null;
        }

        // Snap exactly at the end to avoid tiny floating point errors
        camToModify.fieldOfView = targetFov;
    }


}

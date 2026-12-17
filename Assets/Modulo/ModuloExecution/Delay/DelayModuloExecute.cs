using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DelayModuloExecute : Modulo
{
    [SerializeField]
    FloatReference delayRef;

    float delayCurrent;

    [SerializeField]
    Modulo[] modulosToExecute;

    bool isPaused;

    public override void Execute()
    {
        base.Execute();
        StopAllCoroutines();
        delayCurrent = delayRef.GetFloatValue();
        StartCoroutine(Delay());
    }

    public void Pause()
    {
        isPaused = true;
    }

    public void UnPause()
    {
        isPaused = false;
    }

    IEnumerator Delay()
    {
        float timer = 0f;

        while (timer < delayCurrent)
        {
            if (!isPaused)
                timer += Time.unscaledDeltaTime;

            yield return null;
        }

        foreach (Modulo modulo in modulosToExecute)
        {
            modulo.Execute();
        }
    }

    public void ExecuteDelayedFunction()
    {
        StopAllCoroutines();

        foreach (Modulo modulo in modulosToExecute)
        {
            modulo.Execute();
        }
    }
}

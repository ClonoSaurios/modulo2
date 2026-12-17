using System.Collections;
using UnityEngine;

public class Delay : Modulo
{
    [SerializeField]
    public FloatReference delayTime;

    [SerializeField]
    public Modulo[] moduloListToExecute;

    public void RegisterDelay()
    {

    }

    public override void Execute()
    {
        base.Execute();
        StartCoroutine(StartDelay());
    }

    public void StopDelay()
    {
        StopAllCoroutines();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }


    IEnumerator StartDelay()
    {
        yield return new WaitForSecondsRealtime(delayTime.GetFloatValue());
        
        foreach (Modulo actualModulo in moduloListToExecute)
        {
            actualModulo.Execute();
        }
    }
}


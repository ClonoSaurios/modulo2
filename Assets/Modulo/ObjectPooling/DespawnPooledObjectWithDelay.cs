using UnityEngine;
using System.Collections;

public class DespawnPooledObjectWithDelay : Modulo
{
    [SerializeField]
    FloatReference delayTime;

    [SerializeField]
    PooleableObject pooleableObject;

    public override void Execute()
    {
        base.Execute();

        StartCoroutine(Delay());
    }

    IEnumerator Delay()
    {
        yield return new WaitForSecondsRealtime(delayTime.GetFloatValue());
        pooleableObject.DespawnObject();
    }
}

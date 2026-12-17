using System.Collections;
using UnityEngine;

public class RepeaterPerRate : MonoBehaviour
{
    [SerializeField]
    FloatReference rateReference;

    [SerializeField]
    Modulo[] moduloToRepeat;

    float rate;

    void OnEnable()
    {
        rate = rateReference.GetFloatValue();

        StartCoroutine(Repeat());
        
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    IEnumerator Repeat()
    {

            yield return new WaitForSecondsRealtime(rate);

            foreach (Modulo calleableActual in moduloToRepeat)
            {
                calleableActual.Execute();
            }

            StartCoroutine(Repeat());
        

    }

}

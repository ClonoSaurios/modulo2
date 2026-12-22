using System.Collections;
using UnityEngine;

public class CallCustomUpdateTime : MonoBehaviour
{
    float customUpdateRate;

    [SerializeField] CustomUpdateCustomTimeSO customUpdateCustomTimeSO;


    private void Start()
    {
        customUpdateRate = customUpdateCustomTimeSO.GetUpdateRate();
        StartCoroutine(UpdateCustomRate());
    }

    IEnumerator UpdateCustomRate()
    {
        customUpdateCustomTimeSO.UpdateEvent();
        yield return new WaitForSeconds(customUpdateRate);
        StartCoroutine(UpdateCustomRate());
    }

}

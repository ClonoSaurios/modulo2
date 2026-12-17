using System.Collections;
using UnityEngine;

public class CallCustomUpdateTime : MonoBehaviour
{
    float customUpdateRate;

    [SerializeField] CustomUpdateCustomTimeSO customUpdateCustomTimeSO;

    private void Awake()
    {
        customUpdateRate = customUpdateCustomTimeSO.GetUpdateRate();
    }

    private void Start()
    {
        StartCoroutine(UpdateCustomRate());
    }

    IEnumerator UpdateCustomRate()
    {
        customUpdateCustomTimeSO.UpdateEvent();
        yield return new WaitForSeconds(customUpdateRate);
        StartCoroutine(UpdateCustomRate());
    }

}

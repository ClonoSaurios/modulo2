using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CustomUpdateCustomTimeSO", menuName = "Scriptable Objects/CustomUpdateCustomTimeSO")]
public class CustomUpdateCustomTimeSO : ScriptableObject
{
    [SerializeField]
    private List<CentralizedUpdateCustomTimeListener> listeners = new List<CentralizedUpdateCustomTimeListener>();

    [SerializeField] float customUpdateRate;

    public void UpdateEvent()
    {
        for (int i = listeners.Count - 1; i >= 0; i--)
        {
            listeners[i].Tick(customUpdateRate);
        }
    }

    public void RegisterListener(CentralizedUpdateCustomTimeListener listener)
    {
        listeners.Add(listener);
    }

    public void UnRegisterListener(CentralizedUpdateCustomTimeListener listener)
    {
        listeners.Remove(listener);
    }

    public float GetUpdateRate()
    {
        return customUpdateRate;
    }
}
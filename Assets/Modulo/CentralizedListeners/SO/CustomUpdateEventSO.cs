using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CustomUpdateEventSO", menuName = "Scriptable Objects/CustomUpdateEventSO")]
public class CustomUpdateEventSO : ScriptableObject
{
    [SerializeField]
    private List<CentralizedUpdateListener> listeners = new List<CentralizedUpdateListener>();
    public void UpdateEvent()
    {
        for (int i = listeners.Count -1; i >= 0; i--)
        {
            listeners[i].Tick();
        }
    }

    public void RegisterListener(CentralizedUpdateListener listener)
    {
        listeners.Add(listener);
    }

    public void UnRegisterListener(CentralizedUpdateListener listener)
    {
        listeners.Remove(listener);
    }
}

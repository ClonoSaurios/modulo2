using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CustomLateUpdateSO", menuName = "Scriptable Objects/CustomLateUpdateSO")]
public class CustomLateUpdateSO : ScriptableObject
{
    [SerializeField]
    private List<CentralizedLateUpdateListener> listeners = new List<CentralizedLateUpdateListener>();
    public void LateUpdateEvent()
    {
        for (int i = listeners.Count - 1; i >= 0; i--)
        {
            listeners[i].Tick();
        }
    }

    public void RegisterListener(CentralizedLateUpdateListener listener)
    {
        listeners.Add(listener);
    }

    public void UnRegisterListener(CentralizedLateUpdateListener listener)
    {
        listeners.Remove(listener);
    }
}

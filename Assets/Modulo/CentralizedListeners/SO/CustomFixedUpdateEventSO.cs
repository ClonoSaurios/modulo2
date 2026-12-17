using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CustomFixedUpdateEventSO", menuName = "Scriptable Objects/CustomFixedUpdateEventSO")]
public class CustomFixedUpdateEventSO : ScriptableObject
{
    [SerializeField]
    private List<CentralizedFixedUpdateListener> listeners = new List<CentralizedFixedUpdateListener>();
    public void UpdateEvent()
    {
        for (int i = listeners.Count - 1; i >= 0; i--)
        {
            listeners[i].OnFixedUpdate();
        }
    }

    public void RegisterListener(CentralizedFixedUpdateListener listener)
    {
        listeners.Add(listener);
    }

    public void UnRegisterListener(CentralizedFixedUpdateListener listener)
    {
        listeners.Remove(listener);
    }
}
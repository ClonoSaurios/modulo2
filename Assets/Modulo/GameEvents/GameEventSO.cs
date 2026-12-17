using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CustomUpdateEventSO", menuName = "Scriptable Objects/GameEvents/GameEventSO")]
public class GameEventSO : ScriptableObject
{
    [SerializeField]
    private List<GameEventListener> listeners = new List<GameEventListener>();
    public void RaiseEvent()
    {
        for (int i = listeners.Count - 1; i >= 0; i--)
        {
            listeners[i].RaiseEvent();
        }
    }

    public void RegisterListener(GameEventListener listener)
    {
        listeners.Add(listener);
    }

    public void UnRegisterListener(GameEventListener listener)
    {
        listeners.Remove(listener);
    }
}

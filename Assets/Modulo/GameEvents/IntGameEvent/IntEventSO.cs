

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IntEventSO", menuName = "Scriptable Objects/GameEvents/IntEventSO")]

public class IntEventSO : ScriptableObject
{
    [SerializeField]
    private List<IntEventListener> listeners = new List<IntEventListener>();

    [SerializeField]
    int integerValue;
    public void RaiseEvent(int newInt)
    {
        integerValue = newInt;

        for (int i = listeners.Count - 1; i >= 0; i--)
        {
            listeners[i].RaiseEvent();
        }
    }

    public void RegisterListener(IntEventListener listener)
    {
        listeners.Add(listener);
    }

    public void UnRegisterListener(IntEventListener listener)
    {
        listeners.Remove(listener);
    }

    public int GetIntValue()
    {
        return integerValue;
    }
}

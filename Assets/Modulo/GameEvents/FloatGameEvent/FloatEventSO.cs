using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FloatEventSO", menuName = "Scriptable Objects/GameEvents/FloatEventSO")]

public class FloatEventSO : ScriptableObject
{
    [SerializeField]
    private List<FloatEventListener> listeners = new List<FloatEventListener>();

    [SerializeField]
    float floatValue;
    public void RaiseEvent(float newFloat)
    {
        floatValue = newFloat;

        for (int i = listeners.Count - 1; i >= 0; i--)
        {
            listeners[i].RaiseEvent();
        }
    }

    public void RegisterListener(FloatEventListener listener)
    {
        listeners.Add(listener);
    }

    public void UnRegisterListener(FloatEventListener listener)
    {
        listeners.Remove(listener);
    }

    public float GetFloatValue()
    {
        return floatValue;
    }
}

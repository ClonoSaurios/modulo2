using System;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class ModuloEvent
{
    [SerializeField]
    UnityEvent SerializableEvent;

    public event Action OnActEventCalled;

    public void InitializeEvent()
    {
        OnActEventCalled += SerializableEvent.Invoke;
    }

    public void CallModuloEvent()
    {
        OnActEventCalled();
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface UpdateableCustomRate
{
    public void UpdateCustomRate(float rate);
}

public class CentralizedUpdateCustomTimeListener : MonoBehaviour
{
    [SerializeField]
    CustomUpdateCustomTimeSO CustomUpdateEvent;

    [SerializeField] MonoBehaviour[] customUpdatesMono;

    [SerializeField]
    List<UpdateableCustomRate> customsUpdate;

    [ContextMenu("InitCustomUpdateListener")]
    void InitCustomUpdateListener()
    {
        customsUpdate = new List<UpdateableCustomRate> ();
        foreach (MonoBehaviour actualMono in customUpdatesMono)
        {
            if (actualMono is  UpdateableCustomRate updateable)
            {
                customsUpdate.Add(updateable);
            }    
        }
    }

    private void Start()
    {
        InitCustomUpdateListener();
        //HOLA
    }
    private void OnEnable()
    {
        CustomUpdateEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        CustomUpdateEvent.UnRegisterListener(this);
    }

    public void Tick(float deltaTime)
    {
        foreach (UpdateableCustomRate actualUpdateable in customsUpdate)
        {
            actualUpdateable.UpdateCustomRate(deltaTime);
        }
    }
}


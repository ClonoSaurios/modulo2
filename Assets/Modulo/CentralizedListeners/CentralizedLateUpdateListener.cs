

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CentralizedLateUpdateListener : MonoBehaviour
{
    [SerializeField]
    CustomLateUpdateSO CustomUpdateEvent;

    [SerializeField]
    List<Modulo> customModulosToUpdate = new List<Modulo>();

    private void OnEnable()
    {
        CustomUpdateEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        CustomUpdateEvent.UnRegisterListener(this);
    }

    public void Tick()
    {
        foreach (Modulo actualModulo in customModulosToUpdate)
        {
            actualModulo.Execute();
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

public class CentralizedFixedUpdateListener : MonoBehaviour
{
    [SerializeField]
    CustomFixedUpdateEventSO CustomFixedUpdateEvent;

    [SerializeField]
    List<Modulo> customModulosToUpdate = new List<Modulo>();

    private void OnEnable()
    {

        CustomFixedUpdateEvent.RegisterListener(this);
    }

    private void OnDisable()
    {
        CustomFixedUpdateEvent.UnRegisterListener(this);
    }

    public void OnFixedUpdate()
    {
        foreach (Modulo actualModulo in customModulosToUpdate)
        {
            actualModulo.Execute();
        }
    }
}

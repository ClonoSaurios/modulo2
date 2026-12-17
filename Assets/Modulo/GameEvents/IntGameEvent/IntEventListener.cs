using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntEventListener : IntComponent
{
    [SerializeField]
    IntEventSO intEventSO;

    [SerializeField]
    List<Modulo> customModulosToUpdate = new List<Modulo>();

    private void OnEnable()
    {
        intEventSO.RegisterListener(this);
    }

    private void OnDisable()
    {
        intEventSO.UnRegisterListener(this);
    }

    public virtual void RaiseEvent()
    {
        AssignInt(intEventSO.GetIntValue());

        foreach (Modulo actualModulo in customModulosToUpdate)
        {
            actualModulo.Execute();
        }
    }
}

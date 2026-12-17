using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatEventListener : FloatComponent
{
    [SerializeField]
    FloatEventSO floatEventSO;

    [SerializeField]
    List<Modulo> customModulosToUpdate = new List<Modulo>();

    private void OnEnable()
    {
        floatEventSO.RegisterListener(this);
    }

    private void OnDisable()
    {
        floatEventSO.UnRegisterListener(this);
    }

    public virtual void RaiseEvent()
    {
        SetFloatVariable(floatEventSO.GetFloatValue());

        foreach (Modulo actualModulo in customModulosToUpdate)
        {
            actualModulo.Execute();
        }
    }
}
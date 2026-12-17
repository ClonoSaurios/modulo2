using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventListener : MonoBehaviour
{
    [SerializeField]
    GameEventSO gameEventSO;

    [SerializeField]
    List<Modulo> customModulosToUpdate = new List<Modulo>();

    private void OnEnable()
    {
        gameEventSO.RegisterListener(this);
    }

    private void OnDisable()
    {
        gameEventSO.UnRegisterListener(this);
    }

    public virtual void RaiseEvent()
    {
        foreach (Modulo actualModulo in customModulosToUpdate)
        {
            actualModulo.Execute();
        }
    }
}

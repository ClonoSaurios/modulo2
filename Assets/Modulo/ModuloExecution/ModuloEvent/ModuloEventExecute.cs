using UnityEngine;

public class ModuloEventExecute : Modulo
{
    [SerializeField]
    ModuloEvent moduloEvent;

    private void Awake()
    {
        moduloEvent.InitializeEvent();
    }

    public override void Execute()
    {
        base.Execute();
        moduloEvent.CallModuloEvent();
    }
}

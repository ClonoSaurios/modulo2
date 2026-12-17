using UnityEngine;

public class CustomModulesExecute : Modulo
{
    [SerializeField]
    Modulo[] moduloList;
    public override void Execute()
    {
        foreach (Modulo actualModulo in moduloList)
        {
            actualModulo.Execute();
        }
    }

}

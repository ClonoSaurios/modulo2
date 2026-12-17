using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
class Comparisson
{
    private enum CompType { GreatherThan, LessThan, Equal };

    [SerializeField]
    private CompType actualComparisson;

    [SerializeField]
    IntReference yReference;

    public bool CompareInt(int x)
    {
        int y = yReference.GetIntValue();

        switch(actualComparisson)
        {
            case CompType.GreatherThan:
                return GreatherThan(x, y);
                break;
            case CompType.LessThan:
                return GreatherThan(y, x);
                break;
            case CompType.Equal:
                return Equal(x, y);
                break;
        }
        return false;
    }

    bool GreatherThan(int x, int y)
    {
        if (x > y)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    bool Equal(int x, int y)
    {
        if (x == y)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

public class CustomModuloExecuteIntComparisson : CustomModulesExecute
{
    [SerializeField]
    Modulo[] moduloListOnFalse;

    [SerializeField]
    Comparisson[] comparissonList;

    [SerializeField]
    IntReference intX;

    public override void Execute()
    {
        int x = intX.GetIntValue();

        foreach (Comparisson actualComparisson in comparissonList)
        {
            if (!actualComparisson.CompareInt(x))
            {
                foreach(Modulo actualModuloOnFalse in moduloListOnFalse)
                {
                    actualModuloOnFalse.Execute();
                }
                return;
            }    
        }

        base.Execute();

    }
}

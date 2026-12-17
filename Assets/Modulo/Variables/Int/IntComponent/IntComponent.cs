using UnityEngine;

public class IntComponent : Modulo
{
    [SerializeField]
    IntReference intVariable;

    public virtual int GetIntVariable()
    {
        return intVariable.GetIntValue();
    }

    public void AssignInt(int newInt)
    {
        intVariable.WriteIntValue(newInt);
    }
}


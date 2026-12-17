using UnityEngine;

[System.Serializable]
struct ShooteableComponentStruct
{

    public bool useShooteableComponent;
    public ShooteableComponent shooteableComponent;
}


[System.Serializable]
public class ShooteableReference
{
    [SerializeField]
    ShooteableComponentStruct shooteableComponentStruct;

    [SerializeField]
    Shooteable shooteableValue;


    public Shooteable GetShooteableValue()
    {
        if (shooteableComponentStruct.useShooteableComponent)
        {
            return shooteableComponentStruct.shooteableComponent.GetShooteableVariable();
        }
        else
        {
            return shooteableValue;
        }

    }

    public void WriteShooteableValue(Shooteable newShooteable)
    {
        if (shooteableComponentStruct.useShooteableComponent)
        {
            shooteableComponentStruct.shooteableComponent.SetShooteableVariable(newShooteable);
        }
        else
        {
            shooteableValue = newShooteable;
        }

    }
}

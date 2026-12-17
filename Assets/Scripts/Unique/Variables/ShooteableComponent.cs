using UnityEngine;

public class ShooteableComponent : MonoBehaviour
{
    [SerializeField]
    ShooteableReference shooteableVariable;

    public virtual Shooteable GetShooteableVariable()
    {
        return shooteableVariable.GetShooteableValue();
    }
    public virtual void SetShooteableVariable(Shooteable newShooteable)
    {
        shooteableVariable.WriteShooteableValue(newShooteable);
    }
}

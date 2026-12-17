using UnityEngine;

public class BoolComponent : MonoBehaviour
{
    [SerializeField]
    BoolReference boolVariable;

    public virtual bool GetBoolVariable()
    {
        return boolVariable.GetBoolValue();
    }
    public void SetBoolVariable(bool newBool)
    {
        boolVariable.WriteBoolValue(newBool);
    }
}

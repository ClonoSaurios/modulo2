using UnityEngine;

public class StringComponent : MonoBehaviour
{
    [SerializeField]
    StringReference stringVariable;

    public virtual string GetStringVariable()
    {
        return stringVariable.GetStringValue();
    }
    public virtual void SetStringVariable(string newString)
    {
        stringVariable.WriteStringValue(newString);
    }

}

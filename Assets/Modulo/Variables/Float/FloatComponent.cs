using UnityEngine;

public class FloatComponent : MonoBehaviour
{
    [SerializeField]
    FloatReference floatVariable;

    public virtual float GetFloatVariable()
    {
        return floatVariable.GetFloatValue();
    }
    public virtual void SetFloatVariable(float newFloat)
    {
        floatVariable.WriteFloatValue(newFloat);
    }
}

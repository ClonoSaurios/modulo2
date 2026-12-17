using UnityEngine;

public class TransformComponent : MonoBehaviour
{
    [SerializeField]
    Transform transformVariable;

    public virtual Transform GetTransformVariable()
    {
        return transformVariable;
    }

    public virtual void SetTransformVariable(Transform newTr)
    {
        transformVariable = newTr;
    }
}

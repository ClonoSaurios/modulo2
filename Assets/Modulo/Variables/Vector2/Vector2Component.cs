using UnityEngine;

public class Vector2Component : Modulo
{
    [SerializeField]
    Vector2Reference vector2Variable;

    public virtual Vector2 GetVectorVariable()
    {
        return vector2Variable.GetVector2Value();
    }

    public void AssignVector2(Vector2 newVector2)
    {
        vector2Variable.WriteVector2Value(newVector2);
    }
}

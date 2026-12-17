using UnityEngine;

public class Vector3Component : Modulo
{
    [SerializeField]
    Vector3Reference vector3Variable;

    public virtual Vector3 GetVectorVariable()
    {
        return vector3Variable.GetVector3Value();
    }

    public void AssignVector3(Vector3 newVector3)
    {
        vector3Variable.WriteVector3Value(newVector3);
    }
}

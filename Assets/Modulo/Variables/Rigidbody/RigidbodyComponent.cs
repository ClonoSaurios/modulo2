using UnityEngine;

public class RigidbodyComponent : Modulo
{
    [SerializeField]
    RigidbodyReference rigidbodyVariable;

    public virtual Rigidbody GetRigidbodyValue()
    {
        return rigidbodyVariable.GetRigidbodyValue();
    }

    public void AssignRigidbody(Rigidbody newRbdy)
    {
        rigidbodyVariable.WriteRigidbodyValue(newRbdy);
    }
}


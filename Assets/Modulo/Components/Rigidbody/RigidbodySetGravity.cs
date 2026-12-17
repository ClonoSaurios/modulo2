using UnityEngine;
public class RigidbodySetGravity : RigidbodyBase
{
    [SerializeField]
    bool setGravityBool;

    public override void Execute()
    {
        base.Execute();

        rbdyToModify.useGravity = setGravityBool;
    }
}

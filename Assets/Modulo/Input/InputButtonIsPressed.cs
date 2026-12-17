using UnityEngine;

public class InputButtonIsPressed : Modulo
{
    [SerializeField]
    KeyCode keyCode;

    [SerializeField]
    BoolReference boolReference;
    public override void Execute()
    {
        base.Execute();
        CheckIfIsPressed();
    }

    void CheckIfIsPressed()
    {
        if (Input.GetKey(keyCode))
        {
            boolReference.WriteBoolValue(true);
        }
        else
        {
            boolReference.WriteBoolValue(false);

        }
    }
}

using UnityEngine;

public class TransformRotateWithMouseY : TransformBase
{
    [SerializeField]
    FloatReference speed;
    public override void Execute()
    {
        base.Execute();
        RotateWithMouseY();
    }

    public void RotateWithMouseY()
    {
        float mouseY = Input.GetAxis("Mouse Y") * speed.GetFloatValue();

        trToModify.GetTransformValue().Rotate(new Vector3(-mouseY * Time.deltaTime, 0, 0));
    }
}

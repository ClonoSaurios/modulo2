using UnityEngine;

public class InputAxis : Modulo
{
    [SerializeField]
    FloatReference floatAxis;

    [SerializeField]
    string axisName;

    public override void Execute()
    {
        base.Execute();
        ParseAxis();
    }

    void ParseAxis()
    {
        floatAxis.WriteFloatValue(Input.GetAxis(axisName));
    }
}

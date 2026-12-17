using UnityEngine;

public class AccelerationManager : Modulo
{
    [SerializeField] MotorBikeController motorBikeController;
    [SerializeField] FloatReference accelerateInputRef;

    float accelerationInput;

    public override void Execute()
    {
        base.Execute();
        GetAccelerationInput();
        AssignAccelerationInput();
    }
    void GetAccelerationInput()
    {
        accelerationInput = motorBikeController.GetAccelerationInput();
    }

    void AssignAccelerationInput()
    {
        accelerateInputRef.WriteFloatValue(accelerationInput);
    }
}

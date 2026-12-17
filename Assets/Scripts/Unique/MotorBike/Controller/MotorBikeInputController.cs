using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class MotorBikeInputController : Modulo
{
    [SerializeField]
    MotorBikeController motorBikeController;

    [SerializeField]
    MotorBikeInput motorBikeInput;
    public override void Execute()
    {
        base.Execute();
        InputMotorbikeController();
    }

    void InputMotorbikeController()
    {
        motorBikeInput.accelerate = Input.GetAxis("Vertical");
        motorBikeInput.steering = Input.GetAxis("Horizontal");
        motorBikeInput.brake = Input.GetKey(KeyCode.S) ? 1f : 0f;
        motorBikeInput.drift = Input.GetKey(KeyCode.Space);
        motorBikeInput.boost = Input.GetKey(KeyCode.LeftShift);

        CheckInputDown();
        CheckInputRelease();

        UpdateInputController();
    }
    
    void CheckInputDown()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            motorBikeController.GetInputDown(BikeInput.Drift);
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            motorBikeController.GetInputDown(BikeInput.Boost);
        }
    }

    void CheckInputRelease()
    {
        if (Input.GetKeyUp(KeyCode.Space))
        {
            motorBikeController.GetInputRelease(BikeInput.Drift);
        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            motorBikeController.GetInputRelease(BikeInput.Boost);
        }
    }

    void UpdateInputController()
    {
        motorBikeController.SetMotorbikeControllerInput(motorBikeInput);

    }
}

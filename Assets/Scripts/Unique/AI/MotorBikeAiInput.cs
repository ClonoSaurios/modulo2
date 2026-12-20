using UnityEngine;
using UnityEngine.Windows;

public class MotorBikeAiInput : MonoBehaviour
{
    [SerializeField] MotorBikeController motorBike;
    [SerializeField] MotorBikeInput aiInput;


    public void SendSteering(float steering)
    {
        aiInput.steering = steering;
        UpdateControllerInput();
    }

    public void SendAccelerate(float accelerate)
    {
        aiInput.accelerate = accelerate;
        UpdateControllerInput();
    }

    public void SendBrake(float brake)
    {
        aiInput.brake = brake;
        UpdateControllerInput();
    }

    public void SendBoost(bool boost)
    {
        aiInput.boost = boost;
        UpdateControllerInput();
    }

    void UpdateControllerInput()
    {
        motorBike.SetMotorbikeControllerInput(aiInput);
    }

}

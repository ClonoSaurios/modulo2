using UnityEngine;
using UnityEngine.Windows;

public class MotorbikeSpeedAI : Modulo
{
    [SerializeField] AiSOComponent aiSO;
    [SerializeField] NavDataComponent navData;

    [Header("Motorbike AI")]
    [SerializeField] MotorBikeController motorBike;
    [SerializeField] MotorBikeAiInput motorBikeAiInput;

    float idealTime = 100;

    float speedDifferenceSkill = 0;

    public override void Execute()
    {
        base.Execute();
        CalculateSpeed();
    }

    void CalculateSpeed()
    {
        float currentSpeed = motorBike.GetSpeed();
        float idealTargetSpeed = navData.value.targetSpeed;

        float speedError = Mathf.Lerp(8f,0f,aiSO.value.skillRacing);

        float actualTargetSpeed = idealTargetSpeed + Random.Range(-speedError, speedError);

        float speedDifference = actualTargetSpeed - currentSpeed;

        float accelerate = 0;
        float brake = 0;

        if (speedDifference > 0.5f)
            accelerate = 1f;
        else if (speedDifference < -0.5f)
            brake = 1f;

        motorBikeAiInput.SendAccelerate(accelerate);
        motorBikeAiInput.SendBrake(brake);
    }
}

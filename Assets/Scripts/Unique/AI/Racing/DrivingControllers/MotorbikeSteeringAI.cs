using TMPro;
using UnityEngine;
using UnityEngine.Windows;

public class MotorbikeSteeringAI : Modulo
{
    [SerializeField] AiSOComponent aiSO;
    [SerializeField] NavDataComponent navData;

    [Header("Motorbike AI")]
    [SerializeField] MotorBikeController motorBike;
    [SerializeField] MotorBikeAiInput motorBikeAiInput;

    [SerializeField] float steeringSensitivity = 5;

    private float steeringError = 1;

    public override void Execute()
    {
        base.Execute();
        CalculateSteering();
    }

    void CalculateSteering()
    {
        Vector3 direction = navData.value.targetPosition - motorBike.transform.position;
        Vector3 localDirection = motorBike.transform.InverseTransformDirection(direction.normalized);

        float idealSteering = Mathf.Clamp(localDirection.x * steeringSensitivity, -1f, 1f);


        float maxError = Mathf.Lerp(0.35f, 0f, aiSO.value.skillTurning);
        float targetError = Random.Range(-maxError, maxError);
        steeringError = Mathf.Lerp(steeringError, targetError, 2f * Time.fixedDeltaTime);


        float finalSteering = idealSteering + steeringError;

        motorBikeAiInput.SendSteering(Mathf.Clamp(finalSteering, -1f, 1f));

    }
}

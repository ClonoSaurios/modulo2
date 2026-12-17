using UnityEngine;

public class MotorBikeAI : Modulo
{
    [Header("References")]
    public MotorBikeController motorBike;
    public MotorBikeWaypoint currentWaypoint;

    [Header("Steering")]
    public float steeringSensitivity = 2f;

    [Header("Waypoint")]
    public float waypointReachDistance = 5f;

    [SerializeField] MotorBikeInput aiInput;

    public override void Execute()
    {
        if (currentWaypoint == null)
            return;

        CheckWaypoint();
        CalculateSteering();

        // Send generated input to controller
        motorBike.SetMotorbikeControllerInput(aiInput);
    }

    void CalculateSteering()
    {
        Vector3 direction = currentWaypoint.transform.position - motorBike.transform.position;

        // Convert target direction into local space
        Vector3 localDirection = motorBike.transform.InverseTransformDirection(direction.normalized);

        // Calculate steering
        aiInput.steering = Mathf.Clamp(localDirection.x * steeringSensitivity, -1f, 1f);
    }

    void CheckWaypoint()
    {
        float distance = Vector3.Distance(motorBike.transform.position, currentWaypoint.transform.position);

        if (distance < waypointReachDistance)
        {
            if (currentWaypoint.nextWaypoint != null)
            {
                currentWaypoint = currentWaypoint.nextWaypoint;
            }
        }
    }
}

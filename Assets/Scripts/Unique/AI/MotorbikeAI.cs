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

    [Header("Look Ahead")]
    public float minLookAhead = 5f;
    public float maxLookAhead = 20f;
    public float lookAheadSpeed = 0.5f;

    private Vector3 lookAheadPosition;

    public override void Execute()
    {
        if (currentWaypoint == null)
            return;

        CalculateSteering();
        CalculateSpeed();
        CheckWaypoint();


        // Send generated input to controller
        motorBike.SetMotorbikeControllerInput(aiInput);
    }

    void CalculateSteering()
    {
        Vector3 targetPosition = LookAhead();

        Vector3 direction = targetPosition - motorBike.transform.position;
        Vector3 localDirection = motorBike.transform.InverseTransformDirection(direction.normalized);

        aiInput.steering = Mathf.Clamp(localDirection.x * steeringSensitivity,-1f,1f);

        lookAheadPosition = LookAhead();
    }

    void CalculateSpeed()
    {
        float currentSpeed = motorBike.GetSpeed();
        float targetSpeed = currentWaypoint.targetSpeed;

        float speedDifference = targetSpeed - currentSpeed;

        aiInput.accelerate = 0f;
        aiInput.brake = 0f;

        if (speedDifference > 0.5f)
        {
            aiInput.accelerate = 1f;
        }
        else if (speedDifference < -0.5f)
        {
            aiInput.brake = 1f;
        }
    }

    #region LookAhead

    Vector3 LookAhead()
    {
        float speed = motorBike.GetSpeed();

        // Calculate look-ahead distance based on speed
        float lookAheadDistance = Mathf.Clamp(speed * lookAheadSpeed, minLookAhead,maxLookAhead);

        MotorBikeWaypoint waypoint = currentWaypoint;

        Vector3 previousPosition = motorBike.transform.position;

        float distance = 0f;

        while (waypoint != null)
        {
            float segmentDistance = Vector3.Distance(previousPosition, waypoint.transform.position);

            distance += segmentDistance;

            if (distance >= lookAheadDistance)
                return waypoint.transform.position;

            previousPosition = waypoint.transform.position;
            waypoint = waypoint.nextWaypoint;
        }

        // No more waypoints available
        return previousPosition;
    }

    void LookAheadGizmos()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawSphere(lookAheadPosition, 0.5f);

        Gizmos.DrawLine(motorBike.transform.position, lookAheadPosition);
    }

    #endregion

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

    void OnDrawGizmos()
    {
        if (!Application.isPlaying)
            return;

        LookAheadGizmos();


    }
}

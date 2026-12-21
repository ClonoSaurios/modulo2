using UnityEngine;
using UnityEngine.Windows;


public class MotorbikeNavigation : Modulo
{
    [SerializeField] MotorBikeController motorBike;

    public NavDataComponent currentNavData;

    [Header("Look Ahead")]
    [SerializeField] float lookAheadSpeed = 0.5f;
    [SerializeField] float minLookAhead = 5;
    [SerializeField] float maxLookAhead = 20;

    [Header("Waypoint")]
    [SerializeField] float waypointReachDistance = 5;
    [SerializeField] MotorBikeWaypoint currentWaypoint;

    MotorBikeWaypoint previousWaypoint;

    public override void Execute()
    {
        base.Execute();
        CheckWaypoint();
        GetNextWaypoint();
        GetTargetSpeed();

    }
    void GetNextWaypoint()
    {
        Vector3 targetPosition = LookAhead();
        currentNavData.value.targetPosition = LookAhead();
    }

    void CheckWaypoint()
    {
        float distance = Vector3.Distance(motorBike.transform.position, currentWaypoint.transform.position);

        if (distance < waypointReachDistance)
        {
            if (currentWaypoint.nextWaypoint != null)
            {
                //establecemos como previous waypoint
                currentNavData.value.previousWaypoint = currentWaypoint;

                currentWaypoint = currentWaypoint.nextWaypoint;

                currentNavData.value.nextWaypoint = currentWaypoint;
            }
        }
    }

    void GetTargetSpeed()
    {
        float targetSpeed = currentWaypoint.targetSpeed;
        currentNavData.value.targetSpeed = targetSpeed;
    }

    Vector3 LookAhead()
    {
        float speed = motorBike.GetSpeed();

        // Calculate look-ahead distance based on speed
        float lookAheadDistance = Mathf.Clamp(speed * lookAheadSpeed, minLookAhead, maxLookAhead);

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
}

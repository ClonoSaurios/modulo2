using UnityEngine;
using NUnit.Framework;
using System.Collections.Generic;



#if UNITY_EDITOR
using UnityEditor;
#endif

[System.Serializable]
public struct SpeedCalculationData
{
    [Header("Speed Calculation")]
    public float maxSpeed;
    public float maxLateralAcceleration;
    public float maxBrakingAcceleration;
    public float maxAcceleration;
}

public class WaypointPath : MonoBehaviour
{
    [Header("Path Settings")]
    public bool closedLoop = true;

    [Header("Visualization")]
    public float waypointRadius = 0.5f;
    public float labelHeight = 1.5f;

    List<MotorBikeWaypoint> waypointList;

    [SerializeField] SpeedCalculationData speedCalculationData;

    /*[SerializeField] float maxSpeed = 45f;
    [SerializeField] float maxLateralAcceleration = 12f;
    [SerializeField] float maxBrakingAcceleration = 40;
    [SerializeField] float maxAcceleration = 25f;
    */
    [Header("Rubber Banding Speed Calculation")]
    [SerializeField] RubberbandingStatesSO rubberBandingStatesSO;


    private void OnDrawGizmos()
    {
        int count = transform.childCount;

        if (count == 0)
            return;

        // Draw connections
        Gizmos.color = Color.green;

        for (int i = 0; i < count; i++)
        {
            Transform current = transform.GetChild(i);

            // Connect to next waypoint
            if (i < count - 1)
            {
                Transform next = transform.GetChild(i + 1);
                Gizmos.DrawLine(current.position, next.position);
            }
            // Connect last waypoint to first
            else if (closedLoop && count > 1)
            {
                Transform first = transform.GetChild(0);
                Gizmos.DrawLine(current.position, first.position);
            }

            // Draw waypoint sphere
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(current.position, waypointRadius);
            Gizmos.color = Color.green;

            // Draw waypoint ID
            #if UNITY_EDITOR
            Handles.Label(current.position + Vector3.up * labelHeight, (i + 1).ToString());
            #endif
        }
    }

    public Transform GetWaypoint(int index)
    {
        if (index < 0 || index >= transform.childCount) 
            return null;

        return transform.GetChild(index);
    }

    public int WaypointCount => transform.childCount;

    [ContextMenu("Populate Waypoints")]

    void PopulateWaypoints()
    {
        waypointList = new List<MotorBikeWaypoint>();

        foreach (Transform child in gameObject.transform)
        {
            MotorBikeWaypoint currentWaypoint = child.gameObject.AddComponent<MotorBikeWaypoint>();
            waypointList.Add(currentWaypoint);
        }


        int currentIndex = 0;

        foreach (MotorBikeWaypoint currentWaypoint in waypointList)
        {
            MotorBikeWaypoint nextWaypoint;

            if (waypointList.Count > currentIndex)
            {
                nextWaypoint = waypointList[currentIndex + 1];
            }
            else
            {
                if (closedLoop)
                {
                    nextWaypoint = waypointList[0];

                }
                else
                {
                    nextWaypoint = waypointList[currentIndex];
                }
            }

            currentWaypoint.nextWaypoint = nextWaypoint;
            currentIndex++;
        }
    }

    SpeedCalculationData GetRubberedSpeedData(RubberBandingType type)
    {
        float multiplier = rubberBandingStatesSO.GetMultiplier(type);

        SpeedCalculationData rubberedSpeedData = speedCalculationData;


        rubberedSpeedData.maxAcceleration *= multiplier;
        rubberedSpeedData.maxBrakingAcceleration *= multiplier;
        rubberedSpeedData.maxLateralAcceleration *= multiplier;
        rubberedSpeedData.maxSpeed *= multiplier;

        return rubberedSpeedData;

    }

    [ContextMenu("Calculate All Target Speeds")]

    public void CalculateAllTargetSpeeds()
    {
        ResetAllSpeedValues();
        CalculateTargetSpeeds(speedCalculationData, RubberBandingType.Normal);
        CalculateRubberedTargetSpeed(RubberBandingType.VerySlow);
        CalculateRubberedTargetSpeed(RubberBandingType.Slow);
        CalculateRubberedTargetSpeed(RubberBandingType.Fast);
        CalculateRubberedTargetSpeed(RubberBandingType.VeryFast);

    }

    void CalculateRubberedTargetSpeed(RubberBandingType rubberType)
    {
        CalculateTargetSpeeds(GetRubberedSpeedData(rubberType), rubberType);
    }

    void ResetAllSpeedValues()
    {
        foreach (Transform child in gameObject.transform)
        {
            MotorBikeWaypoint currentWaypoint = child.GetComponent<MotorBikeWaypoint>();

            currentWaypoint.ResetRubberBandingDict();
        }
    }

    public void CalculateTargetSpeeds(SpeedCalculationData currentSpeedData, RubberBandingType rubberType)
    {
        float maxSpeed = currentSpeedData.maxSpeed;
        float maxAcceleration = currentSpeedData.maxAcceleration;
        float maxBrakingAcceleration = currentSpeedData.maxBrakingAcceleration;
        float maxLateralAcceleration = currentSpeedData.maxLateralAcceleration;


        int count = transform.childCount;

        if (count < 2)
            return;

        List<MotorBikeWaypoint> waypoints = new();

        // Collect waypoints
        for (int i = 0; i < count; i++)
        {
            MotorBikeWaypoint waypoint = transform.GetChild(i).GetComponent<MotorBikeWaypoint>();

            if (waypoint == null)
            {
                Debug.LogWarning("Missing MotorBikeWaypoint on " + transform.GetChild(i).name);
                return;
            }

            waypoints.Add(waypoint);
        }

        float[] speeds = new float[count];

        // STEP 1: Calculate cornering speed
        for (int i = 0; i < count; i++)
        {
            if (!closedLoop && (i == 0 || i == count - 1))
            {
                speeds[i] = maxSpeed;
                continue;
            }

            int previous = (i - 1 + count) % count;
            int next = (i + 1) % count;

            Vector3 a = waypoints[previous].transform.position;
            Vector3 b = waypoints[i].transform.position;
            Vector3 c = waypoints[next].transform.position;

            float radius = CalculateRadius(a, b, c);

            speeds[i] = Mathf.Min(maxSpeed, Mathf.Sqrt(maxLateralAcceleration * radius));
        }

        // STEP 2: Backward pass - braking constraints
        // Repeat for closed loops to propagate braking limits.

        //Foward pass

        int iterations = closedLoop ? count : count;

        for (int iteration = 0; iteration < iterations; iteration++)
        {
            // Backward: braking
            for (int i = count - 2; i >= 0; i--)
                ApplyBrakingConstraint(speeds, waypoints, i, i + 1, currentSpeedData);

            if (closedLoop)
                ApplyBrakingConstraint(speeds, waypoints, count - 1, 0, currentSpeedData);

            // Forward: acceleration
            for (int i = 0; i < count - 1; i++)
                ApplyAccelerationConstraint(speeds, waypoints, i, i + 1, currentSpeedData);

            if (closedLoop)
                ApplyAccelerationConstraint(speeds, waypoints, count - 1, 0, currentSpeedData);
        }

        // STEP 4: Apply calculated speeds and connections

        for (int i = 0; i < count; i++)
        {
            waypoints[i].AddRubberSpeed(speeds[i], rubberType);

            waypoints[i].nextWaypoint = (i < count - 1) ? waypoints[i + 1] : (closedLoop ? waypoints[0] : null);
        }

        Debug.Log("Waypoint speeds calculated!");
    }

    float CalculateRadius(Vector3 a, Vector3 b, Vector3 c)
    {
        float ab = Vector3.Distance(a, b);
        float bc = Vector3.Distance(b, c);
        float ca = Vector3.Distance(c, a);

        float crossMagnitude = Vector3.Cross(b - a, c - a).magnitude;

        // Nearly straight line
        if (crossMagnitude < 0.001f)
            return float.PositiveInfinity;

        return (ab * bc * ca) / (2f * crossMagnitude);
    }

    void ApplyBrakingConstraint(float[] speeds, List<MotorBikeWaypoint> waypoints, int current, int next, SpeedCalculationData speedCalcData)
    {


        float distance = Vector3.Distance(
            waypoints[current].transform.position,
            waypoints[next].transform.position
        );

        float allowedSpeed = Mathf.Sqrt(
            speeds[next] * speeds[next] +
            2f * speedCalcData.maxBrakingAcceleration * distance
        );

        speeds[current] = Mathf.Min(
            speeds[current],
            allowedSpeed
        );
    }

    void ApplyAccelerationConstraint(
        float[] speeds,
        List<MotorBikeWaypoint> waypoints,
        int current,
        int next,
        SpeedCalculationData speedCalcData)
    {
        float distance = Vector3.Distance(
            waypoints[current].transform.position,
            waypoints[next].transform.position
        );

        float allowedSpeed = Mathf.Sqrt(
            speeds[current] * speeds[current] +
            2f * speedCalcData.maxAcceleration * distance
        );

        speeds[next] = Mathf.Min(
            speeds[next],
            allowedSpeed
        );
    }
}

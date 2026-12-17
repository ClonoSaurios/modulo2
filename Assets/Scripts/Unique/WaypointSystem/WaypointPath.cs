using UnityEngine;
using NUnit.Framework;
using System.Collections.Generic;



#if UNITY_EDITOR
using UnityEditor;
#endif

public class WaypointPath : MonoBehaviour
{
    [Header("Path Settings")]
    public bool closedLoop = true;

    [Header("Visualization")]
    public float waypointRadius = 0.5f;
    public float labelHeight = 1.5f;

    List<MotorBikeWaypoint> waypointList;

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
}

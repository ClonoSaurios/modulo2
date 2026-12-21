using UnityEngine;

[System.Serializable]
public struct NavigationData
{
    public MotorBikeWaypoint previousWaypoint;
    public MotorBikeWaypoint nextWaypoint;

    public Vector3 targetPosition;
    public float targetSpeed;
}

public class NavDataComponent : MonoBehaviour
{
    public NavigationData value;

}

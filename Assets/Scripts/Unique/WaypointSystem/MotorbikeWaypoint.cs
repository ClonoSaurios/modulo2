using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


public class MotorBikeWaypoint : MonoBehaviour
{
    public MotorBikeWaypoint nextWaypoint;
    public float targetSpeed;


    [SerializeField]
    Dictionary<RubberBandingType, float> rubberSpeedDict = new Dictionary<RubberBandingType, float>();

    public float GetRubberSpeed(RubberBandingType type)
    {
        return rubberSpeedDict[type];
    }

    public void AddRubberSpeed(float speed, RubberBandingType rubberType)
    {
      
        if (rubberType == RubberBandingType.Normal)
        {
            targetSpeed = speed;
        }
        else
        {

            rubberSpeedDict.Add(rubberType, speed);
        }

    }

    public void ResetRubberBandingDict()
    {
        rubberSpeedDict = new Dictionary<RubberBandingType, float>();
    }

}
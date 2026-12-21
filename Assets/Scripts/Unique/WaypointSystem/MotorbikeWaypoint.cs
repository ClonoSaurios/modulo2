using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;


public class MotorBikeWaypoint : MonoBehaviour
{
    public MotorBikeWaypoint nextWaypoint;
    public float targetSpeed;


    [SerializeField]
    Dictionary<RubberBandingType, float> rubberSpeedDict = new Dictionary<RubberBandingType, float>();

    [Header("Rubber Banding Speeds")]

    public float verySlowSpeed;
    public float slowSpeed;
    public float fastSpeed;
    public float veryFastSpeed;

    private void Awake()
    {
        rubberSpeedDict.Add(RubberBandingType.VerySlow, verySlowSpeed);
        rubberSpeedDict.Add(RubberBandingType.Slow, slowSpeed);
        rubberSpeedDict.Add(RubberBandingType.Fast, fastSpeed);
        rubberSpeedDict.Add(RubberBandingType.VeryFast, veryFastSpeed);

    }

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
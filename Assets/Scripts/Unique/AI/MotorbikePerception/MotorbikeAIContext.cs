using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public struct RivalWithDistance
{
    public Racer rival;
    public float distance;
}

[System.Serializable]
public class MotorbikeAIContext : MonoBehaviour
{
    public AiSOComponent aiSo;
    public MotorBikeController motorBike;
    [SerializeField] List<Racer> rivalRacers;

    public BoostManager boost;

    public void AddRival(Racer currentRacer)
    {
        if (!rivalRacers.Contains(currentRacer))
        {
            rivalRacers.Add(currentRacer);
        }
    }

    public void RemoveRival(Racer currentRacer)
    {
        rivalRacers.Remove(currentRacer);
    }

    //shared data

    public float BoostLevel()
    {
        return boost.GetNormalizedBoost();
    }

    public float NumberOfRivalsNearby()
    {
        return rivalRacers.Count;
    }

    public RivalWithDistance GetClosestRivalWithDistance()
    {
        float minDistance = float.MaxValue;
        RivalWithDistance rivalWithDistance = new RivalWithDistance();

        foreach (Racer currentRacer in rivalRacers)
        {
            float distance = Vector3.Distance(motorBike.transform.position, currentRacer.transform.position);

            if (distance < minDistance)
            {
                rivalWithDistance.rival = currentRacer;
                rivalWithDistance.distance = distance;

                minDistance = distance;
            }
        }
        return rivalWithDistance;
    }

    public Vector3 motorbikePosition()
    {
        return motorBike.transform.position;
    }
    public Vector3 motorbikeForward()
    {
        return motorBike.transform.forward;
    }
}

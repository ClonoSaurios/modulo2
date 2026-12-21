using UnityEngine;

public class RubberBandingManager : Modulo
{
    [SerializeField] RubberbandingStatesSO rubberbandingStatesSO;
    [SerializeField] RubberBandingType currentRubberType;

    [SerializeField] MotorBikeController motorBike;
    [SerializeField] NavDataComponent navDataComponent;

    MotorbikeStat normalStats;

    bool onRubberBanding = false;


    private void Awake()
    {
        normalStats = motorBike.motorbikeStats;
    }

    public override void Execute()
    {
        base.Execute();
        RubberBand();
    }

    void RubberBand()
    {
        if (!onRubberBanding)
        {
            onRubberBanding = true;
            IncreaseControllerStats();
        }
        else
        {
            SwitchTargetToRubberedSpeed();
        }
    }

    void IncreaseControllerStats()
    {
        float rubberBandMultiplier = rubberbandingStatesSO.GetMultiplier(currentRubberType);
        motorBike.motorbikeStats = GetMultipliedStats(rubberBandMultiplier);

    }

    void SwitchTargetToRubberedSpeed()
    {
        navDataComponent.value.targetSpeed = navDataComponent.value.nextWaypoint.GetRubberSpeed(currentRubberType);

    }

    MotorbikeStat GetMultipliedStats(float multiplier)
    {
        MotorbikeStat multipliedMotorbikeStats = normalStats;

        multipliedMotorbikeStats.acceleration *= multiplier;
        multipliedMotorbikeStats.drag *= multiplier;
        multipliedMotorbikeStats.braking *= multiplier;
        multipliedMotorbikeStats.maxSpeed *= multiplier;
        multipliedMotorbikeStats.steeringSpeed *= multiplier;
        multipliedMotorbikeStats.reducedLateralFriction *= multiplier;

        return multipliedMotorbikeStats;
    }

    public void StopRubberbanding()
    {
        ResetControllerStats();
        ResetTargetSpeed();

        onRubberBanding = false;
    }
    void ResetControllerStats()
    {
        motorBike.motorbikeStats = normalStats;
    }

    void ResetTargetSpeed()
    {
        navDataComponent.value.targetSpeed = navDataComponent.value.nextWaypoint.targetSpeed;
    }


}

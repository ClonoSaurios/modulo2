using UnityEngine;

public class NormalRacingBehaviour : MotorBikeAIBehavior
{
    public override float CalculateUtility(MotorbikeAIContext context)
    {
        float utility = 0.2f;
        return utility;
    }

    public override void Execute(MotorbikeAIContext context)
    {

    }
}

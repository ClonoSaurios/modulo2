using System.Collections.Generic;
using UnityEngine;

public class MotorBikeUtilityAI : Modulo, UpdateableCustomRate
{
    public List<MotorBikeAIBehavior> behaviors = new();
    public MotorbikeAIContext context;

    private MotorBikeAIBehavior currentBehavior;

    public override void Execute()
    {
        base.Execute();
        EvaluateBehaviors();
    }

    public void UpdateCustomRate(float rate)
    {
        EvaluateBehaviors();
    }

    void EvaluateBehaviors()
    {
        float highestUtility = 0f;

        MotorBikeAIBehavior bestBehavior = null;

        foreach (var behavior in behaviors)
        {
            float utility = behavior.CalculateUtility(context);
            Debug.Log(behavior.name + ": " + utility);

            if (utility > highestUtility)
            {
                highestUtility = utility;
                bestBehavior = behavior;
            }

        }

        if (bestBehavior != null)
            currentBehavior = bestBehavior;

        currentBehavior?.Execute(context);
    }
}
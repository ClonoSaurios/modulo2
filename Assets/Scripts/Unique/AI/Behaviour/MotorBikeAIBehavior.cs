using UnityEngine;

public abstract class MotorBikeAIBehavior : MonoBehaviour
{
    public abstract float CalculateUtility(MotorbikeAIContext context);

    public abstract void Execute(MotorbikeAIContext context);
}

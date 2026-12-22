using UnityEngine;

public class DefendPositionBehaviour : MotorBikeAIBehavior
{
    public override float CalculateUtility(MotorbikeAIContext context)
    {
        float utility = 0;

        RivalWithDistance currentClosestRival = context.GetClosestRivalWithDistance();

        if (currentClosestRival.rival != null)
        {
            if (IsRivalBehind(currentClosestRival.rival.transform.position, context.motorbikePosition(), context.motorbikeForward()))
            {
                utility = 1;
                float minDist = 30;

                utility = 1 - Mathf.Clamp01(currentClosestRival.distance / minDist);
                utility *= context.aiSo.value.defensiveness;
            }
        }
        return utility;
    }

    public override void Execute(MotorbikeAIContext context)
    {

    }

    bool IsRivalBehind(Vector3 rivalPos, Vector3 ownPos, Vector3 ownForward)
    {
        Vector3 directionToRival = rivalPos - ownPos;
        float dot = Vector3.Dot(ownForward, directionToRival);

        if (dot < 0)
        {
            return true;
        }
        else
        {
            return false;
        }

    }
}

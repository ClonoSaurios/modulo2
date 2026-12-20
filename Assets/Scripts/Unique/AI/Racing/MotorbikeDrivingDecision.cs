using UnityEngine;

public class MotorbikeDrivingDecision : Modulo
{
    [SerializeField] NavDataComponent navData;

    bool FollowRacingLine()
    {
        return true;
    }

    bool OvertakeOpponent()
    {
        return false;
    }
    bool BlockOpponent()
    {
        return false;
    }
}

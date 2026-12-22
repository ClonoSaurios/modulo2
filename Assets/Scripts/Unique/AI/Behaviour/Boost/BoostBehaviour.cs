using Modular.States;
using System;
using UnityEngine;

public class BoostBehaviour : MotorBikeAIBehavior
{
    [SerializeField] StateMachine boostStateMachine;
    [SerializeField] int boostStateIndex;
    public override float CalculateUtility(MotorbikeAIContext context)
    {
        float utility = 0;
        float maxRivals = 3;

        float rivalsNearby = context.NumberOfRivalsNearby();
        if (rivalsNearby < 1)
        {
            return 0;

        }
        else
        {
            rivalsNearby = Mathf.Clamp(rivalsNearby, 0, maxRivals);
            utility = (rivalsNearby / maxRivals);

            utility *= context.BoostLevel();
            utility *= context.aiSo.value.anxiety;

            return utility;
        }

    }

    public override void Execute(MotorbikeAIContext context)
    {
        boostStateMachine.SetCurrentState(boostStateIndex);
    }
}

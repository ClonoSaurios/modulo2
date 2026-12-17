using Modular.States;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
class FloatState
{
    [SerializeField] Vector2 range;
    [SerializeField] State state;

    public bool IsInRange(float value)
    {
        if (value >= range.x && value < range.y)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void EnterState()
    {
        state.EnterState();
    }

    public void ExitState()
    {
        state.ExitState();
    }

    public void InitState()
    {
        state.InitState();
    }

}

public class FloatComponentStateRanges : FloatComponent
{
    [SerializeField] List<FloatState> floatStates;

    FloatState currentFloatState;

    private void Awake()
    {
        foreach (FloatState actualFloatState in floatStates)
        {
            actualFloatState.InitState();
        }
        CheckInitialRange(GetFloatVariable());
    }

    public override void SetFloatVariable(float newFloat)
    {
        base.SetFloatVariable(newFloat);
        CheckRange(newFloat);
    }

    void CheckRange(float value)
    {
        foreach (FloatState actualFloatState in floatStates)
        {
            if (currentFloatState != actualFloatState && actualFloatState.IsInRange(value))
            {
                currentFloatState.ExitState();
                actualFloatState.EnterState();

                currentFloatState = actualFloatState;
            }
        }

    }

    void CheckInitialRange(float value)
    {
        foreach (FloatState actualFloatState in floatStates)
        {
            if (actualFloatState.IsInRange(value))
            {
                actualFloatState.EnterState();
                currentFloatState = actualFloatState;
            }
        }

    }
}

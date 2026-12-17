using Modular.States;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

[System.Serializable]
class SpeedState
{
    [SerializeField]
    Vector2 speedRange;

    [SerializeField]
    State state;
    
    public bool IsSpeedInRange(float speed)
    {
        return speed >= speedRange.x && speed <= speedRange.y;
    }

    public void EnterState()
    {
        state.EnterState();
    }

    public void ExitState()
    {
        state.ExitState();
    }

    public void EnableState()
    {
        state.enabled = true;
    }

    public void DisableState()
    {
        state.enabled = false;
    }

    public void InitializeStates()
    {
        state.InitState();
    }

}

//mañana: Decoplar aceleración de SpeedStateManager
public class SpeedStateManager : Modulo
{
    [SerializeField]
    MotorBikeController motorBikeController;

    [Header("Speed")]

    [SerializeField]
    List<SpeedState> speedStates = new List<SpeedState>();

    [SerializeField]
    FloatEventSO speedFloatEvent;

    [SerializeField]
    FloatReference speedRef;


    float speed;

    SpeedState currentState;

    public override void Execute()
    {
        base.Execute();
        GetSpeed();
        AssignSpeed();
        CheckState();


    }

    private void OnEnable()
    {

        InitAllStates();
        currentState = speedStates[0];
        currentState.EnableState();
        currentState.EnterState();
    }

    void InitAllStates()
    {
        foreach (SpeedState currentSpeedState in speedStates)
        {
            currentSpeedState.InitializeStates();
            currentSpeedState.DisableState();
        }
    }

    void GetSpeed()
    {
        speed = motorBikeController.GetRelativeSpeed();
    }

    void AssignSpeed()
    {
        speedRef.WriteFloatValue(speed);

        if (speedFloatEvent != null)
        {
            speedFloatEvent.RaiseEvent(speed);

        }
    }

    void CheckState()
    {
        foreach (SpeedState newState in speedStates)
        {
            if (newState.IsSpeedInRange(speed))
            {
                if (newState != currentState)
                {
                    currentState.ExitState();
                    currentState.DisableState();

                    newState.EnableState();
                    newState.EnterState();

                    currentState = newState;
                }
            }
        }
    }
}

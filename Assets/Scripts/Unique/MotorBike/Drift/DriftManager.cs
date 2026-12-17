using Modular.States;
using UnityEngine;

public class DriftManager : Modulo
{
    [SerializeField] MotorBikeController motorBikeController;
    [SerializeField] float maxDrift = 180;

    [SerializeField] FloatReference driftValue;

    [Header("States")]

    [SerializeField] Modular.States.StateMachine stateMachine;
    [SerializeField] Modular.States.State idleState;
    [SerializeField] Modular.States.State driftingState;

    Modular.States.State currentState;

    int idleStateIndex;
    int driftingStateIndex;

    private void Awake()
    {
        InitStateMachine();
        currentState = idleState;
    }

    void InitStateMachine()
    {
        idleStateIndex = stateMachine.GetStateIndex(idleState);
        driftingStateIndex = stateMachine.GetStateIndex(driftingState);
    }

    public override void Execute()
    {
        base.Execute();
        GetDriftNormalized();
        CheckDrift();
    }

    void GetDriftNormalized()
    {
        float currentDrift = Mathf.Clamp01(Mathf.Abs(motorBikeController.GetDriftAngle()) / maxDrift);
        driftValue.WriteFloatValue(currentDrift);
    }

    void CheckDrift()
    {
        if (driftValue.GetFloatValue() > 0)
        {
            if (currentState != driftingState)
            {
                StartDrifting();
            }
        }
        else
        {
            if (currentState != idleState)
            {
                StopDrifting();
            }
        }
    }

    public void StartDrifting()
    {
        currentState = driftingState;
        stateMachine.SetCurrentState(driftingStateIndex);
    }

    //Recordar: LLAMAR A STOPDRIFTING cuando salimos del modo drift
    public void StopDrifting()
    {
        currentState = idleState;
        stateMachine.SetCurrentState(idleStateIndex);
    }
}

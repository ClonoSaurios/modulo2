using UnityEngine;
using Modular.States;

public class StateSetStateMachineState : Modulo
{
    [SerializeField]
    StateMachine stateMachine;

    [SerializeField]
    State state;

    int stateIndex;

    private void Start()
    {
        AskForStateIndex(state, stateMachine);
    }

    void AskForStateIndex(State actualState, StateMachine actualStateMachine)
    {
        stateIndex = actualStateMachine.GetStateIndex(actualState);
    }

    public override void Execute()
    {
        base.Execute();
        SetStateMachineState();
    }

    void SetStateMachineState()
    {
        stateMachine.SetCurrentState(stateIndex);
    }
}

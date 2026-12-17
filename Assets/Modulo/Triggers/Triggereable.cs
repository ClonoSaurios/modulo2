using Modular.States;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider
    ))]

public class Triggereable : MonoBehaviour
{

    [SerializeField]
    string tagCollider;

    [SerializeField]
    StateMachine stateMachine;

    [SerializeField]
    State onEnterState;

    [SerializeField]
    State onExitState;

    int enterStateIndex;
    int exitStateIndex;

    private void Awake()
    {
        enterStateIndex = stateMachine.GetStateIndex(onEnterState);
        exitStateIndex = stateMachine.GetStateIndex(onExitState);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagCollider))
        {
            stateMachine.SetCurrentState(enterStateIndex);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(tagCollider))
        {
            stateMachine.SetCurrentState(exitStateIndex);
        }
    }
}

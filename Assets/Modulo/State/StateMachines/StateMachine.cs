namespace Modular.States
{
    using UnityEngine;
    using System.Collections.Generic;

    public class StateMachine : MonoBehaviour
    {
        [Header("Estados que contempla esta máquina en particular:")]
        [SerializeField]
        private List<State> States;

        private State currentState;

        [SerializeField]
        private string StateMachineName;

        [Header("Index del estado actual y en el que iniciará cuando se le dé a enable")]
        [SerializeField]
        private int actualStateNumber;

        private void OnEnable()
        {
            UpdateState();
        }

        private void OnDisable()
        {
            ExitCurrentState();
        }

        void Awake()
        {
            InitAllStates();
        }

        void InitAllStates()
        {
            foreach (State actualState in States)
            {
                actualState.InitState();
            }
        }

        public void SetCurrentState(int stateIndex)
        {

                if (States[stateIndex] != null)
                {
                    if (currentState != null)
                    {

                        currentState.ExitState();
                    }
                    currentState = States[stateIndex];
                    currentState.EnterState();

                    actualStateNumber = stateIndex;
                }
                else
                {
                    print("El state index de la máquina de estado: " + StateMachineName + " ubicada en: " + gameObject.name + " está fuera del array");
                }

        }

        public void SetActualStateNumber(int stateIndex) //necesitás llamar a UpdateState() inmediatamente después
        {
            actualStateNumber = stateIndex;
        }

        public int GetStateIndex(State state)
        {
            int i = 0;

            foreach (State actualState in States)
            {
                if (actualState.Equals(state))
                {
                    return i;
                }
                i++;
            }
            Debug.Log("No existe el State: " + state.name + " para la StateMachine: " + this.name);
            return 0;
        }

        public void UpdateState()
        {
            SetCurrentState(actualStateNumber);
        }

        public void ExitCurrentState()
        {
            currentState.ExitState();
        }
        public void IncrementCurrentStateNumber()
        {
            int incrementedStateIndex = actualStateNumber + 1;

            if (incrementedStateIndex >= States.Capacity)
            {
                incrementedStateIndex = 0; //back a default
            }

            actualStateNumber = incrementedStateIndex;
        }
    }
}




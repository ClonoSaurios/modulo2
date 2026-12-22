namespace Modular.States
{
    using UnityEngine;
    using System.Collections.Generic;

    [System.Serializable]
    //[SerializeField]
    public class State : MonoBehaviour
    {
        [SerializeField]
        private List<MonoBehaviour> StateMonoBehaviours;

        [SerializeField]
        private ModuloEvent OnStateEnter;

        [SerializeField]
        private ModuloEvent OnStateExit;

        [SerializeField]
        private string stateName;

        [SerializeField]
        private string stateInfo;

        void InitializeModuloEvents()
        {
            OnStateEnter.InitializeEvent();
            OnStateExit.InitializeEvent();
        }

        public void InitState()
        {
            InitializeModuloEvents();
            SetMonoEnabled(false);
        }
        public void EnterState()
        {
            SetMonoEnabled(true);
            OnStateEnter.CallModuloEvent();
        }

        public void ExitState()
        {
            OnStateExit.CallModuloEvent();
            SetMonoEnabled(false);
        }

        public void AppendMonoBehaviour(MonoBehaviour appendedMono)
        {
            StateMonoBehaviours.Add(appendedMono);
        }

        void SetMonoEnabled(bool setterValue) //esta función parsea por todos los monobehaviours de un estado y los activa y desactiva según el settervalue que le pases
        {
            foreach (MonoBehaviour actualMono in StateMonoBehaviours)
            {
                if (actualMono!= null) //esto previene un nullReference que NO SÉ POR QUÉ SE PRODUCE PERO LO PREVIENE (si hay quilombo borrar este if que funciona igual)
                {
                    actualMono.enabled = setterValue;

                }
            }
        }

    }

}


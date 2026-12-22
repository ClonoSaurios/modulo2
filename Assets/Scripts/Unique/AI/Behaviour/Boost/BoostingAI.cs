using UnityEngine;

public class BoostingAI : Modulo
{
    [SerializeField] BoostManager boostManager;
    [SerializeField] ModuloEvent drainedBoostEvent;
    public override void Execute()
    {
        base.Execute();
        Boosting();
    }

    private void Awake()
    {
        drainedBoostEvent.InitializeEvent();
    }
    void Boosting()
    {
        float boostAmount = boostManager.GetCurrentBoost();
        boostManager.SubstractBoost(Time.fixedDeltaTime);

        if (boostAmount <= 0)
        {
            drainedBoostEvent.CallModuloEvent();
        }
    }
}

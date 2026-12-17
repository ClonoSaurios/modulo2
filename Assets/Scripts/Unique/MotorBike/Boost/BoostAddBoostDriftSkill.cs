using UnityEngine;

public class BoostAddBoostDriftSkill : Modulo
{
    [SerializeField] float multiplier = 0.2f;
    [SerializeField] FloatReference driftNormalized;

    [SerializeField] BoostManager boostManager;

    public override void Execute()
    {
        base.Execute();
        AddBoostWithDrift();
    }

    void AddBoostWithDrift()
    {
        float currentDrift = driftNormalized.GetFloatValue();
        float addedBoost = currentDrift * multiplier;

        boostManager.AddBoost(addedBoost * Time.fixedDeltaTime);

    }
}

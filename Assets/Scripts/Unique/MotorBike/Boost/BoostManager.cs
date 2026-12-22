using System.Collections;
using UnityEngine;

public class BoostManager : MonoBehaviour
{

    [SerializeField] float boostTime;
    [SerializeField] float boostToAddPerSecond;

    [SerializeField] float boostRechargeTime;

    [SerializeField] FloatEventSO boostNormalizedEvent;

    float boostTimeLimit;

    private void OnEnable()
    {
        boostTimeLimit = boostTime;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    public IEnumerator boostRecharge()
    {
        if (boostTime < boostTimeLimit)
        {
            yield return new WaitForSeconds(boostRechargeTime);
            AddBoost(boostToAddPerSecond);
            StartCoroutine(boostRecharge());
        }
        else
        {
            boostTime = boostTimeLimit;
            StopAllCoroutines();
        }
        
    }

    void ClampBoost()
    {
        boostTime = Mathf.Clamp(boostTime, 0, boostTimeLimit);
    }
    public float GetCurrentBoost()
    {
        return boostTime;
    }

    public void SubstractBoost(float boostToSubtract)
    {
        boostTime -= boostToSubtract;
        ClampBoost();
        UpdateNormalizedBoost();

    }
    public void AddBoost(float boostToAdd)
    {
        boostTime += boostToAdd;
        ClampBoost();
        UpdateNormalizedBoost();
    }
    public void TriggerRecharge()
    {
        StartCoroutine(boostRecharge());
    }

    public void StopRecharge()
    {
        StopAllCoroutines();
    }

    void UpdateNormalizedBoost()
    {
        float normalizedBoost = Mathf.Clamp01(boostTime / boostTimeLimit);

        if (boostNormalizedEvent != null)
        {
            boostNormalizedEvent.RaiseEvent(normalizedBoost);

        }
    }

    public float GetNormalizedBoost()
    {
        return boostTime / boostTimeLimit;
    }

}

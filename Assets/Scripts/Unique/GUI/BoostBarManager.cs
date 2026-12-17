using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class BoostBarManager : Modulo
{

    [Header("UI Elements")]
    [SerializeField] Image emptyImage;
    [SerializeField] Image fullImage;

    [SerializeField] RectMask2D boostMask;
    float paddingMin = -360;
    float paddingMax = 100;

    [Header("External References")]
    [SerializeField] FloatReference boostRef;

    public override void Execute()
    {
        base.Execute();

        UpdateBoost();
    }

    void UpdateBoost()
    {
        float currentBoost = boostRef.GetFloatValue();

        float currentPadding = Mathf.Lerp(paddingMax, paddingMin, currentBoost);

        Vector4 newPadding = new Vector4(0, 0, currentPadding, 0);
        boostMask.padding = newPadding;
    }
}

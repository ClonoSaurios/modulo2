using UnityEngine;

[CreateAssetMenu(fileName = "HiteablesMaterialListSO", menuName = "Scriptable Objects/HiteablesMaterialListSO")]

public class HiteablesMaterialListSO : ScriptableObject
{
    [SerializeField]
    HiteableMaterialSO[] hiteableMaterialArraySO;


    public void CheckIfHitted(PhysicsMaterial actualMaterial, Vector3 vector3Ref)
    {
        Debug.Log("Checking if hitted");
        HiteableMaterialSO actualHiteable = GetActualHitteable(actualMaterial);
        actualHiteable.SpawnPool(vector3Ref);

    }

    HiteableMaterialSO GetActualHitteable(PhysicsMaterial actualMaterial)
    {
        foreach (HiteableMaterialSO actualHitteable in hiteableMaterialArraySO)
        {
            if (actualHitteable.isMaterial(actualMaterial))
            {
                return actualHitteable;
            }
        }
        return new HiteableMaterialSO();
    }

}

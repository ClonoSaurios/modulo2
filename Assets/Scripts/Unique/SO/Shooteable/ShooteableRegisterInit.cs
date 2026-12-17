using UnityEngine;

public class ShooteableRegisterInit : MonoBehaviour
{
    [SerializeField] ShooteableRegisterSO[] shooteableRegisterSOs;

    private void Awake()
    {
        foreach (ShooteableRegisterSO shooteableSo in shooteableRegisterSOs)
        {
            shooteableSo.InitShooteableRegister();
        }
    }
}

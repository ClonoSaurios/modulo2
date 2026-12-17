using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="ShooteableRegisterSO", menuName = "Scriptable Objects/Overcharjed/ShooteableRegisterSO")]
public class ShooteableRegisterSO : ScriptableObject
{
    public List<Shooteable> shooteables;

    public void InitShooteableRegister()
    {
        shooteables = new List<Shooteable>();
    }

    public void AddShooteable(Shooteable shooteable)
    {
        shooteables.Add(shooteable);
    }

    public void RemoveShooteable(Shooteable shooteable)
    {
        shooteables.Remove(shooteable);
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DespawnPooledObject : Modulo
{
    [SerializeField]
    public PooleableObject objectToDespawn;
    public override void Execute()
    {
        base.Execute();
        objectToDespawn.DespawnObject();
    }
}

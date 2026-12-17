using UnityEngine;

public class PoolObject : Modulo
{
    [SerializeField]
    ObjectPoolSO objectPoolSO;

    [SerializeField]
    TransformReference trToPoolObjectTo;

    PooleableObject pooleableObjectScript;

    public override void Execute()
    {
        base.Execute();
        SpawnPoolObject();
    }

    void SpawnPoolObject()
    {
        pooleableObjectScript = objectPoolSO.GetLastPooleableObject();
        objectPoolSO.PoolObject(trToPoolObjectTo.GetTransformValue().position, trToPoolObjectTo.GetTransformValue().rotation);
    }

    public void DespawnPoolObject()
    {
        pooleableObjectScript.DespawnObject();
    }
}

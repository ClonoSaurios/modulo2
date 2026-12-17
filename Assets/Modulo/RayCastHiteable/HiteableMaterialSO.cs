using UnityEngine;

[CreateAssetMenu(fileName = "HiteableMaterialSO", menuName = "Scriptable Objects/HiteableMaterialSO")]
public class HiteableMaterialSO : ScriptableObject
{
    [SerializeField]
    PhysicsMaterial physicMaterial;

    [SerializeField]
    ObjectPoolSO objectPool;

    public bool isMaterial(PhysicsMaterial actualPhysicMaterial)
    {
        if (actualPhysicMaterial.Equals (physicMaterial))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void SpawnPool(Vector3 spawnPos)
    {
        objectPool.PoolObject(spawnPos, Quaternion.Euler(Vector3.zero));
    }

}

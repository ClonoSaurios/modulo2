using UnityEngine;

public class PooleableObject : MonoBehaviour
{
    [SerializeField]
    ObjectPoolSO objectPoolSO;

    int currentObjectID;

    [SerializeField]
    ModuloEvent onSpawned;

    [SerializeField]
    ModuloEvent onDespawned;

    private void Awake()
    {
        onSpawned.InitializeEvent();
        onDespawned.InitializeEvent();
    }

    public void SetCurrentObjectID(int id)
    {
        currentObjectID = id; //seteamos el id en la PoolList
    }

    public void SpawnObject()
    {
        onSpawned.CallModuloEvent();
    }

    public void DespawnObject()
    {
        objectPoolSO.DespawnObject(currentObjectID);
        onDespawned.CallModuloEvent();
        gameObject.SetActive(false);
    }

}

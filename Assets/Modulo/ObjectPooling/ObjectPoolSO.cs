using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ObjectPoolSO", menuName = "Scriptable Objects/ObjectPoolSO")]
public class ObjectPoolSO : ScriptableObject
{
    [SerializeField]
    GameObject gameObjectToPool;

    [SerializeField]
    int maxAmount;

    [SerializeField]
    int currentPoolId;

    List<PooleableObject> poolList;

    public void InitPool()
    {
        currentPoolId = 0;

        poolList = new List<PooleableObject>();

        for (int i =0; i <= maxAmount; i++)
        {
            poolList.Add(Instantiate(gameObjectToPool).GetComponent<PooleableObject>());
            poolList[i].gameObject.SetActive(false);
        }
    }

    public void PoolObject(Vector3 posToPool, Quaternion rotationToPool)
    {
        
        poolList[currentPoolId].transform.position = posToPool;
        poolList[currentPoolId].transform.rotation = rotationToPool;
        poolList[currentPoolId].gameObject.SetActive(true);
        poolList[currentPoolId].SpawnObject();

        IncrementCurrentAmount();
    }

    public void DespawnObject(int objId)
    {
        poolList[objId].gameObject.SetActive(false);
    }

    public PooleableObject GetLastPooleableObject()
    {
        return poolList[currentPoolId];
    }

    void IncrementCurrentAmount()
    {
        currentPoolId++;

        if (currentPoolId > maxAmount)
        {
            currentPoolId = 0;
        }
    }

    public int GetCurrentID()
    {
        return currentPoolId;
    }

    public int GetMaxAmount()
    {
        return maxAmount;
    }

}
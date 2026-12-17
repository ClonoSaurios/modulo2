
using UnityEngine;

public class InitializePools : MonoBehaviour
{
    [SerializeField]
    ObjectPoolSO[] ObjectsPoolSOToInitiate;

    private void Awake()
    {
        foreach (ObjectPoolSO actualObjectPoolSO in ObjectsPoolSOToInitiate)
        {
            actualObjectPoolSO.InitPool();
        }
    }

}

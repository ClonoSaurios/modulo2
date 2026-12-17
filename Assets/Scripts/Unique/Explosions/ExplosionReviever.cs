using UnityEngine;

public class ExplosionReviever : MonoBehaviour
{
    [SerializeField] ModuloEvent onExplode;
    [SerializeField] Modulo onExplodeModulo;

    private void Awake()
    {
        onExplode.InitializeEvent();
    }
    public void OnExplosion(ExplosionData explosionData)
    {
        onExplode.CallModuloEvent();
        onExplodeModulo.Execute();
    }
}

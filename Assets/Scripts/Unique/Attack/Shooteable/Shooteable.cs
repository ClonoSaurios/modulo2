using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class Shooteable : MonoBehaviour
{
    [SerializeField] ShooteableRegisterSO shooteableRegisterSO;
    [SerializeField] HealthComponent health;
    [SerializeField] FloatReference damageRecieved;

    bool active;

    private void OnEnable()
    {
        shooteableRegisterSO.AddShooteable(this);
        active = true;
    }

    private void OnDisable()
    {
        shooteableRegisterSO.RemoveShooteable(this);
        active = false;
    }

    private void Start()
    {
        shooteableRegisterSO.AddShooteable(this);
        active = true;
    }

    public void OnDamaged(float damage)
    {
        if (active)
        {
            damageRecieved.WriteFloatValue(damage);
            health.TakeDamage(damage);

        }
    }

}

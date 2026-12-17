using UnityEngine;

public class HealthBase : MonoBehaviour, IDamageable
{
    [SerializeField]
    FloatReference health;

    [SerializeField]
    ModuloEvent onDamage;

    [SerializeField]
    ModuloEvent onAddedHealth;

    [SerializeField]
    ModuloEvent onDeath;

    [SerializeField]
    Vector2 healthLimits = new Vector2(0, 100);

    void Awake()
    {
        onDamage.InitializeEvent();
        onAddedHealth.InitializeEvent();
        onDeath.InitializeEvent();
    }

    public void TakeDamage(float damage)
    {
        float healthActual = health.GetFloatValue();
        float newHealth = healthActual - damage;

        newHealth = Mathf.Clamp(newHealth, healthLimits.x, healthLimits.y);

        health.WriteFloatValue(newHealth);

        onDamage.CallModuloEvent();

        if (newHealth <= 0)
        {
            onDeath.CallModuloEvent();
        }

    }

    public void AddHealth(float healthToAdd)
    {
        float newHealth = health.GetFloatValue() + healthToAdd;
        newHealth = Mathf.Clamp(newHealth, healthLimits.x, healthLimits.y);
        health.WriteFloatValue(newHealth);

        onAddedHealth.CallModuloEvent();
    }

    public void RestoreHealth()
    {
        float newHealth = healthLimits.y;
        health.WriteFloatValue(newHealth);
    }

}

using UnityEngine;

public class HealthComponent : MonoBehaviour, IDamageable
{
    [SerializeField]
    FloatReference healthFloat;

    [SerializeField]
    float health;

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
        health = healthFloat.GetFloatValue();
        InitEvents();
    }

    void InitEvents()
    {
        onDamage.InitializeEvent();
        onAddedHealth.InitializeEvent();
        onDeath.InitializeEvent();
    }

    public void TakeDamage(float damage)
    {
        health = health - damage;

        health = Mathf.Clamp(health, healthLimits.x, healthLimits.y);
        onDamage.CallModuloEvent();

        if (health <= 0)
        {
            onDeath.CallModuloEvent();
        }
    }

    public void AddHealth(float healthToAdd)
    {
        health += healthToAdd;
        health = Mathf.Clamp(health, healthLimits.x, healthLimits.y);

        onAddedHealth.CallModuloEvent();
    }

    public void RestoreHealth()
    {
        health = healthLimits.y;
    }

}


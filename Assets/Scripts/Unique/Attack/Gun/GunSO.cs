using UnityEngine;

public enum gunFiringType
{
    Normal,
    Automatic,
    Special,
    Throwable
}

[CreateAssetMenu(fileName = "GunSO", menuName = "Scriptable Objects/Overcharjed/GunSO")]
public class GunSO : ScriptableObject
{
    public AudioClip[] shotsSfx;

    public float ammo;
    public float damage;
    public float distance;
    public float reloadTime;

    public gunFiringType firingType;

    public ObjectPoolSO fireParticlePool;

    public virtual void SpecialFire(Transform originFire, Shooteable targetShooteable)
    {

    }

    public AudioClip GetRandomAudioClip()
    {
        int randomIndex = Random.Range(0, shotsSfx.Length);
        return shotsSfx[randomIndex];
    }
}

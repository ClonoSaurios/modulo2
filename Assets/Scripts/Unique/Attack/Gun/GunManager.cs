using System.Collections;
using UnityEngine;

public class GunManager : Modulo
{
    [Header("Gun Data")]
    [SerializeField] GunSO currentGun;
    [SerializeField] Transform gunOrigin;
    [SerializeField] AudioSource gunAudioSource;

    [Header("Target Attributes")]
    [SerializeField] ShooteableReference shooteableTarget;

    [Header("Current Gun Data")]
    [SerializeField] float currentAmmo;


    public override void Execute()
    {
        base.Execute();

        if (shooteableTarget.GetShooteableValue() != null)
        {
            if (currentAmmo > 0)
            {
                GunInput();
            }

        }
    }

    private void Awake()
    {
        UpdateGun();
    }

    void UpdateGun()
    {
        currentAmmo = currentGun.ammo;

    }

    void GunInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }

    void Fire()
    {

        switch (currentGun.firingType)
        {
            case gunFiringType.Normal:
                NormalFire();
                break;

        }

        if (currentAmmo < 1)
        {
            Reload();
        }
    }

    void NormalFire()
    {
        currentGun.fireParticlePool.PoolObject(gunOrigin.position, gunOrigin.rotation);
        gunAudioSource.clip = currentGun.GetRandomAudioClip();
        gunAudioSource.Play();

        shooteableTarget.GetShooteableValue().OnDamaged(currentGun.damage);
        currentAmmo--;
    }

    void Reload()
    {
        StartCoroutine(ReloadTimer());
    }

    IEnumerator ReloadTimer()
    {
        yield return new WaitForSeconds(currentGun.reloadTime);
        currentAmmo = currentGun.ammo;
    }
}

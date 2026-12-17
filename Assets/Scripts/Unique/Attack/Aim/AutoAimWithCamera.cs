using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

public class AimTarget
{
    public Shooteable shooteable;

    public Vector3 screenPosition;

    public void SetShooteable(Shooteable newShooteable)
    {
        shooteable = newShooteable;
    }

    public void SetScreenPosition(Camera cam)
    {
        screenPosition = cam.WorldToScreenPoint(shooteable.transform.position);
    }
}

public class AutoAimWithCamera : Modulo, UpdateableCustomRate
{    
    [SerializeField] Camera cam;

    [Header("Detection")]

    [SerializeField] ShooteableRegisterSO shooteableRegisterSO;
    [SerializeField] List<Shooteable> shooteablesInRange = new List<Shooteable>();
    [SerializeField] LayerMask obstacleMask;


    [Header("Aiming")]
    [SerializeField] private float snapSpeed = 15f;
    [SerializeField] UnityEngine.UI.Image aimReticle;
    [SerializeField] ShooteableReference currentShooteableToShoot;


    List<AimTarget> currentTargetsToAim;

    Vector2 currentAimPosition;
    Plane[] planes;

    public override void Execute()
    {
        Aim();
    }

    void Aim()
    {
        currentTargetsToAim = GetAimTargetsForShooteables(shooteablesInRange);
        AimTarget target = GetClosestTarget(currentTargetsToAim, Input.mousePosition);

        currentAimPosition = new Vector2(Input.mousePosition.x, Input.mousePosition.y);

        if (target != null) 
        {
            currentShooteableToShoot.WriteShooteableValue(target.shooteable);
            currentAimPosition = target.screenPosition;
        }
        else
        {
            currentShooteableToShoot.WriteShooteableValue(null);
        }


        aimReticle.rectTransform.position = currentAimPosition;


    }

    public void SearchTargers()
    {
        shooteablesInRange = GetAllVisibleShooteable();

    }

     List<Shooteable> GetAllVisibleShooteable()
    {
        List<Shooteable> shooteables = shooteableRegisterSO.shooteables;
        List<Shooteable> shooteablesVisible = new List<Shooteable>();

        planes = GeometryUtility.CalculateFrustumPlanes(cam);

        if (planes == null)
        {
            return null;
        }

        foreach (Shooteable shooteable in shooteables)
        {

            if (shooteable == null)
                continue;

            if (GeometryUtility.TestPlanesAABB(planes, shooteable.GetComponent<Renderer>().bounds))
            {
                if (IsShooteableVisible(shooteable, cam.transform))
                {
                    shooteablesVisible.Add(shooteable);
                }
            }
        }

        return shooteablesVisible;
    }

    List<AimTarget> GetAimTargetsForShooteables(List<Shooteable> shooteables)
    {
        List<AimTarget> newAimTargetList = new List<AimTarget>();

        foreach (Shooteable shooteableCurrent in shooteables)
        {
            newAimTargetList.Add(NewAimTargetOnScreen(cam, shooteableCurrent));
        }

        return newAimTargetList;
    }

    public AimTarget GetClosestTarget(List<AimTarget> targets, Vector2 mousePosition)
    {
        AimTarget closestTarget = null;
        float closestDistance = float.MaxValue;

        foreach (AimTarget target in targets)
        {
            float distance = Vector2.Distance(mousePosition, target.screenPosition);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = target;
            }
        }

        return closestTarget;
    }

    AimTarget NewAimTargetOnScreen(Camera cam, Shooteable currentShooteable)
    {
        AimTarget newTarget = new AimTarget();
        newTarget.SetShooteable(currentShooteable);
        newTarget.SetScreenPosition(cam);

        return newTarget;
    }
    public bool IsShooteableVisible(Shooteable currentShooteable, Transform originTr)
    {
        Vector3 origin = originTr.transform.position;
        Vector3 target = currentShooteable.transform.position;

        Vector3 direction = target - origin;

        float distance = direction.magnitude;

        if (Physics.Raycast(origin, direction.normalized, out RaycastHit hit, distance, obstacleMask))
        {
            return false;
        }

        return true;
    }

    public void UpdateCustomRate(float rate)
    {
        SearchTargers();
    }
}

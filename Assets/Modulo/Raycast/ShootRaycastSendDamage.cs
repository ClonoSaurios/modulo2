using UnityEngine;

public class ShootRaycastSendDamage : Modulo
{
    [SerializeField]
    FloatReference damage;

    [SerializeField]
    FloatReference distanceRayFloat;

    public TransformReference rayOriginTR;

    public override void Execute()
    {
        base.Execute();
        ShootRay();

    }

    void ShootRay()
    {
        Ray ray = new Ray(rayOriginTR.GetTransformValue().position, rayOriginTR.GetTransformValue().forward);

        if (Physics.Raycast(ray, out RaycastHit hit, distanceRayFloat.GetFloatValue()))
        {
            if (hit.collider.GetComponent<IDamageable>() != null)
            {
                hit.collider.GetComponent<IDamageable>().TakeDamage(damage.GetFloatValue());
            }
        }
    }

    public override string ToString()
    {
        return "ShootRaycastSendDamage";
    }

}

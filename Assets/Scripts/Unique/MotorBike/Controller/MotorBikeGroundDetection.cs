using UnityEngine;

public class MotorBikeGroundDetection : Modulo
{
    [SerializeField]
    LayerMask groundMask;

    [SerializeField]
    Transform bikeVisual;

    [SerializeField]
    Transform frontTr;

    [SerializeField]
    Transform rearTr;

    [SerializeField]
    float distance;

    float alignmentSpeed = 1f;

    RaycastHit frontHit;

    RaycastHit rearHit;

    Vector3 groundNormal;
    Vector3 groundForward;

    Quaternion targetRotation;

    bool grounded;

    public override void Execute()
    {
        base.Execute();
        GroundDetection();
    }

    void GroundDetection()
    {
        frontHit = GetRaycastDownFromTransform(frontTr);
        rearHit  = GetRaycastDownFromTransform (rearTr);


        bool frontGrounded = IsRaycastHit(frontTr);
        bool rearGrounded = IsRaycastHit(rearTr);

        grounded = frontGrounded && rearGrounded;

        if (grounded)
        {
            GetGroundOrientation();
            GetMotorbikeOrientation();
            RotateTowardsTargetRotation();
        }

    }

    void GetGroundOrientation()
    {
        groundNormal = (frontHit.normal + rearHit.normal).normalized;
    }

    void GetMotorbikeOrientation()
    {
        groundForward = Vector3.ProjectOnPlane(transform.forward, groundNormal).normalized;
        targetRotation = Quaternion.LookRotation(groundForward, groundNormal);
    }

    void RotateTowardsTargetRotation()
    {
        bikeVisual.rotation = Quaternion.Slerp(bikeVisual.rotation, targetRotation, alignmentSpeed * Time.fixedDeltaTime);
    }

    RaycastHit GetRaycastDownFromTransform(Transform t)
    {
        RaycastHit hitActual;

        Vector3 down = t.TransformDirection(Vector3.down);
        Physics.Raycast(t.position, down, out hitActual, distance, groundMask);

        return hitActual;
    }

    bool IsRaycastHit(Transform t)
    {
        Vector3 down = t.TransformDirection(Vector3.down);
        return Physics.Raycast(t.position, down, distance, groundMask);
    }
}

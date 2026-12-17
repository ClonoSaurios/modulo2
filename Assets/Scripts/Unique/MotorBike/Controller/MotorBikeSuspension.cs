using System;
using UnityEngine;

public class MotorBikeSuspension : Modulo
{
    [SerializeField] Rigidbody rb;

    [SerializeField] float rayStartHeight = 0.5f;
    [SerializeField] float rayLength = 2;
    [SerializeField] float rotationSpeed = 180;

    [SerializeField] Transform rearRay;
    [SerializeField] Transform frontRay;

    [SerializeField] LayerMask groundLayers;

    public override void Execute()
    {
        base.Execute();
        ApplySuspension();

    }
    void ApplySuspension()
    {

        Vector3 frontOrigin = frontRay.position + Vector3.up * rayStartHeight;
        Vector3 rearOrigin = rearRay.position + Vector3.up * rayStartHeight;

        bool frontGrounded = Physics.Raycast(frontOrigin, Vector3.down, out RaycastHit frontHit, rayLength,groundLayers);
        bool rearGrounded = Physics.Raycast(rearOrigin, Vector3.down,out RaycastHit rearHit, rayLength, groundLayers);

        // Require both points to detect the ground.
        if (!frontGrounded || !rearGrounded)
            return;

        // Calculate terrain direction.
        Vector3 groundForward = (frontHit.point - rearHit.point).normalized;

        // Calculate desired bike orientation.
        Quaternion targetRotation = Quaternion.LookRotation(groundForward, Vector3.up);


        // Smoothly rotate the Rigidbody.
        Quaternion newRotation = Quaternion.RotateTowards(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(newRotation);
    }

}

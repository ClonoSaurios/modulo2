using UnityEngine;

public class CameraFollowBike : MonoBehaviour
{
    public Transform target;

    public Vector3 offset = new Vector3(0, 3, -7);

    public float followSpeed = 5f;
    public float rotationSpeed = 5f;
    public float cameraLean = 5f;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition =
            target.position + target.TransformDirection(offset);

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            Time.deltaTime * followSpeed
        );

        Quaternion targetRotation = Quaternion.LookRotation(
            target.position + target.forward * 5f -
            transform.position
        );

        float lean = -Input.GetAxis("Horizontal") * cameraLean;

        targetRotation *= Quaternion.Euler(0f, 0f, lean);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * rotationSpeed
        );
    }
}
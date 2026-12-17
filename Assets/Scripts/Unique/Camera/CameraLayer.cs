using UnityEngine;

public class CameraLayer : MonoBehaviour
{

    [HideInInspector] public Vector3 positionOffset;
    [HideInInspector] public Vector3 rotationOffset;

    public virtual void ExecuteLayer()
    {

    }

    public virtual Vector3 GetPosOffset()
    {
        return positionOffset;
    }

    public virtual Vector3 GetRotOffset()
    {
        return rotationOffset;
    }
}

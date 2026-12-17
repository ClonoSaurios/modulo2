using UnityEngine;

public class CameraFollowMotorbike : Modulo
{
    [SerializeField]
    Transform rigTr;

    [SerializeField]
    Transform motorbikeTr;

    [SerializeField]
    float speedRot;

    [SerializeField]
    float speedPos;

    public override void Execute()
    {
        base.Execute();
        FollowBike();
    }
    void FollowBike()
    {
        //Vector3 targetPos = Vector3.Lerp(rigTr.position, motorbikeTr.position, speedPos * Time.deltaTime);
        //Quaternion targetRot = Quaternion.Lerp(rigTr.rotation, motorbikeTr.rotation, speedRot * Time.deltaTime);

        rigTr.position = motorbikeTr.position;
        rigTr.rotation = motorbikeTr.rotation;

    }

}

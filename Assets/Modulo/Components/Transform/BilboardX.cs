using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BilboardX : Modulo
{
    [SerializeField]
    Transform cam;

    [SerializeField]
    Transform tr;
    public override void Execute()
    {
        base.Execute();
        tr.LookAt(cam.position - cam.forward);

        Vector3 newRot = new Vector3 (0, tr.rotation.eulerAngles.y, 0);
        tr.rotation = Quaternion.Euler(newRot);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bilboard : Modulo
{
    [SerializeField]
    Transform cam;

    [SerializeField]
    Transform tr;
    public override void Execute()
    {
        base.Execute();
        tr.LookAt(cam.position - cam.forward);
    }
}

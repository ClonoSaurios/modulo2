using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnPause : Modulo   
{
    public override void Execute()
    {
        base.Execute();
        Time.timeScale = 1.0f;
    }
}

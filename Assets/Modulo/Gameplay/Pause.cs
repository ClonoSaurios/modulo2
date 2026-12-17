using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pause : Modulo
{

    public override void Execute()
    {
        base.Execute();

        Time.timeScale = 0;
    }

}

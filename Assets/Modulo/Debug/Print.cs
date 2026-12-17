using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Print : Modulo
{
    [SerializeField]
    string textToPrint;

    
    public override void Execute()
    {
        base.Execute();
        print(textToPrint);

    }

    public override string ToString()
    {
        return "Print";
    }
}

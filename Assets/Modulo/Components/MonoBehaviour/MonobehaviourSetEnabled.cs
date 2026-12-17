using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonobehaviourSetEnabled : MonobehaviourBase
{
    [SerializeField]
    bool enabledValue;

    public override void Execute()
    {
        base.Execute();
        monoToModify.enabled = enabledValue;
    }
}

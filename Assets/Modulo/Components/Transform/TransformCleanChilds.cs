using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformCleanChilds : TransformBase
{

    public override void Execute()
    {
        base.Execute();
        CleanTransformChilds(trToModify.GetTransformValue());
    }

    void CleanTransformChilds(Transform trToClean)
    {
        foreach (Transform childTr in trToClean)
        {
            DestroyImmediate(childTr.gameObject);
        }

        //nos aseguramos que SÍ se limpie el transform
        if (trToClean.childCount > 0)
        {
            CleanTransformChilds(trToClean);
        }

    }
}

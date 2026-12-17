using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextMeshSetLastPage : Modulo
{
    [SerializeField]
    TextMeshProUGUI actualTextMesh;

    

    public override void Execute()
    {
        base.Execute();
        int lastPage = actualTextMesh.textInfo.pageCount;

        actualTextMesh.pageToDisplay = lastPage;
    }
}

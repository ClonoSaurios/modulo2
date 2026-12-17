using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TextMeshProIncrementPage : Modulo
{
    [SerializeField]
    TextMeshProUGUI actualTextMesh;

    [SerializeField]
    int increment;

    [SerializeField]
    ModuloEvent onTurnedPage;

    private void Awake()
    {
        onTurnedPage.InitializeEvent();
    }

    public override void Execute()
    {
        base.Execute();

        onTurnedPage.CallModuloEvent();
        actualTextMesh.pageToDisplay = actualTextMesh.pageToDisplay + increment;
        actualTextMesh.pageToDisplay = Mathf.Clamp(actualTextMesh.pageToDisplay, 0, actualTextMesh.textInfo.pageCount);
    }
}

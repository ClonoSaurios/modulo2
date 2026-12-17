using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrayableGUIElements : Modulo
{
    [SerializeField]
    Transform centerPoint;

    [SerializeField]
    GameObject elementToInstantiate;

    GameObject[] elementsArray;

    [SerializeField]
    IntReference elementsActualAmount;

    int size;

    private void Awake()
    {
        InitList();
    }

    public override void Execute()
    {
        base.Execute();
    }

    public void InitList()
    {
        elementToInstantiate.SetActive(true);

        size = elementsActualAmount.GetIntValue()+1;

        elementsArray = new GameObject[size];

        for (int i = 0; i <= size; i++)
        {
            elementsArray[i] = Instantiate(elementToInstantiate, transform);
        }

        elementToInstantiate.SetActive(false);

    }
}

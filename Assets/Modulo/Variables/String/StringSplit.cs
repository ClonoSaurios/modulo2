using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StringSplit : Modulo
{
    [SerializeField]
    StringReference stringToSplit;

    [SerializeField]
    StringListReference splittedListReference;

    List<string> splittedList = new List<string>();

    [SerializeField]
    string splitParam;

    public override void Execute()
    {
        base.Execute();
        string rawString = stringToSplit.GetStringValue();

        splittedList = rawString.Split(splitParam).ToList<string>();
        splittedList.Remove(string.Empty);

        splittedListReference.OverrideList(splittedList);
    }
}

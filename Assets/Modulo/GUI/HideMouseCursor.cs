using UnityEditor;
using UnityEngine;

public class HideMouseCursor : Modulo
{
    public override void Execute()
    {
        base.Execute();
        Cursor.visible = false;
    }
}

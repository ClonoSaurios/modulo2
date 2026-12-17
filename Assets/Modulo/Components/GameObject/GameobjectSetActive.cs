using UnityEngine;

public class GameobjectSetActive : GameobjectBase
{
    [SerializeField]
    bool setActive;
    public override void Execute()
    {
        base.Execute();
        gameObjectBase.SetActive(setActive);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImageChangeSprite : ImageBase
{
    [SerializeField]
    SpriteReference spriteToChangeTo;
    public override void Execute()
    {
        base.Execute();
        imageToModify.sprite = spriteToChangeTo.GetSpriteValue();
    }
}

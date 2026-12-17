using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpriteComponentImage : SpriteComponent
{
    [SerializeField]
    Image actualImage;
    public override void AssignSprite(Sprite newSprite)
    {
        base.AssignSprite(newSprite);
        actualImage.sprite = newSprite;
    }
}

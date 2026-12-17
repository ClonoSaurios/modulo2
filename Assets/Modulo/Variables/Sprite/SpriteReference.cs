using System;
using UnityEngine;

[System.Serializable]
struct SpriteComponentStruct
{
    public bool useComponent;
    public SpriteComponent spriteComponent;
}

[System.Serializable]
public class SpriteReference
{
    [SerializeField]
    SpriteComponentStruct spriteComponentStruct;

    [SerializeField]
    Sprite spriteValue;


    public Sprite GetSpriteValue()
    {
        if (spriteComponentStruct.useComponent)
        {
            return spriteComponentStruct.spriteComponent.GetSpriteVariable();
        }
        else
        {
            return spriteValue;
        }

    }

    public void SetSpriteValue(Sprite newSprite)
    {
        if (spriteComponentStruct.useComponent)
        {
            spriteComponentStruct.spriteComponent.AssignSprite(newSprite);
        }
        else
        {
            spriteValue = newSprite;
        }

        
    }
}

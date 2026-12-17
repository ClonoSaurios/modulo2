using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteComponent : MonoBehaviour
{
    [SerializeField]
    SpriteReference spriteVariable;

    public virtual Sprite GetSpriteVariable()
    {
        return spriteVariable.GetSpriteValue();
    }

    public virtual void AssignSprite(Sprite newSprite)
    {
        spriteVariable.SetSpriteValue(newSprite);
    }
}

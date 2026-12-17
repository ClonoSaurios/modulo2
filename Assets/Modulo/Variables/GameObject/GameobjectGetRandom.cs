using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameobjectGetRandom : GameobjectComponent
{
    [SerializeField]
    GameObjectReference[] gameObjects;

    public override GameObject GetGameobjectVariable()
    {
        int randomIndex = Random.Range(0, gameObjects.Length);

        return gameObjects[randomIndex].GetGameobjectValue();

    }
}

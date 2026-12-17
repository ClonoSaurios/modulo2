using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameobjectRandomize : Modulo
{
    [SerializeField]
    GameObjectReference gameObjectToRandomize;

    [SerializeField]
    GameObject[] gameObjects;

    public override void Execute()
    {
        base.Execute();

        int gameObjectID = Random.Range(0, gameObjects.Length);
        gameObjectToRandomize.SetGameobjectValue(gameObjects[gameObjectID]);
    }
}

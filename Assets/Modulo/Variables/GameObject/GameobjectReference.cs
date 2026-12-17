using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
struct GameObjectStruct
{
    public bool useComponent;
    public GameobjectComponent gameObjectComponent;
}

[System.Serializable]
public class GameObjectReference
{
    [SerializeField]
    GameObjectStruct gameObjectComponentStruct;

    [SerializeField]
    GameObject gameObjectValue;


    public GameObject GetGameobjectValue()
    {
        if (gameObjectComponentStruct.useComponent)
        {
            return gameObjectComponentStruct.gameObjectComponent.GetGameobjectVariable();
        }
        else
        {
            return gameObjectValue;
        }

    }

    public void SetGameobjectValue (GameObject newGameobject)
    {
        if (gameObjectComponentStruct.useComponent)
        {
            gameObjectComponentStruct.gameObjectComponent.AssignGameobject(newGameobject);
        }
        else
        {
            gameObjectValue = newGameobject;
        }


    }
}

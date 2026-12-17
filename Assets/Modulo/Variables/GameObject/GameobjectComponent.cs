using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class GameobjectComponent : MonoBehaviour
{
    [SerializeField]
    GameObjectReference gameObjectVariable;

    public virtual GameObject GetGameobjectVariable()
    {
        return gameObjectVariable.GetGameobjectValue();
    }

    public virtual void AssignGameobject(GameObject newGameobject)
    {
        gameObjectVariable.SetGameobjectValue(newGameobject);
    }
}

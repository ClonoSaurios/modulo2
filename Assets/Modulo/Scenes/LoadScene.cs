using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadScene : Modulo
{
    [SerializeField]
    string sceneName;

    public override void Execute()
    {
        base.Execute();
        SceneManager.LoadScene(sceneName);
    }
}

using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UnparentAllObjects
{
    [MenuItem("Tools/Hierarchy/Unparent All Scene Objects")]
    public static void UnparentAll()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        GameObject[] rootObjects = activeScene.GetRootGameObjects();

        List<Transform> allTransforms = new List<Transform>();

        // 1. Collect every Transform in the scene (including inactive ones)
        foreach (GameObject root in rootObjects)
        {
            allTransforms.AddRange(root.GetComponentsInChildren<Transform>(true));
        }

        // 2. Unparent all collected transforms
        foreach (Transform t in allTransforms)
        {
            if (t.parent != null)
            {
                if (t.parent.GetComponent<Canvas>() == null)
                {

                    if (t.parent.tag == "Model")
                    {

                    }
                    else
                    {
                        // Records the change so you can Ctrl+Z (Undo) if needed
                        Undo.SetTransformParent(t, null, "Unparent All Objects");
                    }
                        
                }
                
            }
        }

        /*
        // 3. Mark the scene as dirty so Unity knows it needs to be saved
        if (!Application.isPlaying)
        {
            EditorSceneManager.MarkSceneDirty(activeScene);
        }
        */
        Debug.Log($"Flattened hierarchy: {allTransforms.Count} total objects are now at the root level.");
    }
}


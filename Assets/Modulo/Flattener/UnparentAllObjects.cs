using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UnparentAllObjects : MonoBehaviour
{
    //[MenuItem("Tools/Hierarchy/Unparent All Scene Objects")]

    [SerializeField] List<string> tagsThatKeepChild;
    [SerializeField] List<string> tagsThatKeepParent;

    [SerializeField] bool flatParentsOnAwake;

    private void Awake()
    {
        if (flatParentsOnAwake)
        {
            UnparentAll();
        }
    }

    public void UnparentAll()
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
                    if (t.parent.GetComponent<RectTransform>() == null)
                    {
                        if (IsIgnoredChild(t.parent) || IsIgnoredParent(t))
                        {

                        }
                        else
                        {
                            t.SetParent(null);
                        }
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

    bool IsIgnoredChild(Transform t)
    {
        foreach (string tag in tagsThatKeepChild)
        {
            if (t.tag == tag)
            {
                return true;
            }
        }
        return false;
    }

    bool IsIgnoredParent(Transform t)
    {
        foreach (string tag in tagsThatKeepParent)
        {
            if (t.tag == tag)
            {
                return true;
            }
        }
        return false;
    }
}


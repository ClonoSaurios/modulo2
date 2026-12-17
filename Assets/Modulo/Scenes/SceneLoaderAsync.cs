using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderAsync : MonoBehaviour
{
    private Dictionary<string, AsyncOperation> loadingScenes = new Dictionary<string, AsyncOperation>();
    private HashSet<string> loadedScenes = new HashSet<string>();

    // -------------------------
    // LOAD ONLY (no activation)
    // -------------------------
    public void LoadSceneAsync(string sceneName)
    {
        if (loadedScenes.Contains(sceneName) || loadingScenes.ContainsKey(sceneName))
            return;

        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        // Prevent automatic activation
        asyncLoad.allowSceneActivation = false;

        loadingScenes[sceneName] = asyncLoad;

        // Wait until it's ready (stops at 0.9)
        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        // Mark as "ready but not active"
        loadedScenes.Add(sceneName);
    }

    // -------------------------
    // ACTIVATE WHEN YOU WANT
    // -------------------------
    public void SetActiveScene(string sceneName)
    {
        StartCoroutine(SetActiveSceneRoutine(sceneName));
    }

    private IEnumerator SetActiveSceneRoutine(string sceneName)
    {
        // Start loading if needed
        if (!loadingScenes.ContainsKey(sceneName) && !loadedScenes.Contains(sceneName))
        {
            LoadSceneAsync(sceneName);
        }

        // Wait until it's ready
        while (!loadedScenes.Contains(sceneName))
        {
            yield return null;
        }

        // Allow activation
        if (loadingScenes.TryGetValue(sceneName, out AsyncOperation asyncLoad))
        {
            asyncLoad.allowSceneActivation = true;

            // Wait until fully done
            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            loadingScenes.Remove(sceneName);
        }

        // Now safely set active
        Scene scene = SceneManager.GetSceneByName(sceneName);

        if (scene.IsValid())
        {
            SceneManager.SetActiveScene(scene);
        }
    }
    private void UnloadOtherScenes(string activeSceneName)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);

            if (scene.name != activeSceneName)
            {
                SceneManager.UnloadSceneAsync(scene);
            }
        }
    }
}

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class AutoSaveWindow : EditorWindow
{
    private static float saveInterval = 300F;
    private static float lastSaveTime = 0f;

    [InitializeOnLoadMethod]
    private static void Init()
    {
        EditorApplication.update += Update;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;

        lastSaveTime = (float)EditorApplication.timeSinceStartup;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            SaveProject();
        }
    }

    private static void Update()
    {
        if ((float)EditorApplication.timeSinceStartup - lastSaveTime > saveInterval)
        {
            if (!EditorApplication.isPlaying && !EditorApplication.isCompiling)
            {
                SaveProject();
            }
            lastSaveTime = (float)EditorApplication.timeSinceStartup;
        }
    }

    private static void SaveProject()
    {
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        Debug.Log($"{System.DateTime.Now:HH:mm:ss} <color=green>[Autosave]</color> Project is Autosaving");
    }
}

using System.Collections.Generic;
using System.IO;
using Lazarus;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>Создаёт игровую сцену автоматически при первом импорте и через меню Lazarus.</summary>
[InitializeOnLoad]
public static class LazarusSceneBuilder
{
    private const string ScenePath = "Assets/Lazarus/Scenes/LazarusPrototype.unity";

    static LazarusSceneBuilder()
    {
        EditorApplication.delayCall += () =>
        {
            string fullPath = Path.Combine(Application.dataPath, "Lazarus/Scenes/LazarusPrototype.unity");
            if (!File.Exists(fullPath)) BuildScene();
        };
    }

    [MenuItem("Lazarus/Build Playable Prototype")]
    public static void BuildScene()
    {
        string directory = Path.GetDirectoryName(Path.Combine(Application.dataPath, "Lazarus/Scenes/LazarusPrototype.unity"));
        if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var root = new UnityEngine.GameObject("Lazarus — Game Root");
        root.AddComponent<GameBootstrap>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuildSettings();
        AssetDatabase.SaveAssets();
        UnityEngine.Debug.Log("[Lazarus] Сцена прототипа создана: " + ScenePath);
    }

    [MenuItem("Lazarus/Open Prototype Scene")]
    public static void OpenScene()
    {
        if (!File.Exists(Path.Combine(Application.dataPath, "Lazarus/Scenes/LazarusPrototype.unity")))
        {
            BuildScene();
            return;
        }
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
    }

    private static void AddToBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        foreach (var existing in EditorBuildSettings.scenes)
        {
            if (existing.path != ScenePath) scenes.Add(existing);
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }
}

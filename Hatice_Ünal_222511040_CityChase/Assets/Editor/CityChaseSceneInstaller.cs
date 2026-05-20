#if UNITY_EDITOR
using CityChase;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CityChaseSceneInstaller
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string BootstrapName = "CityChaseBootstrap";

    [MenuItem("Tools/City Chase/Install Sample Scene")]
    public static void InstallSampleScene()
    {
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        if (!scene.IsValid())
        {
            throw new System.InvalidOperationException("SampleScene acilamadi.");
        }

        RemoveUnexpectedRootObjects();
        EnsureMainCamera();
        EnsureDirectionalLight();

        var bootstrap = Object.FindAnyObjectByType<CityChaseBootstrap>();
        if (bootstrap == null)
        {
            var bootstrapGo = new GameObject(BootstrapName);
            bootstrap = bootstrapGo.AddComponent<CityChaseBootstrap>();
        }
        else
        {
            bootstrap.gameObject.name = BootstrapName;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("SampleScene temizlendi ve City Chase runtime kurulumu hazirlandi.");
    }

    private static void RemoveUnexpectedRootObjects()
    {
        var rootObjects = EditorSceneManager.GetActiveScene().GetRootGameObjects();
        for (int i = 0; i < rootObjects.Length; i++)
        {
            var root = rootObjects[i];
            if (root == null)
            {
                continue;
            }

            if (root.name == "Main Camera" || root.name == "Directional Light" || root.name == BootstrapName)
            {
                continue;
            }

            Object.DestroyImmediate(root);
        }
    }

    private static void EnsureMainCamera()
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
            var cameraGo = new GameObject("Main Camera");
            camera = cameraGo.AddComponent<Camera>();
            cameraGo.tag = "MainCamera";
            cameraGo.AddComponent<AudioListener>();
        }

        camera.transform.position = new Vector3(0f, 16f, -28f);
        camera.transform.rotation = Quaternion.Euler(18f, 0f, 0f);
        camera.fieldOfView = 68f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 1000f;
    }

    private static void EnsureDirectionalLight()
    {
        var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        Light directional = null;
        for (int i = 0; i < lights.Length; i++)
        {
            if (lights[i].type == LightType.Directional)
            {
                directional = lights[i];
                break;
            }
        }

        if (directional == null)
        {
            var lightGo = new GameObject("Directional Light");
            directional = lightGo.AddComponent<Light>();
            directional.type = LightType.Directional;
        }

        directional.transform.rotation = Quaternion.Euler(45f, -28f, 0f);
        directional.intensity = 1.15f;
    }
}
#endif

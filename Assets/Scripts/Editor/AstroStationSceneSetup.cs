#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LanternHollow.Editor
{
    /// <summary>
    /// One-click setup for the Astro Station Main scene.
    /// Menu: Astro Station/Setup Main Scene
    ///
    /// - Removes the leftover "Pip" object (references a missing script).
    /// - Creates the SortingConfig asset (single-source data list of the 5
    ///   inhabitant-to-planet pairings) at Assets/SortingConfig.asset.
    /// - Adds AstroStationGame to the scene Camera and assigns the config.
    ///   AstroStationGame.BuildUI then creates the Canvas, Lives text and
    ///   Message text automatically at runtime.
    /// </summary>
    public static class AstroStationSceneSetup
    {
        private const string ConfigAssetPath = "Assets/SortingConfig.asset";
        private const string MenuItem = "Astro Station/Setup Main Scene";

        [MenuItem(MenuItem)]
        public static void SetupMainScene()
        {
            string scenePath = SceneManager.GetActiveScene().path;
            if (string.IsNullOrEmpty(scenePath) || !scenePath.Contains("Main.unity"))
            {
                if (EditorUtility.DisplayDialog("Astro Station",
                    "The active scene is not Assets/Scenes/Main.unity. " +
                    "Open Main.unity first, then run this setup.",
                    "Open Main.unity", "Cancel"))
                {
                    EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
                }
                return;
            }

            CreateSortingConfigAsset();
            RemovePip();
            RemoveOldCamera();
            WireGameManager();

            Debug.Log("[Astro Station] Main scene setup complete. Press Play to test.");
        }

        private static void CreateSortingConfigAsset()
        {
            SortingConfig config = AssetDatabase.LoadAssetAtPath<SortingConfig>(ConfigAssetPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<SortingConfig>();
                AssetDatabase.CreateAsset(config, ConfigAssetPath);
            }

            var pairs = new System.Collections.Generic.List<SortingConfig.ThemePair>(5)
            {
                new SortingConfig.ThemePair { themeName = "Cyberpunk Neon", planetColor = new Color(1f, 0f, 1f, 1f), inhabitantColor = new Color(1f, 0f, 1f, 1f) },
                new SortingConfig.ThemePair { themeName = "Steampunk", planetColor = new Color(1f, 0.65f, 0f, 1f), inhabitantColor = new Color(1f, 0.65f, 0f, 1f) },
                new SortingConfig.ThemePair { themeName = "Bioluminescent", planetColor = new Color(0f, 0.8f, 0.8f, 1f), inhabitantColor = new Color(0f, 0.8f, 0.8f, 1f) },
                new SortingConfig.ThemePair { themeName = "Retro Sci-Fi", planetColor = new Color(1f, 0.5f, 0f, 1f), inhabitantColor = new Color(1f, 0.5f, 0f, 1f) },
                new SortingConfig.ThemePair { themeName = "Alien Crystal", planetColor = new Color(0f, 1f, 0.5f, 1f), inhabitantColor = new Color(0f, 1f, 0.5f, 1f) },
            };

            var field = typeof(SortingConfig).GetField("pairs",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field?.SetValue(config, pairs);

            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
        }

        private static void RemovePip()
        {
            var pip = GameObject.Find("Pip");
            if (pip != null)
            {
                // Has a missing script (MonoBehaviour with null m_Script); destroy the whole object.
                Undo.DestroyObjectImmediate(pip);
                Debug.Log("[Astro Station] Removed leftover 'Pip' object (missing script).");
            }
        }

        private static void RemoveOldCamera()
        {
            var oldCam = GameObject.Find("Camera");
            if (oldCam != null && !oldCam.activeInHierarchy)
            {
                Undo.DestroyObjectImmediate(oldCam);
                Debug.Log("[Astro Station] Removed leftover disabled 'Camera' object.");
            }
        }

        private static void WireGameManager()
        {
            SortingConfig config = AssetDatabase.LoadAssetAtPath<SortingConfig>(ConfigAssetPath);

            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject go = new GameObject("Main Camera");
                cam = go.AddComponent<Camera>();
                cam.orthographic = true;
            }

            // Frame the 2D playfield on the Main Camera.
            cam.orthographic = true;
            cam.transform.position = new Vector3(0f, 0f, Tuning.CameraPositionZ);
            cam.orthographicSize = Tuning.OrthographicSize;

            AstroStationGame game = cam.GetComponent<AstroStationGame>();
            if (game == null)
            {
                game = cam.gameObject.AddComponent<AstroStationGame>();
            }

            SerializedObject serializedGame = new SerializedObject(game);
            SerializedProperty configProp = serializedGame.FindProperty("sortingConfig");
            if (configProp != null && config != null)
            {
                configProp.objectReferenceValue = config;
                serializedGame.ApplyModifiedProperties();
            }

            Undo.RegisterCreatedObjectUndo(cam.gameObject, "Setup Astro Station GameManager");
            EditorUtility.SetDirty(cam.gameObject);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }
    }
}
#endif



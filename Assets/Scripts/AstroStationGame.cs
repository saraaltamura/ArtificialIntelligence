using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
    /// <summary>
    /// Core game loop for the Astro Station 2D spatial sorting demo.
    /// Spawns planets and the active inhabitant, handles drag-and-drop, and
    /// drives win / lose feedback via the UI.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class AstroStationGame : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField]
        private SortingConfig sortingConfig;

        [Header("UI")]
        [SerializeField]
        private Text livesText;

        [SerializeField]
        private Text messageText;

        // Runtime state.
        private readonly List<Planet> planets = new List<Planet>();
        private Inhabitant currentInhabitant;
        private int currentIndex;
        private int lives;
        private bool gameOver;

        private Camera mainCamera;
        private bool isDragging;
        private Vector3 dragOffset;

#if UNITY_EDITOR
        // Lazy-create the SortingConfig asset if none is assigned.
        private SortingConfig EnsureConfig()
        {
            if (sortingConfig != null)
            {
                return sortingConfig;
            }

            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:SortingConfig");
            if (guids.Length > 0)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]);
                sortingConfig = UnityEditor.AssetDatabase.LoadAssetAtPath<SortingConfig>(path);
                if (sortingConfig != null)
                {
                    return sortingConfig;
                }
            }

            sortingConfig = ScriptableObject.CreateInstance<SortingConfig>();
            var pairs = new List<SortingConfig.ThemePair>(5)
            {
                new SortingConfig.ThemePair { themeName = "Cyberpunk Neon", planetColor = new Color(1f, 0f, 1f, 1f), inhabitantColor = new Color(1f, 0f, 1f, 1f) },
                new SortingConfig.ThemePair { themeName = "Steampunk", planetColor = new Color(1f, 0.65f, 0f, 1f), inhabitantColor = new Color(1f, 0.65f, 0f, 1f) },
                new SortingConfig.ThemePair { themeName = "Bioluminescent", planetColor = new Color(0f, 0.8f, 0.8f, 1f), inhabitantColor = new Color(0f, 0.8f, 0.8f, 1f) },
                new SortingConfig.ThemePair { themeName = "Retro Sci-Fi", planetColor = new Color(1f, 0.5f, 0f, 1f), inhabitantColor = new Color(1f, 0.5f, 0f, 1f) },
                new SortingConfig.ThemePair { themeName = "Alien Crystal", planetColor = new Color(0f, 1f, 0.5f, 1f), inhabitantColor = new Color(0f, 1f, 0.5f, 1f) },
            };

            var field = typeof(SortingConfig).GetField("pairs",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field?.SetValue(sortingConfig, pairs);

            return sortingConfig;
        }
#endif

        private void Awake()
        {
            mainCamera = GetComponent<Camera>();
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            // Frame the 2D playfield: camera at Z = -10 looking at objects at Z = 0.
            mainCamera.orthographic = true;
            mainCamera.transform.position = new Vector3(0f, 0f, Tuning.CameraPositionZ);
            mainCamera.orthographicSize = Tuning.OrthographicSize;

            lives = Tuning.StartingLives;
            currentIndex = 0;
            gameOver = false;

            if (sortingConfig == null)
            {
#if UNITY_EDITOR
                sortingConfig = EnsureConfig();
#endif
            }
            if (sortingConfig == null || sortingConfig.Pairs.Count == 0)
            {
                Debug.LogError("[AstroStationGame] SortingConfig is missing or empty.");
                return;
            }

            BuildUI();
            SpawnPlanets();
            SpawnInhabitant(currentIndex);
            UpdateLivesUI();
            SetMessage(string.Empty);
        }
        private void Update()
        {
            if (gameOver || sortingConfig == null || sortingConfig.Pairs.Count == 0)
            {
                return;
            }

            HandleInput();
        }

        private void HandleInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (currentInhabitant != null && currentInhabitant.IsHitBy(mainCamera, Input.mousePosition))
                {
                    isDragging = true;
                    Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                    dragOffset = currentInhabitant.GetPosition() - mouseWorld;
                }
            }
            else if (Input.GetMouseButton(0) && isDragging)
            {
                Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
                currentInhabitant.MoveTo(mouseWorld + dragOffset);
            }
            else if (Input.GetMouseButtonUp(0) && isDragging)
            {
                isDragging = false;
                EvaluateDrop();
            }
        }
        private void EvaluateDrop()
        {
            Vector2 position = new Vector2(currentInhabitant.GetPosition().x, currentInhabitant.GetPosition().y);
            Planet target = FindPlanetUnder(position);

            if (target != null)
            {
                if (ColorsMatch(currentInhabitant.Color, target.Color))
                {
                    HandleCorrectDrop();
                }
                else
                {
                    HandleWrongDrop();
                }
            }
            else
            {
                // Missed all planets: return to slot, no life penalty.
                ReturnInhabitantToSlot();
            }
        }

        private void HandleCorrectDrop()
        {
            currentInhabitant.SetActive(false);
            currentIndex++;

            if (currentIndex >= sortingConfig.Pairs.Count)
            {
                // All inhabitants placed correctly.
                SetMessage(Tuning.WinMessage);
                gameOver = true;
            }
            else
            {
                SpawnInhabitant(currentIndex);
            }
        }

        private void HandleWrongDrop()
        {
            lives--;
            UpdateLivesUI();

            if (lives <= 0)
            {
                SetMessage(Tuning.LoseMessage);
                gameOver = true;
                currentInhabitant.SetActive(false);
            }
            else
            {
                ReturnInhabitantToSlot();
            }
        }

        private void ReturnInhabitantToSlot()
        {
            currentInhabitant.MoveTo(Tuning.SortingSlot);
        }

        private Planet FindPlanetUnder(Vector2 position)
        {
            foreach (Planet planet in planets)
            {
                if (planet.ContainsPoint(position))
                {
                    return planet;
                }
            }
            return null;
        }

        private static bool ColorsMatch(Color a, Color b)
        {
            return Mathf.Approximately(a.r, b.r) && Mathf.Approximately(a.g, b.g) &&
                   Mathf.Approximately(a.b, b.b) && Mathf.Approximately(a.a, b.a);
        }

        private void SpawnPlanets()
        {
            float startX = -(Tuning.TotalPlanets - 1) * Tuning.PlanetSpacing * 0.5f;

            for (int i = 0; i < Tuning.TotalPlanets; i++)
            {
                SortingConfig.ThemePair pair = sortingConfig.Pairs[i];
                GameObject go = new GameObject($"Planet_{i}");
                go.transform.position = new Vector3(startX + i * Tuning.PlanetSpacing, Tuning.PlanetRowY, 0f);
                Planet planet = go.AddComponent<Planet>();
                planet.Setup(pair.planetColor, Tuning.PlanetRadius);
                planets.Add(planet);
            }
        }

        private void SpawnInhabitant(int index)
        {
            if (currentInhabitant != null)
            {
                Destroy(currentInhabitant.gameObject);
            }

            SortingConfig.ThemePair pair = sortingConfig.Pairs[index];
            GameObject go = new GameObject("Inhabitant");
            go.transform.position = new Vector3(Tuning.SortingSlot.x, Tuning.SortingSlot.y, 0f);
            currentInhabitant = go.AddComponent<Inhabitant>();
            currentInhabitant.Setup(pair.inhabitantColor);
        }
        private void BuildUI()
        {
            Canvas canvas = FindOrCreateCanvas();

            livesText = CreateText(canvas.transform, "LivesText",
                new Vector2(0f, 0.9f), new Vector2(0f, 1f), 24, Color.white,
                Tuning.LivesLabelPrefix + lives);

            messageText = CreateText(canvas.transform, "MessageText",
                Vector2.zero, new Vector2(0.5f, 0.5f), 40, Color.yellow, string.Empty);
        }

        private Canvas FindOrCreateCanvas()
        {
            Canvas canvas = Object.FindAnyObjectByType<Canvas>();
            if (canvas != null)
            {
                return canvas;
            }

            GameObject go = new GameObject("UICanvas");
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            go.AddComponent<CanvasScaler>();
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private Text CreateText(Transform parent, string name, Vector2 anchor, Vector2 pivot,
            int fontSize, Color color, string text)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);

            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(600f, 50f);

            Text textComponent = go.AddComponent<Text>();
            textComponent.text = text;
            textComponent.fontSize = fontSize;
            textComponent.color = color;
            textComponent.alignment = TextAnchor.MiddleCenter;

            // Dynamic OS font so no font asset / TMP package is required.
            textComponent.font = Font.CreateDynamicFontFromOSFont("Arial", fontSize);
            if (textComponent.font == null)
            {
                textComponent.font = Font.CreateDynamicFontFromOSFont("Sans Serif", fontSize);
            }

            return textComponent;
        }

        private void UpdateLivesUI()
        {
            if (livesText != null)
            {
                livesText.text = Tuning.LivesLabelPrefix + lives;
            }
        }

        private void SetMessage(string message)
        {
            if (messageText != null)
            {
                messageText.text = message;
            }
        }
    }
}




using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static LanternHollow.Tuning;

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
        // Lives counter: 3 heart UI Images created in BuildSprites().
        // hearts[0] = leftmost, hearts[2] = rightmost; tinted grey/transparent when a life is lost.
        [SerializeField] private Image[] heartImages;

        // --- Background & central element ---
        [Header("Background & Glow")]
        // World-space background renderer (not a UI Image; stays behind everything).
        [SerializeField] private SpriteRenderer backgroundRenderer;
        // Glow object placed at the central slot — pulses cyan independently.
        [SerializeField] private GameObject glowObject;
        // SpriteRenderer on the glow object.
        [SerializeField] private SpriteRenderer glowRenderer;

        // End-game panels (created in BuildUI, hidden until a terminal state).
        private GameObject winPanel;
        private GameObject losePanel;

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

            EnsureEventSystem();
            BuildSprites();
            SpawnPlanets();
            SpawnInhabitant(currentIndex);
            UpdateLivesUI();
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
                // All inhabitants placed correctly: show full-screen win panel.
                gameOver = true;
                ShowEndPanel(true);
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
                gameOver = true;
                currentInhabitant.SetActive(false);
                ShowEndPanel(false);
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
            for (int i = 0; i < Tuning.TotalPlanets; i++)
            {
                SortingConfig.ThemePair pair = sortingConfig.Pairs[i];
                GameObject go = new GameObject($"Planet_{i}");
                go.transform.position = new Vector3(Tuning.PlanetPositions[i].x, Tuning.PlanetPositions[i].y, 0f);
                Planet planet = go.AddComponent<Planet>();
                planet.Setup(pair.planetColor, Tuning.PlanetRadii[i]);

                // --- Swap sprite and scale ---
                SpriteRenderer planetSr = go.GetComponent<SpriteRenderer>();
                if (planetSr == null) planetSr = go.AddComponent<SpriteRenderer>();
                Sprite planetSprite = Resources.Load<Sprite>("Sprites/" + Tuning.PlanetSpriteNames[i]);
                if (planetSprite != null) { planetSr.sprite = planetSprite; }
                // Scale the sprite renderer and collider radius by Tuning.PlanetSize
                planetSr.transform.localScale = Vector3.one * Tuning.PlanetSize;
                // Planet collider radius is on the Planet component; we'll adjust it via a helper later if needed.
                // For now we just ensure the visual scale matches.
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

            // --- Add SpriteRenderer and assign inhabitant sprite ---
            SpriteRenderer inhabSr = go.AddComponent<SpriteRenderer>();
            Sprite inhabSprite = Resources.Load<Sprite>("Sprites/" + Tuning.InhabitantSpriteNames[index]);
            if (inhabSprite != null) { inhabSr.sprite = inhabSprite; }
            // Scale by Tuning.InhabitantSize
            inhabSr.transform.localScale = Vector3.one * Tuning.InhabitantSize;

            currentInhabitant = go.AddComponent<Inhabitant>();
            currentInhabitant.Setup(pair.inhabitantColor);
        }
        private void BuildSprites()
        {
            Canvas canvas = FindOrCreateCanvas();
            mainCamera = canvas.GetComponent<Camera>();
            if (mainCamera == null) mainCamera = GetComponent<Camera>();

            // --- Background (world-space SpriteRenderer) ---
            GameObject bgGo = new GameObject("Background");
            backgroundRenderer = bgGo.AddComponent<SpriteRenderer>();
            backgroundRenderer.sortingOrder = -1000;
            // Load background sprite via Resources
            Sprite bgSprite = Resources.Load<Sprite>("Sprites/" + Tuning.BackgroundSpriteNames[0]);
            if (bgSprite != null) { backgroundRenderer.sprite = bgSprite; }
            // Scale to camera size: width = orthoSize * 2 * aspect, height = orthoSize * 2
            float camAspect = (float)Screen.width / Screen.height;
            float bgWidth = mainCamera.orthographicSize * 2f * camAspect;
            float bgHeight = mainCamera.orthographicSize * 2f;
            bgGo.transform.SetParent(canvas.transform, false);
            bgGo.transform.localScale = Vector3.one;
            // We'll let the rect transform fill; the shader/sprite will stretch to fit.

            // --- Planets: sprite-swap in SpawnPlanets() using Tuning.PlanetSpriteNames ---
            // No extra creation here; SpawnPlanets() will assign sprites and scale.

            // --- Central element: the draggable inhabitant's SpriteRenderer ---
            // The inhabitant GameObject is created in SpawnInhabitant(); we'll set its sprite there.

            // --- Glow object at central slot (separate, pulsed by PulseGlow) ---
            GameObject glowObj = new GameObject("CentralGlow");
            glowObj.transform.position = new Vector3(Tuning.SortingSlot.x, Tuning.SortingSlot.y, 0f);
            glowObj.transform.SetParent(canvas.transform, false);
            SpriteRenderer glowSr = glowObj.AddComponent<SpriteRenderer>();
            glowRenderer = glowSr;
            glowSr.sortingOrder = -1; // behind the inhabitant but above background
            // Create a soft circle sprite in code: white circle texture with transparent edges
            Texture2D tex = new Texture2D(64, 64);
            Color[] pixels = new Color[64 * 64];
            for (int i = 0; i < pixels.Length; i++) {
                float dx = (i % 64) / 32f - 1f;
                float dy = (int)(i / 64) / 32f - 1f;
                float dist = Mathf.Sqrt(dx*dx + dy*dy);
                pixels[i] = dist > 1f ? Color.clear : new Color(0.1f, 0.8f, 1f, 0.8f - 0.6f * dist);
            }
            tex.SetPixels(pixels);
            tex.Apply();
            Sprite circleSprite = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
            glowSr.sprite = circleSprite;
            glowSr.color = Color.cyan;
            // Add PulseGlow component
            PulseGlow pg = glowObj.AddComponent<PulseGlow>();
            pg.pulseSpeed = 2f;
            pg.minAlpha = 0.3f;
            pg.maxAlpha = 0.7f;
            pg.scaleAmp = 0.15f;

            // --- Heart UI images for lives (3 icons, top-right of canvas) ---
            heartImages = new Image[3];
            float yTop = -20f; // margin from top
            float xStart = 180f; // right-aligned with some margin
            float spacing = 40f;
            for (int i = 0; i < 3; i++) {
                GameObject heartGo = new GameObject("Heart_" + i, typeof(RectTransform));
                heartGo.transform.SetParent(canvas.transform, false);
                RectTransform heartRt = heartGo.GetComponent<RectTransform>();
                heartRt.anchorMin = new Vector2(1f, 1f);
                heartRt.anchorMax = new Vector2(1f, 1f);
                heartRt.pivot = new Vector2(1f, 1f);
                heartRt.anchoredPosition = new Vector2(-20f - i * spacing, yTop);
                Image heartImg = heartGo.AddComponent<Image>();
                heartImg.sprite = Resources.Load<Sprite>("Sprites/" + Tuning.HeartSpriteName);
                heartImg.type = Image.Type.Sliced;
                heartImg.color = Color.white;
                heartImages[i] = heartImg;
            }

            // End panels remain created via BuildEndPanel but we keep references
            BuildEndPanel(canvas.transform, "WinPanel", Tuning.WinMessage, out winPanel);
            BuildEndPanel(canvas.transform, "LosePanel", Tuning.LoseMessage, out losePanel);

            winPanel.SetActive(false);
            losePanel.SetActive(false);
        }

        private void ShowEndPanel(bool won)
        {
            if (won)
            {
                winPanel.SetActive(true);
            }
            else
            {
                losePanel.SetActive(true);
            }
        }

        private void OnPlayAgain()
        {
            lives = Tuning.StartingLives;
            currentIndex = 0;
            gameOver = false;
            winPanel.SetActive(false);
            losePanel.SetActive(false);
            UpdateLivesUI();
            SpawnInhabitant(0);
        }

        private Canvas FindOrCreateCanvas()
        {
            Canvas canvas = Object.FindAnyObjectByType<Canvas>();
            if (canvas != null)
            {
                // Re-configure the (possibly pre-existing) Canvas Scaler for
                // Scale With Screen Size at 1920x1080 reference resolution.
                CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
                if (scaler == null)
                {
                    scaler = canvas.gameObject.AddComponent<CanvasScaler>();
                }
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(Tuning.CanvasReferenceWidth, Tuning.CanvasReferenceHeight);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;

                // Ensure a GraphicRaycaster exists so UI buttons receive input.
                if (canvas.GetComponent<GraphicRaycaster>() == null)
                {
                    canvas.gameObject.AddComponent<GraphicRaycaster>();
                }
                return canvas;
            }

            GameObject go = new GameObject("UICanvas");
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var newScaler = go.AddComponent<CanvasScaler>();
            newScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            newScaler.referenceResolution = new Vector2(Tuning.CanvasReferenceWidth, Tuning.CanvasReferenceHeight);
            newScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            newScaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private void EnsureEventSystem()
        {
            // Unity UI buttons require an EventSystem in the scene to receive
            // pointer input. Without one, clicks on the "Play again" button
            // are silently ignored even though the button's onClick listener
            // is assigned. Create one lazily if the scene does not already
            // contain an EventSystem (e.g. a manually authored Main.unity).
            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                GameObject esGo = new GameObject("EventSystem");
                esGo.AddComponent<EventSystem>();
                esGo.AddComponent<StandaloneInputModule>();
            }
        }

        private void BuildEndPanel(Transform parent, string name, string message,
            out GameObject panel)
        {
            // Full-screen dark backdrop that also blocks input to the game behind it.
            panel = new GameObject(name);
            panel.transform.SetParent(parent, false);

            RectTransform panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.anchoredPosition = Vector2.zero;
            panelRect.sizeDelta = Vector2.zero;

            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.85f);
            panelImage.raycastTarget = true;

            // Prominent title text, centered above the button.
            GameObject textGo = new GameObject("TitleText");
            textGo.transform.SetParent(panel.transform, false);
            RectTransform textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0.5f, 0.5f);
            textRect.anchorMax = new Vector2(0.5f, 0.5f);
            textRect.pivot = new Vector2(0.5f, 0.5f);
            textRect.anchoredPosition = new Vector2(0f, 80f);
            textRect.sizeDelta = new Vector2(1000f, 120f);

            Text text = textGo.AddComponent<Text>();
            text.text = message;
            text.fontSize = Tuning.EndPanelFontSize;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Font.CreateDynamicFontFromOSFont("Arial", Tuning.EndPanelFontSize);
            if (text.font == null)
            {
                text.font = Font.CreateDynamicFontFromOSFont("Sans Serif", Tuning.EndPanelFontSize);
            }

            // Centered "Play again" button below the title.
            GameObject buttonGo = new GameObject("PlayAgainButton");
            buttonGo.transform.SetParent(panel.transform, false);
            RectTransform buttonRect = buttonGo.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
            buttonRect.pivot = new Vector2(0.5f, 0.5f);
            buttonRect.anchoredPosition = new Vector2(0f, -80f);
            buttonRect.sizeDelta = new Vector2(400f, 90f);

            Image buttonImage = buttonGo.AddComponent<Image>();
            buttonImage.color = new Color(1f, 1f, 1f, 0.95f);

            Button button = buttonGo.AddComponent<Button>();
            button.targetGraphic = buttonImage;
            button.onClick.AddListener(OnPlayAgain);

            GameObject buttonTextGo = new GameObject("ButtonText");
            buttonTextGo.transform.SetParent(buttonGo.transform, false);
            RectTransform bTextRect = buttonTextGo.AddComponent<RectTransform>();
            bTextRect.anchorMin = Vector2.zero;
            bTextRect.anchorMax = Vector2.one;
            bTextRect.anchoredPosition = Vector2.zero;
            bTextRect.sizeDelta = Vector2.zero;

            Text bText = buttonTextGo.AddComponent<Text>();
            bText.text = Tuning.PlayAgainLabel;
            bText.fontSize = Tuning.EndButtonFontSize;
            bText.color = Color.black;
            bText.alignment = TextAnchor.MiddleCenter;
            bText.font = Font.CreateDynamicFontFromOSFont("Arial", Tuning.EndButtonFontSize);
            if (bText.font == null)
            {
                bText.font = Font.CreateDynamicFontFromOSFont("Sans Serif", Tuning.EndButtonFontSize);
            }
        }

        private Text CreateText(Transform parent, string name, Vector2 anchor, Vector2 pivot,
            Vector2 anchoredPosition, int fontSize, Color color, string text)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);

            RectTransform rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = anchoredPosition;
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
            for (int i = 0; i < heartImages.Length; i++)
            {
                if (i < lives)
                {
                    heartImages[i].color = Color.white;
                }
                else
                {
                    heartImages[i].color = new Color(0.4f, 0.4f, 0.4f, 0.4f);
                }
            }
        }
    }
}




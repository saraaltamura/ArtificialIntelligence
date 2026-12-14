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

        // Start panel.
        private GameObject startPanel;

        // Runtime state.
        private readonly List<Planet> planets = new List<Planet>();
        private Inhabitant currentInhabitant;
        private int currentIndex;
        private readonly List<QueueItem> queue = new List<QueueItem>(10);

        /// <summary>
        /// An item in the sorting queue: either an inhabitant or an object,
        /// with its associated planet index for matching.
        /// </summary>
        private struct QueueItem
        {
            public Color color;
            public bool isObject;
            public int planetIndex;
        }
        private int lives;
        private bool gameOver;

        private Camera mainCamera;
        private bool isDragging;
        private Vector3 dragOffset;

/// <summary>
/// Timer for the game session (60 seconds).
/// </summary>
private CountdownTimer timer;

/// <summary>
/// UI Text element displaying the remaining time at top-left.
/// </summary>
[SerializeField] private Text timerText;

/// <summary>
/// Orbitron Bold font for styling the timer text.
/// </summary>
[SerializeField] private Font orbitronFont;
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

            ResetGameState();;

            // Build the sorting queue: 5 inhabitants + 5 objects, shuffled.
            // Inhabitants use colors from SortingConfig.Pairs.
            // Objects are assigned planet indices matching the planet color scheme:
            //   object_cyberpunk_v1  -> planet 0 (cyberpunk neon)
            //   object_steampunk_v1  -> planet 1 (steampunk)
            //   object_biolum_v1     -> planet 2 (bioluminescent)
            //   object_candy_v2      -> planet 3 (retro sci-fi / candy)
            //   object_crystal_v1    -> planet 4 (alien crystal)
            queue.Clear();

            Color[] objectPlanetColors = new[]
            {
                new Color(1f, 0f, 1f, 1f), // cyberpunk -> planet 0
                new Color(1f, 0.65f, 0f, 1f), // steampunk -> planet 1
                new Color(0f, 0.8f, 0.8f, 1f), // biolum -> planet 2
                new Color(1f, 0.5f, 0f, 1f), // candy -> planet 3
                new Color(0f, 1f, 0.5f, 1f) // crystal -> planet 4
            };

            // Add 5 inhabitants
            for (int i = 0; i < Tuning.TotalInhabitants; i++)
            {
                QueueItem item = new QueueItem
                {
                    color = sortingConfig.Pairs[i].inhabitantColor,
                    isObject = false,
                    planetIndex = i
                };
                queue.Add(item);
            }

            // Add 5 objects
            for (int i = 0; i < Tuning.TotalObjects; i++)
            {
                QueueItem item = new QueueItem
                {
                    color = sortingConfig.Pairs[i].planetColor,
                    isObject = true,
                    planetIndex = i
                };
                queue.Add(item);
            }

            // Shuffle the queue
            for (int i = 0; i < queue.Count; i++)
            {
                int swapIndex = Random.Range(i, queue.Count);
                QueueItem temp = queue[i];
                queue[i] = queue[swapIndex];
                queue[swapIndex] = temp;
            }

            if (sortingConfig == null)
            {
#if UNITY_EDITOR
                sortingConfig = EnsureConfig();
/// <summary>
/// Initialize the countdown timer and UI text.
/// </summary>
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
            InitializeTimer();
        }
        private void InitializeTimer()
        {
            timer = new CountdownTimer(Tuning.TimeLimitSeconds);
            Canvas canvas = FindObjectOfType<Canvas>();

            GameObject timerGo = new GameObject("TimerText", typeof(RectTransform), typeof(Text));
            timerGo.transform.SetParent(canvas.transform, false);
            Text txt = timerGo.GetComponent<Text>();
            timerText = txt;
            txt.font = Resources.Load<Font>("Fonts/Orbitron-Bold");
            txt.fontSize = 36;
            txt.color = Color.cyan;
            txt.alignment = TextAnchor.UpperLeft;
            txt.rectTransform.anchorMin = new Vector2(0, 1);
            txt.rectTransform.anchorMax = new Vector2(0, 1);
            txt.rectTransform.pivot = new Vector2(0, 1);
            txt.rectTransform.anchoredPosition = new Vector2(100f, -122f);
            txt.rectTransform.sizeDelta = new Vector2(300f, 50f);

            UpdateTimerDisplay();
        }
        private void Update()
        {
            if (gameOver || sortingConfig == null || sortingConfig.Pairs.Count == 0)
            {
                return;
            }

            // Pause timer while the Start Panel is active.
            if (startPanel == null || !startPanel.activeInHierarchy)
            {
                // Show the timer UI when the start panel is not active.
                if (timerText != null) timerText.gameObject.SetActive(true);

                // Tick the countdown timer while the game is running.
                timer.Tick(Time.deltaTime);
                UpdateTimerDisplay();

                // If the timer has expired and the player hasn't won yet, lose.
                if (timer.IsExpired && currentIndex < 10)
                {
                    gameOver = true;
                    currentInhabitant.SetActive(false);
                    ShowEndPanel(false); // false = lose
                    // Player drag input is blocked because gameOver = true causes Update to return early.
                }
            }
            else
            {
                // Hide the timer UI while the start panel is active.
                if (timerText != null) timerText.gameObject.SetActive(false);
            }

            HandleInput();
        }

        /// <summary>
        /// Updates the timer UI text showing "Time: X" where X is the remaining seconds rounded up.
        /// </summary>
        private void UpdateTimerDisplay()
        {
            if (timerText == null) return;
            float remaining = timer.Remaining;
            int displayed = Mathf.CeilToInt(remaining);
            timerText.text = $"Time: {displayed}";
        }

        private void HandleInput()
        {
            // Block drag input while the Start Panel is active.
            if (startPanel != null && startPanel.activeInHierarchy)
            {
                return;
            }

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

            if (currentIndex >= 10)
            {
                // All 10 items (inhabitants + objects) placed correctly: show full-screen win panel.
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

                // --- Sprite on a child, sized to match the collider ---
                SpriteRenderer baseSr = go.GetComponent<SpriteRenderer>();
                Sprite planetSprite = Resources.Load<Sprite>("Sprites/" + Tuning.PlanetSpriteNames[i]);
                if (planetSprite != null)
                {
                    if (baseSr != null) baseSr.enabled = false; // hide the old coloured circle
                    GameObject visual = new GameObject("Visual");
                    visual.transform.SetParent(go.transform, false);
                    SpriteRenderer vsr = visual.AddComponent<SpriteRenderer>();
                    vsr.sprite = planetSprite;
                    float targetSize = Tuning.PlanetRadii[i] * 2f * Tuning.PlanetSize;
                    visual.transform.localScale = Vector3.one * (targetSize / planetSprite.bounds.size.x);
                }
                planets.Add(planet);
            }
        }

        private void SpawnInhabitant(int index)
        {
            if (currentInhabitant != null)
            {
                Destroy(currentInhabitant.gameObject);
            }

            QueueItem item = queue[index];
            GameObject go = new GameObject("Inhabitant");
            go.transform.position = new Vector3(Tuning.SortingSlot.x, Tuning.SortingSlot.y, 0f);

            currentInhabitant = go.AddComponent<Inhabitant>();
            currentInhabitant.Setup(item.color);

            // --- Sprite on a child, after Setup so it is not overwritten ---
            if (item.isObject)
            {
                // Load object sprite and scale by ObjectSize
                Sprite objectSprite = Resources.Load<Sprite>("Sprites/" + Tuning.ObjectSpriteNames[item.planetIndex]);
                if (objectSprite != null)
                {
                    SpriteRenderer baseSr = go.GetComponent<SpriteRenderer>();
                    if (baseSr != null) baseSr.enabled = false; // hide the magenta square
                    GameObject visual = new GameObject("Visual");
                    visual.transform.SetParent(go.transform, false);
                    SpriteRenderer vsr = visual.AddComponent<SpriteRenderer>();
                    vsr.sprite = objectSprite;
                    vsr.sortingOrder = 10; // above planets and glow
                    visual.transform.localScale = Vector3.one * (Tuning.ObjectSize / objectSprite.bounds.size.x);
                }
            }
            else
            {
                // Inhabitant sprite (original logic)
                Sprite inhabSprite = Resources.Load<Sprite>("Sprites/" + Tuning.InhabitantSpriteNames[item.planetIndex]);
                if (inhabSprite != null)
                {
                    SpriteRenderer baseSr = go.GetComponent<SpriteRenderer>();
                    if (baseSr != null) baseSr.enabled = false; // hide the magenta square
                    GameObject visual = new GameObject("Visual");
                    visual.transform.SetParent(go.transform, false);
                    SpriteRenderer vsr = visual.AddComponent<SpriteRenderer>();
                    vsr.sprite = inhabSprite;
                    vsr.sortingOrder = 10; // above planets and glow
                    visual.transform.localScale = Vector3.one * (Tuning.InhabitantSize / inhabSprite.bounds.size.x);
                }
            }
        }
        private void BuildSprites()
{
    Canvas canvas = FindOrCreateCanvas();
    mainCamera = canvas.GetComponent<Camera>();
    if (mainCamera == null) mainCamera = GetComponent<Camera>();

    // --- Background (world-space SpriteRenderer, fills the camera) ---
    GameObject bgGo = new GameObject("Background");
    backgroundRenderer = bgGo.AddComponent<SpriteRenderer>();
    backgroundRenderer.sortingOrder = -1000;
    Sprite bgSprite = Resources.Load<Sprite>("Sprites/" + Tuning.BackgroundSpriteNames[0]);
    float camAspect = (float)Screen.width / Screen.height;
    float bgWidth = mainCamera.orthographicSize * 2f * camAspect;
    float bgHeight = mainCamera.orthographicSize * 2f;
    bgGo.transform.position = new Vector3(mainCamera.transform.position.x, mainCamera.transform.position.y, 0f);
    if (bgSprite != null)
    {
        backgroundRenderer.sprite = bgSprite;
        Vector2 s = bgSprite.bounds.size;
        bgGo.transform.localScale = new Vector3(bgWidth / s.x, bgHeight / s.y, 1f);
    }

    // --- Glow at the sorting slot (world space, pulsed by PulseGlow) ---
    GameObject glowObj = new GameObject("CentralGlow");
    glowObj.transform.position = new Vector3(Tuning.SortingSlot.x, Tuning.SortingSlot.y, 0f);
    SpriteRenderer glowSr = glowObj.AddComponent<SpriteRenderer>();
    glowRenderer = glowSr;
    glowSr.sortingOrder = -1; // above background, behind the inhabitant
    Texture2D tex = new Texture2D(64, 64);
    Color[] pixels = new Color[64 * 64];
    for (int i = 0; i < pixels.Length; i++)
    {
        float dx = (i % 64) / 32f - 1f;
        float dy = (i / 64) / 32f - 1f;
        float dist = Mathf.Sqrt(dx * dx + dy * dy);
        pixels[i] = dist > 1f ? Color.clear : new Color(1f, 1f, 1f, 1f - dist);
    }
    tex.SetPixels(pixels);
    tex.Apply();
    glowSr.sprite = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f / Tuning.GlowSize);
    glowSr.color = Color.cyan;
    PulseGlow pg = glowObj.AddComponent<PulseGlow>();
    pg.pulseSpeed = 2f;
    pg.minAlpha = 0.3f;
    pg.maxAlpha = 0.7f;
    pg.scaleAmp = 0.15f;

    // --- Hearts (UI, top-right) ---
    heartImages = new Image[3];
    float yTop = -20f;
    float spacing = 90f;
    for (int i = 0; i < 3; i++)
    {
        GameObject heartGo = new GameObject("Heart_" + i, typeof(RectTransform));
        heartGo.transform.SetParent(canvas.transform, false);
        RectTransform heartRt = heartGo.GetComponent<RectTransform>();
        heartRt.anchorMin = new Vector2(1f, 1f);
        heartRt.anchorMax = new Vector2(1f, 1f);
        heartRt.pivot = new Vector2(1f, 1f);
        heartRt.sizeDelta = new Vector2(80f, 80f);
        heartRt.anchoredPosition = new Vector2(-100f - i * spacing, -100f);
        Image heartImg = (Image)heartGo.AddComponent(typeof(Image));
        heartImg.sprite = Resources.Load<Sprite>("Sprites/" + Tuning.HeartSpriteName);
        heartImg.type = Image.Type.Simple;
        heartImg.preserveAspect = true;
        heartImg.color = Color.white;
        heartImages[i] = heartImg;
    }

    // --- Instruction text (UI, top-center) ---
    GameObject instructionGo = new GameObject("InstructionText", typeof(RectTransform));
    instructionGo.transform.SetParent(canvas.transform, false);
    RectTransform instructionRt = instructionGo.GetComponent<RectTransform>();
    instructionRt.anchorMin = new Vector2(0.5f, 1f);
    instructionRt.anchorMax = new Vector2(0.5f, 1f);
    instructionRt.pivot = new Vector2(0.5f, 1f);
    instructionRt.sizeDelta = new Vector2(1400f, 60f);
    instructionRt.anchoredPosition = new Vector2(0f, -110f);

    Text instructionText = instructionGo.AddComponent<Text>();
    instructionText.text = Tuning.InstructionText;
    instructionText.fontSize = Tuning.InstructionFontSize;
    instructionText.color = Tuning.InstructionColor;
    instructionText.alignment = TextAnchor.MiddleCenter;

    // Try to load Orbitron-Bold font from Resources; fall back to dynamic font.
    Font orbitronFont = Resources.Load<Font>("Fonts/Orbitron-Bold");
    if (orbitronFont != null)
    {
        instructionText.font = orbitronFont;
    }
    else
    {
        instructionText.font = Font.CreateDynamicFontFromOSFont("Arial", Tuning.InstructionFontSize);
        if (instructionText.font == null)
        {
            instructionText.font = Font.CreateDynamicFontFromOSFont("Sans Serif", Tuning.InstructionFontSize);
        }
    }


    // --- End panels ---
    BuildEndPanel(canvas.transform, "WinPanel", Tuning.WinMessage, out winPanel);
    BuildEndPanel(canvas.transform, "LosePanel", Tuning.LoseMessage, out losePanel);
    winPanel.SetActive(false);
    losePanel.SetActive(false);

    // --- Start panel ---
    BuildStartPanel(canvas.transform);
    startPanel.SetActive(true);  // Start panel is active when game launches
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
        private void ResetGameState()
        {
            lives = Tuning.StartingLives;
            currentIndex = 0;
            gameOver = false;
            timer?.Reset();
        }

        private void OnPlayAgain()
        {
            lives = Tuning.StartingLives;
            currentIndex = 0;
            gameOver = false;
            winPanel.SetActive(false);
            losePanel.SetActive(false);
            UpdateLivesUI();
            
            // Re-build and shuffle the queue
            queue.Clear();

            Color[] objectPlanetColors = new[]
            {
                new Color(1f, 0f, 1f, 1f), // cyberpunk -> planet 0
                new Color(1f, 0.65f, 0f, 1f), // steampunk -> planet 1
                new Color(0f, 0.8f, 0.8f, 1f), // biolum -> planet 2
                new Color(1f, 0.5f, 0f, 1f), // candy -> planet 3
                new Color(0f, 1f, 0.5f, 1f) // crystal -> planet 4
            };

            // Add 5 inhabitants
            for (int i = 0; i < Tuning.TotalInhabitants; i++)
            {
                QueueItem item = new QueueItem
                {
                    color = sortingConfig.Pairs[i].inhabitantColor,
                    isObject = false,
                    planetIndex = i
                };
                queue.Add(item);
            }

            // Add 5 objects
            for (int i = 0; i < Tuning.TotalObjects; i++)
            {
                QueueItem item = new QueueItem
                {
                    color = sortingConfig.Pairs[i].planetColor,
                    isObject = true,
                    planetIndex = i
                };
                queue.Add(item);
            }

            // Shuffle the queue
            for (int i = 0; i < queue.Count; i++)
            {
                int swapIndex = Random.Range(i, queue.Count);
                QueueItem temp = queue[i];
                queue[i] = queue[swapIndex];
                queue[swapIndex] = temp;
            }

            SpawnInhabitant(0);
        }

        private void OnStartPlay()
        {
            // Hide the Start Panel, enable drag input, and start the timer.
            startPanel.SetActive(false);

            // Show the timer UI when the start panel is hidden.
            if (timerText != null) timerText.gameObject.SetActive(true);

            // Timer starts automatically when the panel is hidden (Update will tick it now).
            // Player drag input is already enabled (HandleInput checks for start panel).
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
            text.font = Resources.Load<Font>("Fonts/Orbitron-Bold");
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
            bText.font = Resources.Load<Font>("Fonts/Orbitron-Bold");
            if (bText.font == null)
            {
                bText.font = Font.CreateDynamicFontFromOSFont("Sans Serif", Tuning.EndButtonFontSize);
            }
        }

        private void BuildStartPanel(Transform parent)
    {
        // Full-screen start panel background image.
        startPanel = new GameObject("StartPanel");
        startPanel.transform.SetParent(parent, false);

        RectTransform panelRect = startPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = Vector2.zero;

        Image panelImage = startPanel.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.7f);

        // Start screen sprite as full-canvas background.
        GameObject startScreenGo = new GameObject("StartScreen");
        startScreenGo.transform.SetParent(startPanel.transform, false);
        RectTransform startScreenRect = startScreenGo.AddComponent<RectTransform>();
        startScreenRect.anchorMin = Vector2.zero;
        startScreenRect.anchorMax = Vector2.one;
        startScreenRect.anchoredPosition = Vector2.zero;
        startScreenRect.sizeDelta = Vector2.zero;

        Image startScreenImage = startScreenGo.AddComponent<Image>();
        Sprite startScreenSprite = Resources.Load<Sprite>(Tuning.StartScreenSpriteName);
        if (startScreenSprite != null)
        {
            startScreenImage.sprite = startScreenSprite;
        }
        else
        {
            // Fallback: solid cyan color if sprite not found.
            startScreenImage.color = Color.cyan;
        }
        startScreenImage.raycastTarget = false;

        // Narrative story text on the right half of the screen, inside a box.
        GameObject storyGo = new GameObject("StoryText", typeof(RectTransform));
        storyGo.transform.SetParent(startPanel.transform, false);
        RectTransform storyRect = storyGo.GetComponent<RectTransform>();
        storyRect.anchorMin = Tuning.StartStoryAnchorMin;
        storyRect.anchorMax = Tuning.StartStoryAnchorMax;
        storyRect.pivot = new Vector2(0.5f, 0.5f);
        storyRect.anchoredPosition = Vector2.zero;
        storyRect.sizeDelta = Vector2.zero;

        Text storyText = storyGo.AddComponent<Text>();
        storyText.text = Tuning.StartPanelNarrativeText;
        storyText.fontSize = Tuning.StartPanelFontSize;
        storyText.color = Tuning.StartTextColor;
        storyText.alignment = TextAnchor.MiddleLeft;

        // Dynamic Orbitron-Bold font.
        Font orbitronFont = Resources.Load<Font>("Fonts/Orbitron-Bold");
        if (orbitronFont != null)
        {
            storyText.font = orbitronFont;
        }
        else
        {
            storyText.font = Font.CreateDynamicFontFromOSFont("Arial", Tuning.StartPanelFontSize);
        }

        // "Play" button on the right, under the story text.
        GameObject playGo = new GameObject("PlayButton", typeof(RectTransform));
        playGo.transform.SetParent(startPanel.transform, false);
        RectTransform playRect = playGo.GetComponent<RectTransform>();
        playRect.anchorMin = new Vector2(0.75f, 0.33f);
        playRect.anchorMax = new Vector2(0.75f, 0.33f);
        playRect.pivot = new Vector2(0.5f, 0.5f);
        playRect.anchoredPosition = Vector2.zero;
        playRect.sizeDelta = new Vector2(400f, 90f);

        Image playImage = playGo.AddComponent<Image>();
        playImage.color = new Color(1f, 1f, 1f, 0.95f);

        Button playButton = playGo.AddComponent<Button>();
        playButton.targetGraphic = playImage;

        GameObject playTextGo = new GameObject("ButtonText", typeof(Text));
        playTextGo.transform.SetParent(playGo.transform, false);
        Text playText = playTextGo.GetComponent<Text>();
        playText.text = Tuning.StartButtonLabel;
        playText.fontSize = Tuning.StartButtonFontSize;
        playText.color = Color.black;
        playText.alignment = TextAnchor.MiddleCenter;

        // Dynamic Orbitron-Bold font for button.
        Font buttonFont = Resources.Load<Font>("Fonts/Orbitron-Bold");
        if (buttonFont != null)
        {
            playText.font = buttonFont;
        }
        else
        {
            playText.font = Font.CreateDynamicFontFromOSFont("Sans Serif", Tuning.StartButtonFontSize);
        }

        // Button click listener: hide start panel, enable drag input, start timer.
        playButton.onClick.AddListener(OnStartPlay);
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




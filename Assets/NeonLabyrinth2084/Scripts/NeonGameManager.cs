using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

namespace NeonLabyrinth2084
{
    public class NeonGameManager : MonoBehaviour
    {
        public static NeonGameManager Instance { get; private set; }

        [Header("Scene References")]
        public BoardTiltController board;
        public Rigidbody marble;
        public CameraFollowShake cameraRig;
        public LineRenderer replayLine;
        public AudioLowPassFilter musicFilter;
        public AudioSource musicSource;

        [Header("HUD")]
        public Text timerText;
        public Text counterText;
        public Text statusText;
        public RectTransform tiltKnob;
        public GameObject pausePanel;
        public GameObject winPanel;
        public Text winTitleText;
        public Text winStatsText;
        public Text winReplayText;

        [Header("Replay")]
        public float replaySampleInterval = 0.06f;
        public float replaySpeed = 10f;

        [Header("Physics Feel")]
        public float gravityStrength = 42f;
        public float extraGravityAcceleration = 18f;
        public float groundedResistance = 1.85f;
        public float boardAdhesion = 9f;
        public float airResistance = 0.1f;
        public float maxMarbleSpeed = 18f;

        int collected;
        int totalCollectibles;
        float timer;
        float sampleTimer;
        bool finished;
        bool paused;
        Vector3 checkpoint;
        Vector3 lastSafeMarblePosition;
        readonly List<Vector3> marblePath = new List<Vector3>();

        void Awake()
        {
            Instance = this;
        }

        void Start()
        {
            Physics.gravity = Vector3.down * gravityStrength;
            EnsureEventSystem();
            EnsureWinPanel();
            SoftenGravityWells();
            totalCollectibles = FindObjectsByType<DataFragment>(FindObjectsSortMode.None).Length;
            if (marble != null)
            {
                TuneMarblePhysics();
                checkpoint = marble.position;
                lastSafeMarblePosition = marble.position;
                AddReplayPoint(marble.position);
            }
            if (pausePanel != null)
                pausePanel.SetActive(false);
            if (winPanel != null)
                winPanel.SetActive(false);
            EnsureGraphicPolish();
            EnsureSceneVariant();
            EnsureAmbientDust();
            UpdateHud();
        }

        void FixedUpdate()
        {
            if (finished || paused || marble == null)
                return;

            ApplyExtraGravity();
            ApplyNaturalResistance();
            StabilizeMarbleOnBoard();
        }

        void Update()
        {
            bool pausePressed = false;
#if ENABLE_INPUT_SYSTEM
            pausePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
            pausePressed = Input.GetKeyDown(KeyCode.Escape);
#endif
            if (pausePressed && !finished)
                SetPaused(!paused);

            if (finished)
            {
                if (WasKeyPressed(KeyCode.R))
                    RestartLevel();
                if (WasKeyPressed(KeyCode.N))
                    LoadNextLevel();
                if (WasKeyPressed(KeyCode.M) || WasKeyPressed(KeyCode.Q))
                    QuitToMenu();
                return;
            }

            if (paused || finished)
                return;

            timer += Time.deltaTime;
            sampleTimer += Time.deltaTime;
            if (marble != null && sampleTimer >= replaySampleInterval)
            {
                sampleTimer = 0f;
                AddReplayPoint(marble.position);
            }
            UpdateHud();
        }

        public void Collect(DataFragment fragment)
        {
            collected++;
            UpdateHud();
        }

        public void SetCheckpoint(Vector3 position)
        {
            checkpoint = position + Vector3.up * 0.7f;
            FlashStatus("CHECKPOINT SYNCED");
        }

        public void Respawn()
        {
            if (marble == null)
                return;
            marble.linearVelocity = Vector3.zero;
            marble.angularVelocity = Vector3.zero;
            marble.position = checkpoint;
            if (board != null)
                board.ResetTilt();
            FlashStatus("SIGNAL RESTORED");
        }

        public void Finish()
        {
            if (finished)
                return;
            finished = true;
            AddReplayPoint(marble.position);
            if (board != null)
                board.inputEnabled = false;
            if (marble != null)
            {
                marble.linearVelocity = Vector3.zero;
                marble.angularVelocity = Vector3.zero;
                marble.isKinematic = true;
            }
            ShowWinPanel("ESCAPE COMPLETE", "Preparing route replay...");
            FlashStatus("ESCAPE ROUTE COMPLETE");
            StartCoroutine(ReplayRoutine());
        }

        System.Collections.IEnumerator ReplayRoutine()
        {
            yield return new WaitForSeconds(0.6f);

            if (cameraRig != null)
                cameraRig.BeginReplayView();

            if (replayLine != null)
                replayLine.positionCount = 0;

            if (marble != null && marblePath.Count > 1)
            {
                if (winReplayText != null)
                    winReplayText.text = "REPLAYING ROUTE";

                for (int i = 1; i < marblePath.Count; i++)
                {
                    Vector3 from = marblePath[i - 1];
                    Vector3 to = marblePath[i];
                    float segmentTime = Mathf.Max(0.01f, Vector3.Distance(from, to) / replaySpeed);
                    float elapsed = 0f;
                    while (elapsed < segmentTime)
                    {
                        elapsed += Time.deltaTime;
                        float t = Mathf.Clamp01(elapsed / segmentTime);
                        Vector3 replayPosition = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t));
                        marble.position = replayPosition;
                        UpdateReplayLine(i, replayPosition);
                        yield return null;
                    }
                }
            }

            ShowWinPanel("ESCAPE COMPLETE", "Time " + FormatTimer(timer) + "   Data " + collected + " / " + totalCollectibles + "   N: NEXT");
            if (winReplayText != null)
                winReplayText.text = "ROUTE REPLAY COMPLETE";
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void QuitToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("TheTerminal");
        }

        public void LoadNextLevel()
        {
            Time.timeScale = 1f;
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex > 0 && nextIndex < SceneManager.sceneCountInBuildSettings)
                SceneManager.LoadScene(nextIndex);
            else
                SceneManager.LoadScene("TheTerminal");
        }

        public void SetPaused(bool value)
        {
            paused = value;
            Time.timeScale = paused ? 0f : 1f;
            if (pausePanel != null)
                pausePanel.SetActive(paused);
            if (musicFilter != null)
                musicFilter.cutoffFrequency = paused ? 650f : 22000f;
        }

        void UpdateHud()
        {
            if (timerText != null)
                timerText.text = FormatTimer(timer);
            if (counterText != null)
                counterText.text = collected + " / " + totalCollectibles;
            if (tiltKnob != null && board != null)
                tiltKnob.anchoredPosition = new Vector2(board.CurrentTilt.y / board.maxTilt, board.CurrentTilt.x / board.maxTilt) * 28f;
            if (musicSource != null)
                musicSource.pitch = Mathf.Lerp(1f, 1.12f, Mathf.Clamp01(timer / 90f));
        }

        void EnsureSceneVariant()
        {
            if (!SceneManager.GetActiveScene().name.Contains("Overdrive") || board == null)
                return;
            if (board.transform.Find("Overdrive Runtime Hazards") != null)
                return;

            var root = new GameObject("Overdrive Runtime Hazards");
            root.transform.SetParent(board.transform, false);

            Material pink = RuntimeNeonMaterial("Overdrive Pink", new Color(1f, 0.05f, 0.75f) * 3.5f);
            Material cyan = RuntimeNeonMaterial("Overdrive Cyan", Color.cyan * 3.2f);
            Material green = RuntimeNeonMaterial("Overdrive Green", Color.green * 2.8f);

            GameObject sweepingGate = RuntimeCube("Overdrive Sweeping Gate", new Vector3(0f, 0.96f, 0.4f), new Vector3(5.4f, 0.38f, 0.3f), pink, root.transform);
            MovingPlatform gateMotion = sweepingGate.AddComponent<MovingPlatform>();
            gateMotion.localTravel = new Vector3(0f, 0f, 4.8f);
            gateMotion.speed = 1.7f;

            GameObject narrowBridge = RuntimeCube("Overdrive Narrow Bridge", new Vector3(2.1f, 0.44f, -5.8f), new Vector3(4.7f, 0.32f, 0.82f), green, root.transform);
            MovingPlatform bridgeMotion = narrowBridge.AddComponent<MovingPlatform>();
            bridgeMotion.localTravel = new Vector3(0f, 0f, 1.55f);
            bridgeMotion.speed = 1.25f;

            GameObject well = RuntimeSphere("Overdrive Gravity Well", new Vector3(-5.8f, 0.9f, 1.8f), Vector3.one * 0.58f, cyan, root.transform);
            GravityWell gravityWell = well.AddComponent<GravityWell>();
            gravityWell.pullStrength = 9f;
            gravityWell.radius = 4.4f;
            gravityWell.maxPullAcceleration = 6.5f;
            gravityWell.swirlStrength = 1.2f;
            gravityWell.pulseLight = well.AddComponent<Light>();
            gravityWell.pulseLight.color = Color.cyan;
            gravityWell.pulseLight.range = 6f;

            GameObject spinner = RuntimeCube("Overdrive Spinner Arm", new Vector3(-1.2f, 0.92f, 5.2f), new Vector3(4.2f, 0.24f, 0.24f), pink, root.transform);
            MovingPlatform spinnerMotion = spinner.AddComponent<MovingPlatform>();
            spinnerMotion.localTravel = new Vector3(0f, 0f, 1.2f);
            spinnerMotion.speed = 2.2f;

            FlashStatus("OVERDRIVE GRID ONLINE");
        }

        void EnsureGraphicPolish()
        {
            if (board == null)
                return;

            NeonGraphicPolish polish = FindFirstObjectByType<NeonGraphicPolish>();
            if (polish == null)
                polish = gameObject.AddComponent<NeonGraphicPolish>();
            polish.board = board.transform;
            polish.Build();

            ExternalGraphicPanels external = gameObject.GetComponent<ExternalGraphicPanels>();
            if (external == null)
                external = gameObject.AddComponent<ExternalGraphicPanels>();
            external.mode = ExternalGraphicPanels.PanelMode.BoardDecals;
            external.targetRoot = board.transform;
            external.BuildBoardGraphics();
        }

        void EnsureAmbientDust()
        {
            if (FindFirstObjectByType<AmbientNeonDust>() != null)
                return;
            var dustObj = new GameObject("Ambient Atmosphere");
            var dust = dustObj.AddComponent<AmbientNeonDust>();
            dust.areaSize = 22f;
            dust.heightRange = 8f;
            dust.emissionRate = 10f;
        }

        Material RuntimeNeonMaterial(string name, Color emission)
        {
            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            material.name = name;
            material.SetColor("_BaseColor", emission * 0.22f);
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
            material.SetFloat("_Metallic", 0.2f);
            material.SetFloat("_Smoothness", 0.85f);
            return material;
        }

        GameObject RuntimeCube(string name, Vector3 localPosition, Vector3 localScale, Material material, Transform parent)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPosition;
            obj.transform.localScale = localScale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        GameObject RuntimeSphere(string name, Vector3 localPosition, Vector3 localScale, Material material, Transform parent)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.localPosition = localPosition;
            obj.transform.localScale = localScale;
            obj.GetComponent<Renderer>().sharedMaterial = material;
            return obj;
        }

        void FlashStatus(string text)
        {
            if (statusText == null)
                return;
            statusText.text = text;
            CancelInvoke(nameof(ClearStatus));
            Invoke(nameof(ClearStatus), 1.8f);
        }

        void ClearStatus()
        {
            if (statusText != null)
                statusText.text = string.Empty;
        }

        void AddReplayPoint(Vector3 position)
        {
            if (marblePath.Count > 0 && Vector3.Distance(marblePath[marblePath.Count - 1], position) < 0.08f)
                return;
            marblePath.Add(position);
        }

        void TuneMarblePhysics()
        {
            marble.useGravity = true;
            marble.isKinematic = false;
            marble.mass = 1.25f;
            marble.linearDamping = airResistance;
            marble.angularDamping = 0.04f;
            marble.interpolation = RigidbodyInterpolation.Interpolate;
            marble.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            marble.maxAngularVelocity = 80f;
            marble.maxDepenetrationVelocity = 4f;
            marble.solverIterations = 14;
            marble.solverVelocityIterations = 8;
            Physics.defaultSolverIterations = Mathf.Max(Physics.defaultSolverIterations, 12);
            Physics.defaultSolverVelocityIterations = Mathf.Max(Physics.defaultSolverVelocityIterations, 8);
            Physics.defaultMaxDepenetrationVelocity = 4f;

            MarbleMotionEffects effects = marble.GetComponent<MarbleMotionEffects>();
            if (effects == null)
                effects = marble.gameObject.AddComponent<MarbleMotionEffects>();
            effects.board = board != null ? board.transform : null;
        }

        void ApplyNaturalResistance()
        {
            if (board == null)
                return;

            Vector3 boardUp = board.transform.up;
            bool grounded = Physics.Raycast(marble.position + boardUp * 0.12f, -boardUp, out RaycastHit hit, 1.1f);
            if (grounded && !hit.collider.transform.IsChildOf(board.transform))
                grounded = false;

            Vector3 velocity = marble.linearVelocity;
            if (grounded)
            {
                Vector3 planarVelocity = Vector3.ProjectOnPlane(velocity, hit.normal);
                marble.AddForce(-planarVelocity * groundedResistance, ForceMode.Acceleration);
                marble.AddForce(-hit.normal * boardAdhesion, ForceMode.Acceleration);
                if (Vector3.Dot(marble.linearVelocity, hit.normal) < 0f)
                    marble.linearVelocity = Vector3.ProjectOnPlane(marble.linearVelocity, hit.normal);
            }

            if (velocity.magnitude > maxMarbleSpeed)
                marble.linearVelocity = velocity.normalized * maxMarbleSpeed;
        }

        void ApplyExtraGravity()
        {
            marble.AddForce(Vector3.down * extraGravityAcceleration, ForceMode.Acceleration);
        }

        void StabilizeMarbleOnBoard()
        {
            if (board == null)
                return;

            Vector3 local = board.transform.InverseTransformPoint(marble.position);
            bool insideTray = Mathf.Abs(local.x) < 8.8f && Mathf.Abs(local.z) < 8.8f;
            if (insideTray && local.y > 0.62f)
                lastSafeMarblePosition = marble.position;

            if (!insideTray || local.y >= 0.34f)
                return;

            local.y = 0.7f;
            marble.position = board.transform.TransformPoint(local);
            marble.linearVelocity = Vector3.ProjectOnPlane(marble.linearVelocity, board.transform.up) * 0.45f;
            marble.angularVelocity *= 0.5f;
        }

        void SoftenGravityWells()
        {
            GravityWell[] wells = FindObjectsByType<GravityWell>(FindObjectsSortMode.None);
            foreach (GravityWell well in wells)
            {
                well.pullStrength = Mathf.Min(well.pullStrength, 12f);
                well.maxPullAcceleration = Mathf.Min(well.maxPullAcceleration, 8f);
                well.radius = Mathf.Min(well.radius, 4.8f);
                well.innerDeadZone = Mathf.Max(well.innerDeadZone, 0.75f);
                well.swirlStrength = Mathf.Min(well.swirlStrength, 1.15f);
                well.planarPull = true;
            }
        }

        void UpdateReplayLine(int sampleIndex, Vector3 currentPosition)
        {
            if (replayLine == null)
                return;
            replayLine.positionCount = sampleIndex + 1;
            for (int j = 0; j < sampleIndex; j++)
                replayLine.SetPosition(j, marblePath[j] + Vector3.up * 0.08f);
            replayLine.SetPosition(sampleIndex, currentPosition + Vector3.up * 0.08f);
        }

        string FormatTimer(float value)
        {
            int minutes = Mathf.FloorToInt(value / 60f);
            int seconds = Mathf.FloorToInt(value % 60f);
            int centis = Mathf.FloorToInt((value * 100f) % 100f);
            return minutes.ToString("00") + ":" + seconds.ToString("00") + ":" + centis.ToString("00");
        }

        void ShowWinPanel(string title, string stats)
        {
            EnsureWinPanel();
            if (winPanel != null)
                winPanel.SetActive(true);
            if (winTitleText != null)
                winTitleText.text = title;
            if (winStatsText != null)
                winStatsText.text = stats;
        }

        void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null)
                return;
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            eventSystem.AddComponent<InputSystemUIInputModule>();
#else
            eventSystem.AddComponent<StandaloneInputModule>();
#endif
            DontDestroyOnLoad(eventSystem);
        }

        void EnsureWinPanel()
        {
            if (winPanel != null)
                return;

            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas == null)
                return;

            winPanel = new GameObject("Win Overlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            winPanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRt = winPanel.GetComponent<RectTransform>();
            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;
            winPanel.GetComponent<Image>().color = new Color(0f, 0f, 0.04f, 0.68f);

            winTitleText = MakeOverlayText("Win Title", winPanel.transform, "ESCAPE COMPLETE", 48, new Vector2(0f, 82f), new Vector2(620f, 70f), Color.cyan);
            winStatsText = MakeOverlayText("Win Stats", winPanel.transform, "", 28, new Vector2(0f, 22f), new Vector2(760f, 44f), Color.white);
            winReplayText = MakeOverlayText("Win Replay", winPanel.transform, "", 24, new Vector2(0f, -28f), new Vector2(760f, 38f), new Color(1f, 0.15f, 0.85f));

            Button restart = MakeOverlayButton("RESTART", winPanel.transform, new Vector2(-110f, -92f));
            restart.onClick.AddListener(RestartLevel);
            Button next = MakeOverlayButton("NEXT", winPanel.transform, new Vector2(110f, -92f));
            next.onClick.AddListener(LoadNextLevel);
            Button quit = MakeOverlayButton("MENU", winPanel.transform, new Vector2(0f, -150f));
            quit.onClick.AddListener(QuitToMenu);
            winPanel.SetActive(false);
        }

        Text MakeOverlayText(string name, Transform parent, string value, int size, Vector2 pos, Vector2 dims, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = dims;
            Text text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (text.font == null)
                text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.text = value;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            return text;
        }

        Button MakeOverlayButton(string label, Transform parent, Vector2 pos)
        {
            var go = new GameObject(label + " Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(180f, 44f);
            go.GetComponent<Image>().color = new Color(0f, 0.9f, 1f, 0.28f);
            Text buttonText = MakeOverlayText(label + " Text", go.transform, label, 22, Vector2.zero, Vector2.zero, Color.white);
            RectTransform textRt = buttonText.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;
            return go.GetComponent<Button>();
        }

        bool WasKeyPressed(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return false;
            if (key == KeyCode.R)
                return keyboard.rKey.wasPressedThisFrame;
            if (key == KeyCode.M)
                return keyboard.mKey.wasPressedThisFrame;
            if (key == KeyCode.N)
                return keyboard.nKey.wasPressedThisFrame;
            if (key == KeyCode.Q)
                return keyboard.qKey.wasPressedThisFrame;
            return false;
#else
            return Input.GetKeyDown(key);
#endif
        }
    }
}

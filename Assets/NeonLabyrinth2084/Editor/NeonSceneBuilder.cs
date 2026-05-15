using NeonLabyrinth2084;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace NeonLabyrinth2084.EditorTools
{
    public static class NeonSceneBuilder
    {
        const string Root = "Assets/NeonLabyrinth2084";
        const string MatRoot = Root + "/Materials";
        const string TexRoot = Root + "/Textures";
        const string SceneRoot = Root + "/Scenes";

        static Material matPlastic;
        static Material matStone;
        static Material matCopper;
        static Material matNeonCyan;
        static Material matNeonPink;
        static Material matNeonGreen;
        static Material matChrome;
        static Material matGlass;
        static PhysicsMaterial marblePhys;

        [MenuItem("Tools/Neon Labyrinth 2084/Build Game")]
        public static void BuildAll()
        {
            System.IO.Directory.CreateDirectory(Root);
            System.IO.Directory.CreateDirectory(MatRoot);
            System.IO.Directory.CreateDirectory(TexRoot);
            System.IO.Directory.CreateDirectory(SceneRoot);

            if (System.Array.IndexOf(UnityEditorInternal.InternalEditorUtility.tags, "Player") < 0)
                UnityEditorInternal.InternalEditorUtility.AddTag("Player");

            CreateMaterials();
            MakeTerminalScene();
            MakeGameScene("TheGrid", false);
            MakeGameScene("TheGridHard", true);
            MakeGameScene("TheGridOverdrive", true);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(SceneRoot + "/TheTerminal.unity", true),
                new EditorBuildSettingsScene(SceneRoot + "/TheGrid.unity", true),
                new EditorBuildSettingsScene(SceneRoot + "/TheGridOverdrive.unity", true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        static void CreateMaterials()
        {
            Texture2D plasticTex = MakeTexture("WeatheredPlasticGrid", new Color(0.08f, 0.07f, 0.10f), new Color(0.22f, 0.22f, 0.26f), 1);
            Texture2D copperTex = MakeTexture("CopperWirePattern", new Color(0.55f, 0.28f, 0.10f), new Color(1.0f, 0.55f, 0.18f), 2);
            Texture2D stoneTex = MakeTexture("RuinedCircuitStone", new Color(0.19f, 0.20f, 0.22f), new Color(0.02f, 0.95f, 0.85f), 0);

            matPlastic = Mat("Weathered Plastic Tray", new Color(0.07f, 0.07f, 0.10f), Color.black, 0.1f, 0.45f, plasticTex);
            matStone = Mat("Ruined Circuit Stone", new Color(0.22f, 0.23f, 0.25f), Color.black, 0.05f, 0.35f, stoneTex);
            matCopper = Mat("Oxidized Copper Rails", new Color(0.72f, 0.36f, 0.14f), new Color(0.9f, 0.25f, 0.05f) * 0.7f, 0.75f, 0.5f, copperTex);
            matNeonCyan = Mat("Neon Cyan", new Color(0.04f, 0.5f, 0.65f), Color.cyan * 4f, 0.2f, 0.8f);
            matNeonPink = Mat("Neon Pink", new Color(0.75f, 0.05f, 0.55f), new Color(1f, 0.05f, 0.75f) * 4f, 0.2f, 0.8f);
            matNeonGreen = Mat("Neon Green", new Color(0.2f, 0.8f, 0.25f), Color.green * 3f, 0.1f, 0.7f);
            matChrome = Mat("Chrome Marble", new Color(0.86f, 0.92f, 1f), new Color(0.08f, 0.18f, 0.25f), 1f, 0.96f);
            matGlass = Mat("Vacuum Tube Glass", new Color(0.15f, 0.38f, 0.45f, 0.45f), new Color(0.1f, 0.8f, 1f) * 1.6f, 0.05f, 0.85f);

            marblePhys = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(Root + "/MarblePhysics.physicMaterial");
            if (marblePhys == null)
            {
                marblePhys = new PhysicsMaterial("MarblePhysics");
                AssetDatabase.CreateAsset(marblePhys, Root + "/MarblePhysics.physicMaterial");
            }
            marblePhys.bounciness = 0f;
            marblePhys.dynamicFriction = 0.7f;
            marblePhys.staticFriction = 0.65f;
            marblePhys.frictionCombine = PhysicsMaterialCombine.Maximum;
            marblePhys.bounceCombine = PhysicsMaterialCombine.Minimum;
        }

        static Texture2D MakeTexture(string name, Color a, Color b, int mode)
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
            var random = new System.Random(2084 + name.Length);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float n = Mathf.PerlinNoise(x * 0.045f, y * 0.045f);
                    float grain = (float)random.NextDouble() * 0.18f;
                    bool grid = x % 42 < 2 || y % 42 < 2;
                    bool scratch = (x + y * 3) % 97 < 2;
                    bool stripe = ((x + y) % 24) < 9;
                    bool patina = (x * 7 + y * 11) % 89 < 5;
                    bool circuit = x % 48 < 3 || y % 48 < 3;
                    bool crack = (x * 13 + y * 17) % 113 < 3 || Mathf.Abs((x % 64) - (y % 64)) < 2;
                    Color c;
                    if (mode == 1)
                    {
                        c = Color.Lerp(a, b, n * 0.35f + grain);
                        if (grid)
                            c = Color.Lerp(c, b, 0.7f);
                        if (scratch)
                            c += new Color(0.12f, 0.12f, 0.13f);
                    }
                    else if (mode == 2)
                    {
                        c = stripe ? b : a;
                        c += new Color(grain, grain * 0.65f, grain * 0.35f);
                        if (patina)
                            c = new Color(0.04f, 0.48f, 0.42f);
                    }
                    else
                    {
                        c = Color.Lerp(a, new Color(0.28f, 0.29f, 0.32f), n + grain);
                        if (circuit)
                            c = Color.Lerp(c, b, 0.78f);
                        if (crack)
                            c = new Color(0.03f, 0.04f, 0.05f);
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            tex.Apply();
            string path = TexRoot + "/" + name + ".png";
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Material Mat(string name, Color baseColor, Color emission, float metallic, float smoothness, Texture tex = null)
        {
            string path = MatRoot + "/" + name + ".mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetColor("_BaseColor", baseColor);
            m.SetFloat("_Metallic", metallic);
            m.SetFloat("_Smoothness", smoothness);
            if (tex != null)
            {
                m.SetTexture("_BaseMap", tex);
                m.SetTextureScale("_BaseMap", new Vector2(3.5f, 3.5f));
            }
            if (emission.maxColorComponent > 0.01f)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission);
            }
            else
            {
                m.DisableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", Color.black);
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        static GameObject Cube(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (mat != null)
                go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static GameObject Cylinder(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (mat != null)
                go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static GameObject Sphere(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (mat != null)
                go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static Font BuiltinFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return font;
        }

        static Text MakeText(string name, Transform parent, string value, int size, TextAnchor anchor, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 dims, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = dims;
            var text = go.GetComponent<Text>();
            text.font = BuiltinFont();
            text.text = value;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = color;
            return text;
        }

        static void MakeTextMesh(string value, Vector3 pos, float size, Color color, Transform parent)
        {
            var go = new GameObject("Label - " + value, typeof(TextMesh));
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(20f, 0f, 0f);
            var tm = go.GetComponent<TextMesh>();
            tm.text = value;
            tm.fontSize = 64;
            tm.characterSize = size * 0.12f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = color;
        }

        static void AddVolume(string assetName)
        {
            var volumeGo = new GameObject("Neon Post Processing", typeof(Volume));
            var volume = volumeGo.GetComponent<Volume>();
            volume.isGlobal = true;
            string path = Root + "/" + assetName + ".asset";
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }
            Bloom bloom;
            if (!profile.TryGet(out bloom))
                bloom = profile.Add<Bloom>(true);
            bloom.active = true;
            bloom.intensity.Override(2.1f);
            bloom.threshold.Override(0.55f);
            ChromaticAberration ca;
            if (!profile.TryGet(out ca))
                ca = profile.Add<ChromaticAberration>(true);
            ca.active = true;
            ca.intensity.Override(0.22f);
            Vignette vig;
            if (!profile.TryGet(out vig))
                vig = profile.Add<Vignette>(true);
            vig.active = true;
            vig.intensity.Override(0.28f);
            volume.profile = profile;
        }

        static Button MakePauseButton(string label, Transform parent, Vector2 pos)
        {
            var go = new GameObject(label + " Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(190f, 44f);
            go.GetComponent<Image>().color = new Color(0.02f, 0.9f, 0.9f, 0.28f);
            MakeText(label + " Text", go.transform, label, 22, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.white);
            return go.GetComponent<Button>();
        }

        static void MakeTerminalScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.05f, 0.06f, 0.10f);
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 4.2f, -8.8f);
            camGo.transform.rotation = Quaternion.Euler(24f, 0f, 0f);
            camGo.GetComponent<Camera>().fieldOfView = 48f;

            var light = new GameObject("Magenta Key Light", typeof(Light)).GetComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.1f, 0.75f);
            light.intensity = 8f;
            light.range = 12f;
            light.transform.position = new Vector3(-3f, 4f, -3f);
            var light2 = new GameObject("Cyan Rim Light", typeof(Light)).GetComponent<Light>();
            light2.type = LightType.Point;
            light2.color = Color.cyan;
            light2.intensity = 5f;
            light2.range = 14f;
            light2.transform.position = new Vector3(3f, 3f, 2f);

            Cube("Desk slab", new Vector3(0f, -0.25f, 0f), new Vector3(8f, 0.35f, 4.5f), matPlastic);
            var terminal = new GameObject("Low Poly Cyber Terminal");
            Cube("Terminal base", new Vector3(0f, 0.35f, 0.6f), new Vector3(4.8f, 0.8f, 2.6f), matStone, terminal.transform);
            var screen = Cube("Neon screen", new Vector3(0f, 1.25f, 1.15f), new Vector3(4.2f, 1.8f, 0.18f), matNeonCyan, terminal.transform);
            screen.transform.localRotation = Quaternion.Euler(-12f, 0f, 0f);
            MakeTextMesh("NEON LABYRINTH 2084", new Vector3(0f, 2.45f, 1.04f), 0.28f, Color.cyan, terminal.transform);
            MakeTextMesh("ESCAPE", new Vector3(0f, 2.05f, 1.02f), 0.22f, new Color(1f, 0.15f, 0.8f), terminal.transform);

            var orbit = new GameObject("Rotating Marble Display");
            orbit.transform.position = new Vector3(0f, 1.05f, -1.1f);
            var marble = Sphere("Preview Chrome Marble", Vector3.zero, Vector3.one * 0.75f, matChrome, orbit.transform);
            marble.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            var orbitScript = orbit.AddComponent<MenuMarbleOrbit>();
            orbitScript.marble = marble.transform;
            var probe = new GameObject("Menu Reflection Probe", typeof(ReflectionProbe)).GetComponent<ReflectionProbe>();
            probe.transform.position = new Vector3(0f, 1.6f, -1f);
            probe.size = new Vector3(8f, 5f, 6f);
            probe.mode = ReflectionProbeMode.Realtime;

            string[] labels = { "NORMAL", "OVERDRIVE", "EXIT" };
            MainMenuButton3D.MenuAction[] actions =
            {
                MainMenuButton3D.MenuAction.StartGame,
                MainMenuButton3D.MenuAction.LevelSelect,
                MainMenuButton3D.MenuAction.Exit
            };
            string[] scenes = { "TheGrid", "TheGridOverdrive", "" };
            for (int i = 0; i < 3; i++)
            {
                var btn = Cube("3D Button - " + labels[i], new Vector3(-2.2f + i * 2.2f, 0.95f, -0.7f), new Vector3(1.55f, 0.25f, 0.7f), i == 1 ? matNeonCyan : matNeonPink, terminal.transform);
                var mb = btn.AddComponent<MainMenuButton3D>();
                mb.action = actions[i];
                mb.sceneName = scenes[i];
                mb.targetRenderer = btn.GetComponent<Renderer>();
                MakeTextMesh(labels[i], btn.transform.position + new Vector3(0f, 0.28f, -0.38f), labels[i].Length > 6 ? 0.14f : 0.2f, Color.white, null);
            }

            AddVolume("TerminalPostProcessing");
            EditorSceneManager.SaveScene(scene, SceneRoot + "/TheTerminal.unity");
        }

        static void AddMazeRails(Transform board, bool hard)
        {
            Cube("North copper rail", new Vector3(0f, 0.7f, 9f), new Vector3(18f, 1.2f, 0.35f), matCopper, board);
            Cube("South copper rail", new Vector3(0f, 0.7f, -9f), new Vector3(18f, 1.2f, 0.35f), matCopper, board);
            Cube("West copper rail", new Vector3(-9f, 0.7f, 0f), new Vector3(0.35f, 1.2f, 18f), matCopper, board);
            Cube("East copper rail", new Vector3(9f, 0.7f, 0f), new Vector3(0.35f, 1.2f, 18f), matCopper, board);
            Vector4[] rails =
            {
                new Vector4(-4f, 0f, 0.32f, 11f), new Vector4(2f, 2.2f, 0.32f, 8f), new Vector4(5.2f, -2.1f, 0.32f, 6.2f),
                new Vector4(-1.2f, -4.7f, 7.5f, 0.32f), new Vector4(-5.5f, 4.7f, 5.6f, 0.32f), new Vector4(4.7f, 6.5f, 5.2f, 0.32f),
                new Vector4(0.3f, -7f, 4.2f, 0.32f)
            };
            foreach (var r in rails)
                Cube("Copper maze wall", new Vector3(r.x, 0.62f, r.y), new Vector3(r.z, 1.1f, r.w), matCopper, board);
            if (!hard)
                return;
            Cube("Hard zig wall", new Vector3(-6.8f, -1f, 0f), new Vector3(0.3f, 1.1f, 5.2f), matCopper, board).transform.localRotation = Quaternion.Euler(0f, 24f, 0f);
            Cube("Hard gate wall", new Vector3(6.9f, 2.8f, 0f), new Vector3(0.3f, 1.1f, 5.5f), matCopper, board).transform.localRotation = Quaternion.Euler(0f, -18f, 0f);
        }

        static void MakeGameScene(string sceneName, bool hard)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.035f, 0.04f, 0.07f);
            Physics.gravity = new Vector3(0f, -42f, 0f);
            bool overdrive = sceneName.Contains("Overdrive");

            var sun = new GameObject("Cold Overhead Light", typeof(Light)).GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(0.65f, 0.82f, 1f);
            sun.intensity = 1.8f;
            sun.transform.rotation = Quaternion.Euler(55f, -35f, 0f);

            var boardGo = new GameObject("Tilt Board - Weathered Vaporwave Tray");
            var boardBody = boardGo.AddComponent<Rigidbody>();
            boardBody.isKinematic = true;
            boardBody.useGravity = false;
            boardBody.interpolation = RigidbodyInterpolation.Interpolate;
            boardBody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            var board = boardGo.AddComponent<BoardTiltController>();
            board.maxTilt = overdrive ? 18f : hard ? 16f : 14f;
            board.tiltSpeed = overdrive ? 12f : 10f;
            board.returnSpeed = 8f;
            Cube("Textured plastic tray floor", Vector3.zero, new Vector3(18f, 0.45f, 18f), matPlastic, boardGo.transform);
            AddMazeRails(boardGo.transform, hard);

            for (int i = 0; i < 9; i++)
            {
                var wire = Cylinder("Raised copper wire rail " + i, new Vector3(-8f + i * 2f, 0.78f, -8.7f), new Vector3(0.055f, 0.75f, 0.055f), matCopper, boardGo.transform);
                wire.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }

            var marble = Sphere("Chrome Marble Player", new Vector3(-7.2f, 1.2f, -7.2f), Vector3.one * 0.72f, matChrome);
            marble.tag = "Player";
            marble.GetComponent<SphereCollider>().material = marblePhys;
            var rb = marble.AddComponent<Rigidbody>();
            rb.mass = 1.25f;
            rb.linearDamping = 0.08f;
            rb.angularDamping = 0.04f;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.maxAngularVelocity = 80f;
            rb.maxDepenetrationVelocity = 4f;
            rb.solverIterations = 14;
            rb.solverVelocityIterations = 8;
            var audio = marble.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 0.75f;
            var impact = marble.AddComponent<MarbleImpactAudio>();
            impact.audioSource = audio;

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollowShake));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(-7f, 8f, -14f);
            camGo.GetComponent<Camera>().fieldOfView = 58f;
            camGo.transform.LookAt(marble.transform.position);
            var camRig = camGo.GetComponent<CameraFollowShake>();
            camRig.target = marble.transform;
            camRig.offset = new Vector3(0f, 8.5f, -9f);
            impact.cameraShake = camRig;

            var probe = new GameObject("Chrome Reflection Probe", typeof(ReflectionProbe)).GetComponent<ReflectionProbe>();
            probe.transform.position = new Vector3(0f, 3f, 0f);
            probe.size = new Vector3(24f, 10f, 24f);
            probe.mode = ReflectionProbeMode.Realtime;

            Vector3[] crystalPositions =
            {
                new Vector3(-6f, 1f, -2.5f), new Vector3(0f, 1f, -6.3f), new Vector3(4.4f, 1f, -0.9f),
                new Vector3(6.7f, 1f, 6.8f), new Vector3(-6.8f, 1f, 6.3f)
            };
            foreach (var p in crystalPositions)
            {
                var c = Cube("Data Fragment", p, Vector3.one * 0.45f, matNeonGreen, boardGo.transform);
                c.transform.localRotation = Quaternion.Euler(45f, 45f, 45f);
                c.GetComponent<BoxCollider>().isTrigger = true;
                c.AddComponent<DataFragment>();
                var l = c.AddComponent<Light>();
                l.color = Color.green;
                l.intensity = 1.8f;
                l.range = 3f;
            }

            var checkpoint = Cylinder("Checkpoint Sensor", new Vector3(-0.7f, 0.38f, 1.1f), new Vector3(1f, 0.07f, 1f), matNeonCyan, boardGo.transform);
            checkpoint.GetComponent<CapsuleCollider>().isTrigger = true;
            var cp = checkpoint.AddComponent<CheckpointTrigger>();
            cp.beaconRenderer = checkpoint.GetComponent<Renderer>();
            var finish = Cube("Neon Exit Gate", new Vector3(7.5f, 1.1f, 7.55f), new Vector3(1.8f, 2.1f, 0.22f), matNeonPink, boardGo.transform);
            finish.GetComponent<BoxCollider>().isTrigger = true;
            finish.AddComponent<FinishGate>();

            var kill = Cube("Void Kill Zone", new Vector3(0f, -4f, 0f), new Vector3(40f, 1f, 40f), null);
            kill.GetComponent<BoxCollider>().isTrigger = true;
            kill.GetComponent<Renderer>().enabled = false;
            kill.AddComponent<KillZone>();

            var fan = Cylinder("Vacuum Tube Fan Hub", new Vector3(-2.5f, 0.7f, -2.7f), new Vector3(0.5f, 0.18f, 0.5f), matGlass, boardGo.transform);
            fan.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            for (int i = 0; i < 4; i++)
            {
                var blade = Cube("Fan blade", fan.transform.localPosition + Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0.8f, 0.05f, 0f), new Vector3(1.2f, 0.08f, 0.22f), matNeonCyan, boardGo.transform);
                blade.transform.localRotation = Quaternion.Euler(0f, i * 90f, 0f);
            }
            var fanZone = Cube("Fan Wind Trigger", new Vector3(-2.5f, 1.2f, -0.6f), new Vector3(3.2f, 1.4f, 3.8f), null, boardGo.transform);
            fanZone.GetComponent<Renderer>().enabled = false;
            fanZone.GetComponent<BoxCollider>().isTrigger = true;
            fanZone.AddComponent<FanZone>().localForce = new Vector3(0f, 0f, 18f);

            var well = Sphere("Gravity Well Orb", new Vector3(4.2f, 0.9f, 3.3f), Vector3.one * 0.6f, matNeonPink, boardGo.transform);
            var gw = well.AddComponent<GravityWell>();
            gw.pullStrength = overdrive ? 12f : hard ? 11f : 9f;
            gw.radius = overdrive ? 4.8f : hard ? 4.6f : 4.2f;
            gw.maxPullAcceleration = overdrive ? 8f : 7f;
            gw.swirlStrength = overdrive ? 1.4f : 1.05f;
            gw.pulseLight = well.AddComponent<Light>();
            gw.pulseLight.color = new Color(1f, 0.05f, 0.75f);
            gw.pulseLight.range = 6f;

            var piston = Cylinder("Physical Piston Ram", new Vector3(1.5f, 0.9f, -1.1f), new Vector3(0.32f, 1.15f, 0.32f), matStone, boardGo.transform);
            piston.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            var prb = piston.AddComponent<Rigidbody>();
            prb.isKinematic = true;
            prb.interpolation = RigidbodyInterpolation.Interpolate;
            var po = piston.AddComponent<PistonObstacle>();
            po.localTravel = hard ? new Vector3(0f, 0f, 3.4f) : new Vector3(0f, 0f, 2.2f);
            po.speed = hard ? 2.3f : 1.6f;

            var platform = Cube("Moving Neon Platform", new Vector3(-4.5f, 0.38f, 3.5f), new Vector3(2.8f, 0.35f, 2.2f), matNeonCyan, boardGo.transform);
            platform.AddComponent<MovingPlatform>().localTravel = hard ? new Vector3(5f, 0f, 0f) : new Vector3(3f, 0f, 0f);

            if (hard)
            {
                for (int i = 0; i < 3; i++)
                {
                    var gear = Cylinder("Moving Gear Hazard " + i, new Vector3(-1.5f + i * 2.4f, 0.85f, 5.3f), new Vector3(0.8f, 0.16f, 0.8f), matCopper, boardGo.transform);
                    gear.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    gear.AddComponent<MovingPlatform>().localTravel = new Vector3(0f, 0f, 0.75f + i * 0.35f);
                }
            }

            if (overdrive)
            {
                var sweepingGate = Cube("Overdrive Sweeping Gate", new Vector3(0f, 0.95f, 0.4f), new Vector3(5.2f, 0.38f, 0.28f), matNeonPink, boardGo.transform);
                sweepingGate.AddComponent<MovingPlatform>().localTravel = new Vector3(0f, 0f, 4.8f);

                var secondWell = Sphere("Overdrive Gravity Well", new Vector3(-5.8f, 0.9f, 1.8f), Vector3.one * 0.55f, matNeonCyan, boardGo.transform);
                var secondGw = secondWell.AddComponent<GravityWell>();
                secondGw.pullStrength = 9f;
                secondGw.radius = 4.4f;
                secondGw.maxPullAcceleration = 6.5f;
                secondGw.swirlStrength = 1.2f;
                secondGw.pulseLight = secondWell.AddComponent<Light>();
                secondGw.pulseLight.color = Color.cyan;
                secondGw.pulseLight.range = 5.8f;

                var narrowBridge = Cube("Overdrive Narrow Bridge", new Vector3(2.1f, 0.42f, -5.7f), new Vector3(4.6f, 0.28f, 0.85f), matNeonGreen, boardGo.transform);
                narrowBridge.AddComponent<MovingPlatform>().localTravel = new Vector3(0f, 0f, 1.6f);

                var finishGlow = finish.AddComponent<Light>();
                finishGlow.color = new Color(1f, 0.05f, 0.75f);
                finishGlow.intensity = 3f;
                finishGlow.range = 7f;
            }

            var replayGo = new GameObject("Replay Path Line", typeof(LineRenderer));
            var replay = replayGo.GetComponent<LineRenderer>();
            replay.sharedMaterial = matNeonGreen;
            replay.startWidth = 0.08f;
            replay.endWidth = 0.08f;
            replay.positionCount = 0;

            var music = new GameObject("Adaptive Music Placeholder", typeof(AudioSource), typeof(AudioLowPassFilter));
            var source = music.GetComponent<AudioSource>();
            source.loop = true;
            source.playOnAwake = false;
            var filter = music.GetComponent<AudioLowPassFilter>();
            filter.cutoffFrequency = 22000f;

            var managerGo = new GameObject("Neon Game Manager", typeof(NeonGameManager));
            var manager = managerGo.GetComponent<NeonGameManager>();
            manager.board = board;
            manager.marble = rb;
            manager.cameraRig = camRig;
            manager.replayLine = replay;
            manager.musicSource = source;
            manager.musicFilter = filter;
            manager.replaySampleInterval = 0.06f;
            manager.replaySpeed = 10f;
            manager.gravityStrength = overdrive ? 44f : 42f;
            manager.extraGravityAcceleration = overdrive ? 22f : 18f;
            manager.groundedResistance = overdrive ? 2.05f : 1.85f;
            manager.boardAdhesion = overdrive ? 11f : 9f;
            manager.airResistance = 0.1f;
            var polish = managerGo.AddComponent<NeonGraphicPolish>();
            polish.board = boardGo.transform;

            var canvasGo = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            manager.timerText = MakeText("VCR Timer", canvasGo.transform, "00:00:00", 34, TextAnchor.UpperRight, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-180f, -32f), new Vector2(320f, 60f), Color.cyan);
            manager.counterText = MakeText("Crystal Counter", canvasGo.transform, "0 / 0", 30, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(116f, -34f), new Vector2(240f, 60f), Color.green);
            manager.statusText = MakeText("Status Text", canvasGo.transform, "", 28, TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -96f), new Vector2(620f, 60f), new Color(1f, 0.15f, 0.85f));

            var icon = Cube("World Crystal Counter Icon", new Vector3(-8.2f, 2.1f, -8.2f), Vector3.one * 0.28f, matNeonGreen, boardGo.transform);
            icon.transform.localRotation = Quaternion.Euler(45f, 45f, 45f);

            var meter = new GameObject("Tilt Meter", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            meter.transform.SetParent(canvasGo.transform, false);
            var mrt = meter.GetComponent<RectTransform>();
            mrt.anchorMin = new Vector2(0f, 0f);
            mrt.anchorMax = new Vector2(0f, 0f);
            mrt.anchoredPosition = new Vector2(88f, 88f);
            mrt.sizeDelta = new Vector2(96f, 96f);
            meter.GetComponent<Image>().color = new Color(0f, 0.9f, 1f, 0.18f);
            var knob = new GameObject("Tilt Knob", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            knob.transform.SetParent(meter.transform, false);
            var krt = knob.GetComponent<RectTransform>();
            krt.anchorMin = new Vector2(0.5f, 0.5f);
            krt.anchorMax = new Vector2(0.5f, 0.5f);
            krt.sizeDelta = new Vector2(22f, 22f);
            knob.GetComponent<Image>().color = new Color(1f, 0.1f, 0.85f, 0.9f);
            manager.tiltKnob = krt;

            var pause = new GameObject("Pause Overlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            pause.transform.SetParent(canvasGo.transform, false);
            var prt = pause.GetComponent<RectTransform>();
            prt.anchorMin = Vector2.zero;
            prt.anchorMax = Vector2.one;
            prt.sizeDelta = Vector2.zero;
            pause.GetComponent<Image>().color = new Color(0f, 0f, 0.04f, 0.72f);
            MakeText("Pause Title", pause.transform, "PAUSED", 48, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 100f), new Vector2(280f, 70f), Color.cyan);
            var restart = MakePauseButton("RESTART", pause.transform, new Vector2(0f, 20f));
            UnityEventTools.AddPersistentListener(restart.onClick, manager.RestartLevel);
            var quit = MakePauseButton("QUIT", pause.transform, new Vector2(0f, -40f));
            UnityEventTools.AddPersistentListener(quit.onClick, manager.QuitToMenu);
            manager.pausePanel = pause;
            pause.SetActive(false);

            AddVolume(sceneName + "PostProcessing");
            EditorSceneManager.SaveScene(scene, SceneRoot + "/" + sceneName + ".unity");
        }
    }
}

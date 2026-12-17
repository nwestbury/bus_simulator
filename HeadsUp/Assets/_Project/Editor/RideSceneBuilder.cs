using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace HeadsUp.EditorTools
{
    /// <summary>
    /// Builds the M0 graybox scene (Assets/_Project/Scenes/Ride.unity) from code: Route 12's bus interior
    /// to the §3.3 seat map, a scrolling pastel street, Tommy, Ama, Priya and Marcus, two live phones,
    /// cameras, lighting, post-processing and the HUD. Re-run any time: it regenerates the scene.
    /// </summary>
    public static class RideSceneBuilder
    {
        const string Root = "Assets/_Project";
        const string MatDir = Root + "/Art/Materials";
        const string ScenePath = Root + "/Scenes/Ride.unity";

        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static Shader lit, unlit;

        // Bus geometry (spec §3.3): +Z is forward, A side (curb) is +X, B side is -X.
        const float HalfWidth = 1.25f, Front = 5.75f, Back = -5.65f, WinBottom = 1.0f, WinTop = 2.1f, RoofY = 2.25f;
        static readonly float[] RowZ = { 2.3f, 1.5f, 0.7f, -0.1f, -0.9f, -1.7f, -2.5f, -3.3f, -4.1f };
        const float FrontDoorZ = 5.0f, RearDoorZ = -0.9f, DoorHalf = 0.45f;

        [MenuItem("HeadsUp/Build Ride Scene")]
        public static void BuildMenu() => Build();

        public static string Build()
        {
            mats.Clear();
            lit = Shader.Find("Universal Render Pipeline/Lit");
            unlit = Shader.Find("Universal Render Pipeline/Unlit");
            EnsureFolder(MatDir);
            EnsureFolder(Root + "/Scenes");
            EnsureFolder(Root + "/Settings");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            MeshMerger.ClearMeshAssets();

            // ---------------------------------------------------------------- systems
            var rideGo = new GameObject("Ride");
            var ride = rideGo.AddComponent<Ride>();
            ride.clock = rideGo.AddComponent<RideClock>();
            ride.route = rideGo.AddComponent<Route>();
            ride.flow = rideGo.AddComponent<GameFlow>();
            ride.notebook = rideGo.AddComponent<Notebook>();
            ride.hearing = rideGo.AddComponent<Hearing>();
            ride.peek = rideGo.AddComponent<PeekSystem>();
            ride.interactor = rideGo.AddComponent<Interactor>();

            BuildLighting();
            BuildVolume();

            // ---------------------------------------------------------------- bus
            var bus = new GameObject("Bus").transform;
            ride.busRoot = bus;
            var roof = BuildBusShell(bus, out var doors);
            ride.doors = doors;
            var seats = BuildSeats(bus);
            ride.seats = seats.FindAll(s => s.id != "Driver").ToArray();
            var routeMap = BuildRouteMap(bus);

            // ---------------------------------------------------------------- city
            BuildCity();

            // ---------------------------------------------------------------- people
            Seat S(string id) => seats.Find(s => s.id == id);
            var tommy = MakeNpc("Tommy", "TOM", "Tommy", S("Driver"), new FigureLook { skin = Palette.Skin1, hair = Palette.HairGrey, top = Palette.TommyShirt, bottom = Palette.Charcoal, hat = "cap", hatColor = Palette.SeatBlue, build = 1.15f }, true, 0f);
            tommy.attention = Attention.Present;
            var marcus = MakeNpc("Marcus", "MAR", "Marcus", S("R5"), new FigureLook { skin = Palette.Skin2, hair = Palette.Hair, top = Palette.MarcusCoat, bottom = Palette.Charcoal, height = 1.04f }, true, 0f);
            marcus.attention = Attention.Asleep;
            var ama = MakeNpc("Ama", "AMA", "Ama", S("3A"), new FigureLook { skin = Palette.Skin4, hair = Palette.Hair, top = Palette.AmaBlouse, bottom = Palette.AmaSkirt, earbuds = true, height = 0.97f }, false, RideTime.T(11, 20, 4));
            ama.awkwardnessMultiplier = 1.2f;
            var priya = MakeNpc("Priya", "PRI", "Priya", S("4B"), new FigureLook { skin = Palette.Skin3, hair = Palette.Hair, top = Palette.PriyaCardigan, bottom = Palette.Charcoal, hat = "beret", hatColor = Palette.PriyaBeret, height = 0.95f }, false, RideTime.T(11, 20, 9));

            var amaPhone = MakePhone(ama, typeof(AmaPhone), "Ama's phone");
            var priyaPhone = MakePhone(priya, typeof(PriyaPhone), "Priya's phone");

            // Ama's printed confirmation (AMA-O04), shown 11:33.
            var paper = MakePaper(ama);

            var tommyHead = tommy.figure.head;
            var steering = Figure.Prim(PrimitiveType.Cylinder, "SteeringWheel", bus, new Vector3(-0.8f, 0.95f, 5.62f), new Vector3(0.42f, 0.02f, 0.42f), M("Charcoal", Palette.Charcoal));
            steering.transform.localRotation = Quaternion.Euler(-60f, 0f, 0f);

            // ---------------------------------------------------------------- rider
            var riderGo = new GameObject("Rider");
            riderGo.transform.position = new Vector3(0.1f, 0f, 4.1f);
            var cc = riderGo.AddComponent<CharacterController>();
            cc.center = new Vector3(0f, 0.88f, 0f); cc.height = 1.7f; cc.radius = 0.2f; cc.stepOffset = 0.08f;
            var rider = riderGo.AddComponent<RiderController>();
            rider.figure = Figure.Build("Figure", riderGo.transform, new FigureLook { skin = Palette.Skin2, hair = Palette.Hair, top = Palette.RiderCoat, bottom = Palette.Charcoal, height = 1.0f }, FigMat);
            rider.figure.holdingPhone = true;   // both hands: the cake
            var cake = Figure.Prim(PrimitiveType.Cube, "CakeBox", rider.figure.phoneMount, new Vector3(0f, -0.02f, 0.04f), new Vector3(0.3f, 0.16f, 0.3f), M("Paper", Palette.Paper));
            Figure.Prim(PrimitiveType.Cube, "Ribbon", cake.transform, new Vector3(0f, 0.02f, 0f), new Vector3(1.02f, 1.02f, 0.18f), M("Coral", Palette.Coral));
            ride.rider = rider;

            // ---------------------------------------------------------------- stories
            var amaStory = rideGo.AddComponent<AmaStory>();
            amaStory.ama = ama; amaStory.phone = amaPhone; amaStory.paper = paper.transform; amaStory.tommy = tommyHead;
            ride.ama = amaStory;
            var tommyTalk = tommy.gameObject.AddComponent<TommyTalk>();
            tommyTalk.tommy = tommy;
            ride.interactor.talkables = new List<MonoBehaviour> { amaStory, tommyTalk };
            ride.peek.screens = new[] { amaPhone.GetComponent<ScreenReadable>(), priyaPhone.GetComponent<ScreenReadable>(), routeMap, paper.GetComponent<ScreenReadable>() };
            ride.peek.readThresholdSmall = 0.65f;
            ride.npcs = new[] { tommy, marcus, ama, priya };

            // ---------------------------------------------------------------- cameras
            ride.view = BuildCameras(rideGo, roof, bus.gameObject);

            // ---------------------------------------------------------------- UI
            ride.hud = BuildHud();

            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

            // Merge static geometry per material (same look, far fewer renderers). Moving door leaves stay separate.
            var shellT = bus.Find("Shell");
            var roofT = shellT.Find("Roof");
            MeshMerger.Merge(shellT, "Shell", r => r.transform.IsChildOf(roofT) || UnderLeaf(r.transform));
            MeshMerger.Merge(roofT, "Roof");
            MeshMerger.Merge(bus.Find("Seats"), "Seats");
            MeshMerger.Merge(bus.Find("Handrails"), "Handrails");
            MeshMerger.ChunkAndMergeStreet(GameObject.Find("City/Moving").transform, 240f, 30f);

            SetQualityHighest();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            return ScenePath;
        }

        static bool UnderLeaf(Transform t)
        {
            for (; t; t = t.parent) if (t.name.Contains("Leaf")) return true;
            return false;
        }

        // ==================================================================== materials

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }

        static Material M(string name, Color c, float smooth = 0.18f) => Get(name, () =>
        {
            var m = new Material(lit);
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", smooth);
            return m;
        });

        static Material U(string name, Color c) => Get("U_" + name, () =>
        {
            var m = new Material(unlit);
            m.SetColor("_BaseColor", c);
            return m;
        });

        static Material Emissive(string name, Color c, float hdr) => Get(name, () =>
        {
            var m = new Material(lit);
            m.SetColor("_BaseColor", c);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * hdr);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            return m;
        });

        static Material GlassMat() => Get("Glass", () =>
        {
            var m = new Material(lit);
            m.SetColor("_BaseColor", Palette.Glass.WithAlpha(0.22f));
            m.SetFloat("_Smoothness", 0.92f);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetShaderPassEnabled("DepthOnly", false);
            m.SetShaderPassEnabled("ShadowCaster", false);
            return m;
        });

        static Material Get(string name, System.Func<Material> make)
        {
            if (mats.TryGetValue(name, out var cached)) return cached;
            string path = $"{MatDir}/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            var fresh = make();
            fresh.name = name;
            if (existing)
            {
                existing.shader = fresh.shader;
                existing.CopyPropertiesFromMaterial(fresh);
                existing.shaderKeywords = fresh.shaderKeywords;
                existing.renderQueue = fresh.renderQueue;
                existing.SetOverrideTag("RenderType", fresh.GetTag("RenderType", false));
                existing.SetShaderPassEnabled("ShadowCaster", fresh.GetShaderPassEnabled("ShadowCaster"));
                existing.SetShaderPassEnabled("DepthOnly", fresh.GetShaderPassEnabled("DepthOnly"));
                EditorUtility.SetDirty(existing);
                Object.DestroyImmediate(fresh);
                mats[name] = existing;
                return existing;
            }
            AssetDatabase.CreateAsset(fresh, path);
            mats[name] = fresh;
            return fresh;
        }

        static Material FigMat(Color c) => M("Fig_" + ColorUtility.ToHtmlStringRGB(c), c, 0.12f);

        static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 scale, Material m, bool collider = false)
            => Figure.Prim(PrimitiveType.Cube, name, parent, pos, scale, m, collider);

        // ==================================================================== lighting & post

        static void BuildLighting()
        {
            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = Palette.SunKey;
            sun.intensity = 1.2f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.75f;
            sunGo.transform.rotation = Quaternion.Euler(44f, -38f, 0f);
            RenderSettings.sun = sun;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Palette.AmbientSky;
            RenderSettings.ambientEquatorColor = Palette.AmbientEquator;
            RenderSettings.ambientGroundColor = Palette.AmbientGround;

            var sky = Get("Sky", () =>
            {
                var m = new Material(Shader.Find("Skybox/Procedural"));
                m.SetColor("_SkyTint", Palette.Sky);
                m.SetColor("_GroundColor", Palette.Sidewalk);
                m.SetFloat("_AtmosphereThickness", 0.55f);
                m.SetFloat("_Exposure", 1.2f);
                m.SetFloat("_SunSize", 0.03f);
                return m;
            });
            RenderSettings.skybox = sky;

            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Palette.SkyHorizon;
            RenderSettings.fogStartDistance = 70f;
            RenderSettings.fogEndDistance = 230f;
        }

        static void BuildVolume()
        {
            string path = Root + "/Settings/RideVolume.asset";
            AssetDatabase.DeleteAsset(path);
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);
            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(0.3f);
            bloom.threshold.Override(1.1f);
            var vig = profile.Add<Vignette>(true);
            vig.intensity.Override(0.22f);
            vig.smoothness.Override(0.45f);
            var color = profile.Add<ColorAdjustments>(true);
            color.saturation.Override(8f);
            color.contrast.Override(5f);
            color.postExposure.Override(0.15f);
            foreach (var c in profile.components) { c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy; AssetDatabase.AddObjectToAsset(c, profile); }
            EditorUtility.SetDirty(profile);

            var go = new GameObject("Global Volume");
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }

        static void SetQualityHighest()
        {
            int best = QualitySettings.names.Length - 1;
            QualitySettings.SetQualityLevel(best, true);
            var qs = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset");
            if (qs.Length == 0) return;
            var so = new SerializedObject(qs[0]);
            var perPlatform = so.FindProperty("m_PerPlatformDefaultQuality");
            if (perPlatform != null)
            {
                for (int i = 0; i < perPlatform.arraySize; i++)
                {
                    var e = perPlatform.GetArrayElementAtIndex(i);
                    var key = e.FindPropertyRelative("first");
                    if (key != null && key.stringValue == "Standalone") e.FindPropertyRelative("second").intValue = best;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // ==================================================================== the bus

        static GameObject BuildBusShell(Transform bus, out BusDoors doors)
        {
            var shell = new GameObject("Shell").transform;
            shell.SetParent(bus, false);
            // Everything above the windows; hidden with the roof in the isometric view.
            var upper = new GameObject("Roof").transform;
            upper.SetParent(shell, false);
            float len = Front - Back, mid = (Front + Back) * 0.5f;

            Box("Floor", shell, new Vector3(0f, -0.05f, mid), new Vector3(HalfWidth * 2f, 0.1f, len), M("Floor", Palette.Floor), true);
            Box("AisleStrip", shell, new Vector3(0f, 0.002f, mid - 0.2f), new Vector3(0.62f, 0.004f, len - 1.6f), M("Trim", Palette.Trim));
            Box("YellowLine", shell, new Vector3(0f, 0.004f, 4.62f), new Vector3(HalfWidth * 2f - 0.1f, 0.006f, 0.06f), U("Pole", Palette.Pole));
            Box("Skirt", shell, new Vector3(0f, -0.28f, mid), new Vector3(HalfWidth * 2f + 0.1f, 0.4f, len + 0.1f), M("Exterior", Palette.Exterior));

            // Side walls, with the two A-side door openings.
            var wall = M("Interior", Palette.Interior);
            var ext = M("Exterior", Palette.Exterior);
            var stripe = M("Stripe", Palette.Stripe);
            var glass = GlassMat();
            foreach (int side in new[] { -1, 1 })
            {
                var spans = new List<(float a, float b)>();
                if (side > 0)
                {
                    spans.Add((Back, RearDoorZ - DoorHalf));
                    spans.Add((RearDoorZ + DoorHalf, FrontDoorZ - DoorHalf));
                    spans.Add((FrontDoorZ + DoorHalf, Front));
                }
                else spans.Add((Back, Front));
                foreach (var (a, b) in spans)
                {
                    float c = (a + b) * 0.5f, l = b - a;
                    float x = side * HalfWidth;
                    Box("LowerWall", shell, new Vector3(x, WinBottom * 0.5f, c), new Vector3(0.08f, WinBottom, l), wall, true);
                    Box("Outer", shell, new Vector3(x + side * 0.05f, WinBottom * 0.5f, c), new Vector3(0.03f, WinBottom, l), ext);
                    Box("Stripe", shell, new Vector3(x + side * 0.068f, 0.72f, c), new Vector3(0.01f, 0.14f, l), stripe);
                    Box("Glass", shell, new Vector3(x, (WinBottom + WinTop) * 0.5f, c), new Vector3(0.03f, WinTop - WinBottom, l), glass);
                    Box("Header", upper, new Vector3(x, (WinTop + RoofY) * 0.5f, c), new Vector3(0.08f, RoofY - WinTop + 0.05f, l), wall);
                    Box("Sill", shell, new Vector3(x - side * 0.06f, WinBottom, c), new Vector3(0.1f, 0.04f, l), M("Trim", Palette.Trim));
                    // Window pillars
                    for (float z = a + 0.8f; z < b - 0.3f; z += 1.6f)
                        Box("Pillar", shell, new Vector3(x, (WinBottom + WinTop) * 0.5f, z), new Vector3(0.09f, WinTop - WinBottom, 0.08f), wall);
                }
            }

            // Front (windshield) and back.
            Box("Dash", shell, new Vector3(0f, 0.55f, Front - 0.05f), new Vector3(HalfWidth * 2f, 1.1f, 0.1f), M("Charcoal", Palette.Charcoal), true);
            Box("Windshield", shell, new Vector3(0f, 1.65f, Front), new Vector3(HalfWidth * 2f, 1.1f, 0.03f), glass);
            Box("FrontHeader", upper, new Vector3(0f, 2.2f, Front), new Vector3(HalfWidth * 2f, 0.12f, 0.08f), ext);
            Box("BackWall", shell, new Vector3(0f, 0.75f, Back), new Vector3(HalfWidth * 2f, 1.5f, 0.1f), wall, true);
            Box("BackGlass", shell, new Vector3(0f, 1.85f, Back), new Vector3(HalfWidth * 2f, 0.7f, 0.03f), glass);
            Box("DriverPartition", shell, new Vector3(-0.8f, 0.6f, 4.82f), new Vector3(0.9f, 1.2f, 0.05f), M("Trim", Palette.Trim), true);
            Box("FareBox", shell, new Vector3(-0.25f, 0.55f, 5.05f), new Vector3(0.22f, 1.1f, 0.25f), M("Charcoal", Palette.Charcoal), true);

            // (The yellow handrail system is built with the seats.)

            // Ad cards above the windows (#7 is the one with the terrible kerning).
            Color[] ads = { Palette.Coral, Palette.Mint, Palette.Butter, Palette.Lilac, Palette.Peach, Palette.SeatBlue };
            int n = 0;
            for (float z = -4.6f; z < 4.2f; z += 1.6f)
                foreach (int side in new[] { -1, 1 })
                    Box("AdCard", upper, new Vector3(side * (HalfWidth - 0.06f), 2.17f, z), new Vector3(0.01f, 0.13f, 1.1f), M("Ad" + (n % ads.Length), ads[n++ % ads.Length]));

            // Roof (hidden in the isometric view) with light strips.
            var roof = upper.gameObject;
            Box("RoofPanel", roof.transform, new Vector3(0f, RoofY + 0.04f, mid), new Vector3(HalfWidth * 2f + 0.1f, 0.08f, len + 0.1f), ext);
            Box("Ceiling", roof.transform, new Vector3(0f, RoofY - 0.01f, mid), new Vector3(HalfWidth * 2f - 0.02f, 0.02f, len - 0.02f), wall);
            foreach (float lx in new[] { -0.62f, 0.62f })
                Box("LightStrip", roof.transform, new Vector3(lx, RoofY - 0.03f, mid), new Vector3(0.12f, 0.02f, len - 1.2f), Emissive("LightStrip", Palette.Accent, 1.6f));
            var cord = Figure.Prim(PrimitiveType.Cylinder, "StopCord", roof.transform, new Vector3(HalfWidth - 0.08f, WinTop + 0.04f, 0f), new Vector3(0.01f, 5.2f, 0.01f), U("Coral", Palette.Coral));
            cord.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

            // Soft interior fill: the bus is bright and friendly inside.
            foreach (float z in new[] { -3f, 1.5f })
            {
                var lg = new GameObject("InteriorFill");
                lg.transform.SetParent(shell, false);
                lg.transform.localPosition = new Vector3(0f, 2.0f, z);
                var l = lg.AddComponent<Light>();
                l.type = LightType.Point; l.range = 6.5f; l.intensity = 1.1f; l.color = Palette.Accent; l.shadows = LightShadows.None;
            }

            // Wheels.
            foreach (float wz in new[] { 0.3f, -3.9f, 4.0f })
                foreach (int side in new[] { -1, 1 })
                {
                    var w = Figure.Prim(PrimitiveType.Cylinder, "Wheel", shell, new Vector3(side * (HalfWidth - 0.05f), -0.3f, wz), new Vector3(0.82f, 0.15f, 0.82f), M("Charcoal", Palette.Charcoal));
                    w.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                }

            // Doors: two sliding leaves each, on the A side (+X), outside the wall line.
            doors = bus.gameObject.AddComponent<BusDoors>();
            doors.impulse = bus.gameObject.AddComponent<CinemachineImpulseSource>();
            var dm = M("Door", Palette.Door);
            BusDoors.Door MakeDoor(string name, float z)
            {
                var d = new BusDoors.Door { name = name };
                d.closedA = new Vector3(HalfWidth + 0.02f, 1.08f, z + DoorHalf * 0.5f);
                d.closedB = new Vector3(HalfWidth + 0.02f, 1.08f, z - DoorHalf * 0.5f);
                d.panelA = Box(name + "LeafA", shell, d.closedA, new Vector3(0.04f, 2.1f, DoorHalf - 0.02f), dm).transform;
                d.panelB = Box(name + "LeafB", shell, d.closedB, new Vector3(0.04f, 2.1f, DoorHalf - 0.02f), dm).transform;
                Box(name + "Window", d.panelA, new Vector3(0f, 0.12f, 0f), new Vector3(1.2f, 0.55f, 0.8f), glass);
                Box(name + "Window", d.panelB, new Vector3(0f, 0.12f, 0f), new Vector3(1.2f, 0.55f, 0.8f), glass);
                d.openOffset = new Vector3(0f, 0f, DoorHalf * 0.95f);
                var ep = new GameObject(name + "Exit").transform;
                ep.SetParent(shell, false);
                ep.localPosition = new Vector3(0.9f, 0f, z);
                d.exitPoint = ep;
                // The step down to the curb.
                Box(name + "Step", shell, new Vector3(HalfWidth - 0.05f, -0.15f, z), new Vector3(0.3f, 0.08f, DoorHalf * 2f), M("Pole", Palette.Pole, 0.6f));
                return d;
            }
            doors.front = MakeDoor("FrontDoor", FrontDoorZ);
            doors.rear = MakeDoor("RearDoor", RearDoorZ);
            return roof;
        }

        // Raised platforms (spec §3.3: rows 3–4 sit over the wheel; the rear section sits over the engine).
        const float WheelDeck = 0.2f, RearDeck = 0.32f;
        static float DeckFor(int rowIndex) => rowIndex == 2 || rowIndex == 3 ? WheelDeck : rowIndex >= 5 ? RearDeck : 0f;

        static List<Seat> BuildSeats(Transform bus)
        {
            var list = new List<Seat>();
            var parent = new GameObject("Seats").transform;
            parent.SetParent(bus, false);
            var fabric = M("SeatBlue", Palette.SeatBlue);
            var priority = M("SeatOrange", Palette.SeatOrange);
            var shellMat = M("SeatShell", Palette.SeatShell, 0.45f);
            var frame = M("SeatFrame", Palette.SeatFrame, 0.5f);
            var pole = M("Pole", Palette.Pole, 0.6f);
            var deckMat = M("Deck", Palette.Floor * 0.92f, 0.1f);
            var nosing = U("Pole", Palette.Pole);

            // A moulded shell seat: plastic shell, fabric insert, wall-hung pedestal.
            Seat Make(string id, Vector3 pos, float yaw, float deck, Material insert, bool aisleGrab)
            {
                var go = new GameObject("Seat " + id);
                go.transform.SetParent(parent, false);
                go.transform.localPosition = new Vector3(pos.x, 0.47f + deck, pos.z);
                go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                var s = go.AddComponent<Seat>();
                s.id = id;
                s.floorY = deck;
                if (id == "Driver") { list.Add(s); return s; }
                Box("Pan", go.transform, new Vector3(0f, -0.07f, 0.02f), new Vector3(0.44f, 0.06f, 0.44f), shellMat, true);
                Box("Cushion", go.transform, new Vector3(0f, -0.025f, 0.03f), new Vector3(0.38f, 0.05f, 0.38f), insert);
                var back = new GameObject("Back").transform;
                back.SetParent(go.transform, false);
                back.localPosition = new Vector3(0f, -0.05f, -0.2f);
                back.localRotation = Quaternion.Euler(-9f, 0f, 0f);
                Box("Shell", back, new Vector3(0f, 0.33f, -0.015f), new Vector3(0.44f, 0.66f, 0.05f), shellMat, true);
                Box("Insert", back, new Vector3(0f, 0.3f, 0.015f), new Vector3(0.36f, 0.48f, 0.025f), insert);
                var top = Figure.Prim(PrimitiveType.Cylinder, "Lip", back, new Vector3(0f, 0.66f, -0.015f), new Vector3(0.07f, 0.22f, 0.07f), shellMat);
                top.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                if (aisleGrab)
                {
                    // The yellow grab handle on the aisle side of the seat back.
                    var g = Figure.Prim(PrimitiveType.Cylinder, "Grab", back, new Vector3(0f, 0.72f, -0.03f), new Vector3(0.03f, 0.14f, 0.03f), pole);
                    g.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                    Figure.Prim(PrimitiveType.Cylinder, "GrabPost", back, new Vector3(-0.13f, 0.69f, -0.03f), new Vector3(0.025f, 0.04f, 0.025f), pole);
                    Figure.Prim(PrimitiveType.Cylinder, "GrabPost", back, new Vector3(0.13f, 0.69f, -0.03f), new Vector3(0.025f, 0.04f, 0.025f), pole);
                }
                Box("Pedestal", go.transform, new Vector3(0f, -0.29f, -0.02f), new Vector3(0.08f, 0.38f, 0.26f), frame);
                list.Add(s);
                return s;
            }

            // Platforms, one per side, with a yellow safety nosing on the step.
            void Deck(int side, float z0, float z1, float h, bool fullWidth = false)
            {
                float xIn = fullWidth ? -HalfWidth : 0.3f, xOut = HalfWidth - 0.04f;
                float cx = fullWidth ? 0f : side * (xIn + xOut) * 0.5f, w = fullWidth ? HalfWidth * 2f - 0.08f : xOut - xIn;
                float cz = (z0 + z1) * 0.5f, l = z1 - z0;
                Box("Deck", parent, new Vector3(cx, h * 0.5f, cz), new Vector3(w, h, l), deckMat, true);
                if (fullWidth) Box("Nosing", parent, new Vector3(cx, h + 0.002f, z1 - 0.03f), new Vector3(w, 0.006f, 0.05f), nosing);
                else
                {
                    Box("Nosing", parent, new Vector3(side * (xIn + 0.025f), h + 0.002f, cz), new Vector3(0.05f, 0.006f, l), nosing);
                    Box("Nosing", parent, new Vector3(cx, h + 0.002f, z1 - 0.025f), new Vector3(w, 0.006f, 0.05f), nosing);
                }
            }
            foreach (int side in new[] { -1, 1 })
            {
                Deck(side, RowZ[3] - 0.42f, RowZ[2] + 0.42f, WheelDeck);                       // rows 3–4, over the wheel
                if (side < 0) Deck(side, RowZ[8] - 0.42f, RowZ[4] + 0.42f, RearDeck);          // rows 5–9, B side
                else Deck(side, RowZ[8] - 0.42f, RowZ[5] + 0.42f, RearDeck);                   // rows 6–9, A side (door well at row 5)
            }
            Deck(0, Back + 0.05f, -4.55f, RearDeck, fullWidth: true);                           // the rear bench platform

            // Rows 1–9 (row 5 has no A side: the rear-door well). Lower number = window seat.
            for (int r = 0; r < RowZ.Length; r++)
            {
                int window = 2 * r + 1, aisle = 2 * r + 2;
                float d = DeckFor(r);
                Make(window + "B", new Vector3(-0.95f, 0f, RowZ[r]), 0f, d, fabric, false);
                Make(aisle + "B", new Vector3(-0.5f, 0f, RowZ[r]), 0f, d, fabric, true);
                if (r == 4) continue;
                Make(window + "A", new Vector3(0.95f, 0f, RowZ[r]), 0f, d, fabric, false);
                Make(aisle + "A", new Vector3(0.5f, 0f, RowZ[r]), 0f, d, fabric, true);
            }
            // Priority seats: side-facing, in the accent colour.
            for (int i = 0; i < 3; i++)
            {
                Make("P" + (i + 1), new Vector3(-1.0f, 0f, 3.3f + i * 0.47f), 90f, 0f, priority, false);
                Make("P" + (i + 4), new Vector3(1.0f, 0f, 3.3f + i * 0.47f), -90f, 0f, priority, false);
            }
            // Rear bench R1 (B side) to R5 (A side).
            for (int i = 0; i < 5; i++)
                Make("R" + (i + 1), new Vector3(-0.96f + i * 0.48f, 0f, -5.05f), 0f, RearDeck, fabric, false);
            // The driver.
            Make("Driver", new Vector3(-0.8f, 0f, 5.15f), 0f, 0f, fabric, false);
            Box("DriverSeat", parent, new Vector3(-0.8f, 0.4f, 5.12f), new Vector3(0.5f, 0.12f, 0.5f), M("Charcoal", Palette.Charcoal));
            Box("DriverBack", parent, new Vector3(-0.8f, 0.75f, 4.88f), new Vector3(0.5f, 0.7f, 0.08f), M("Charcoal", Palette.Charcoal));

            BuildHandrails(bus);
            return list;
        }

        /// <summary>
        /// The yellow handrail system: two overhead rails along the aisle with hanging strap handles,
        /// vertical poles at the aisle seats that curve into the overhead rails, wall rails at the
        /// priority seats, door-edge poles, and a guard bar beside the rear-door well.
        /// </summary>
        static void BuildHandrails(Transform bus)
        {
            var root = new GameObject("Handrails").transform;
            root.SetParent(bus, false);
            var pole = M("Pole", Palette.Pole, 0.6f);
            const float RailY = 1.98f, RailX = 0.38f, R = 0.022f;

            GameObject Bar(string name, Vector3 a, Vector3 b, float radius = R)
            {
                Vector3 mid = (a + b) * 0.5f, dir = b - a;
                var go = Figure.Prim(PrimitiveType.Cylinder, name, root, mid, new Vector3(radius * 2f, dir.magnitude * 0.5f, radius * 2f), pole);
                go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, dir.normalized);
                return go;
            }
            void Joint(Vector3 p, float radius = R * 1.25f) => Figure.Prim(PrimitiveType.Sphere, "Joint", root, p, Vector3.one * radius * 2f, pole);

            // Overhead rails along the aisle, hung from the ceiling by short stems.
            float railFront = 4.45f, railBack = -4.5f;
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * RailX;
                Bar("OverheadRail", new Vector3(x, RailY, railBack), new Vector3(x, RailY, railFront));
                for (float z = railBack + 0.4f; z < railFront; z += 1.5f)
                    Bar("Stem", new Vector3(x, RailY, z), new Vector3(side * (RailX + 0.08f), RoofY - 0.02f, z), 0.012f);

                // Hanging strap handles: a strap and a rounded triangle grip.
                for (float z = railBack + 0.35f; z < railFront - 0.2f; z += 0.55f)
                {
                    if (Mathf.Abs(z - RearDoorZ) < 0.35f && side > 0) continue;
                    Vector3 top = new Vector3(x, RailY - 0.02f, z);
                    Vector3 low = top + Vector3.down * 0.2f;
                    Bar("Strap", top, low, 0.012f);
                    Vector3 l = low + new Vector3(0f, -0.13f, -0.065f), rr = low + new Vector3(0f, -0.13f, 0.065f);
                    Bar("Grip", low, l, 0.011f); Bar("Grip", low, rr, 0.011f); Bar("Grip", l, rr, 0.016f);
                }
            }

            // Vertical poles at the aisle edge, each curving into the overhead rail above it.
            float[] poleZ = { 2.3f, 0.7f, -1.7f, -3.3f };
            for (int i = 0; i < poleZ.Length; i++)
                foreach (int side in new[] { -1, 1 })
                {
                    float z = poleZ[i] + (i % 2 == 0 ? 0.3f : -0.3f) * side;   // staggered, so the aisle never pinches
                    float baseY = z < -1.2f ? RearDeck : (z < 0.9f && z > -0.6f ? WheelDeck : 0f);
                    float x = side * 0.3f;
                    Vector3 bend = new Vector3(x, RailY - 0.18f, z);
                    Bar("Pole", new Vector3(x, baseY, z), bend, 0.024f);
                    Bar("PoleBend", bend, new Vector3(side * RailX, RailY, z), 0.024f);
                    Joint(bend);
                }

            // Door-edge poles (both doors, both leaves).
            foreach (float dz in new[] { FrontDoorZ, RearDoorZ })
                foreach (int s in new[] { -1, 1 })
                {
                    float z = dz + s * (DoorHalf + 0.03f);
                    Bar("DoorPole", new Vector3(HalfWidth - 0.12f, 0f, z), new Vector3(HalfWidth - 0.12f, RailY, z), 0.024f);
                }

            // Guard bar beside the rear-door well, at hip height, with a lean pad.
            Bar("DoorGuard", new Vector3(HalfWidth - 0.12f, 0.92f, RearDoorZ + DoorHalf + 0.03f), new Vector3(0.36f, 0.92f, RearDoorZ + DoorHalf + 0.03f));
            Bar("DoorGuard", new Vector3(0.36f, 0.92f, RearDoorZ + DoorHalf + 0.03f), new Vector3(0.36f, 0f, RearDoorZ + DoorHalf + 0.03f), 0.024f);
            Joint(new Vector3(0.36f, 0.92f, RearDoorZ + DoorHalf + 0.03f));

            // Wall rails behind the side-facing priority seats, and a stanchion at each end.
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * (HalfWidth - 0.09f);
                Bar("WallRail", new Vector3(x, 1.02f, 3.0f), new Vector3(x, 1.02f, 4.5f));
                Bar("WallRail", new Vector3(x, 1.52f, 3.0f), new Vector3(x, 1.52f, 4.5f));
                foreach (float z in new[] { 3.0f, 4.5f }) Bar("WallPost", new Vector3(x, 0.9f, z), new Vector3(x, 1.6f, z), 0.015f);
            }
            // A cross bar at the front of the rear platform.
            Bar("DeckBar", new Vector3(-HalfWidth + 0.1f, 1.02f + RearDeck, -4.5f), new Vector3(-0.32f, 1.02f + RearDeck, -4.5f));
            Bar("DeckBar", new Vector3(HalfWidth - 0.1f, 1.02f + RearDeck, -4.5f), new Vector3(0.32f, 1.02f + RearDeck, -4.5f));
        }

        static ScreenReadable BuildRouteMap(Transform bus)
        {
            // Above the rear door, inside (ROUTE-O01).
            var go = new GameObject("RouteMap");
            go.transform.SetParent(bus, false);
            go.transform.localPosition = new Vector3(HalfWidth - 0.07f, 1.82f, RearDoorZ);
            go.transform.localRotation = Quaternion.LookRotation(Vector3.right);
            var quad = Figure.Prim(PrimitiveType.Quad, "Surface", go.transform, Vector3.zero, new Vector3(0.95f, 0.52f, 1f), U("Paper", Palette.Paper));
            Box("Frame", go.transform, new Vector3(0f, 0f, 0.01f), new Vector3(1.0f, 0.57f, 0.01f), M("Pole", Palette.Pole, 0.6f));

            var ws = go.AddComponent<WorldScreen>();
            ws.quad = quad.GetComponent<Renderer>();
            ws.screenMaterialTemplate = ScreenTemplate();
            ws.theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Root + "/UI/HeadsUpTheme.tss");
            ws.styles = AssetDatabase.LoadAssetAtPath<StyleSheet>(Root + "/UI/PhoneScreen.uss");
            ws.resolution = new Vector2Int(760, 416);
            ws.isStatic = true;
            ws.staticTitle = "ROUTE 12 CROSSTOWN";
            ws.staticBody =
                "1 Harbor Terminal 11:15  ·  2 Fishmarket 11:17  ·  3 Library Sq 11:20  ·  4 Mill St 11:23\n" +
                "5 University 11:26  ·  6 Old Town Hall 11:29  ·  7 Central Station 11:32\n" +
                "8 Riverside Park 11:35  ·  9 Molen St 11:37  ·  10 Greenway Vets 11:40\n" +
                "11 Arts District 11:42 (Kiln Lane, galleries)  ·  12 Commerce Plaza 11:45\n" +
                "13 Fairgrounds 11:48  ·  14 City Hall Annex 11:51  ·  15 Hillcrest 11:54  ·  16 Hilltop";
            var sign = go.AddComponent<StaticSign>();
            sign.observationId = "ROUTE-O01";
            var sr = go.AddComponent<ScreenReadable>();
            sr.label = "Route map";
            sr.screen = ws;
            sr.surface = quad.transform;
            sr.maxDistance = 1.9f;
            sr.readableAngle = 65f;
            return sr;
        }

        static Material ScreenTemplate() => Get("ScreenTemplate", () =>
        {
            var m = new Material(unlit);
            m.SetColor("_BaseColor", Color.white);
            return m;
        });

        // ==================================================================== city

        static void BuildCity()
        {
            var city = new GameObject("City").transform;
            var road = M("Road", Palette.Road, 0.05f);
            Box("Road", city, new Vector3(0f, -0.62f, 0f), new Vector3(16f, 0.1f, 400f), road);
            foreach (int side in new[] { -1, 1 })
            {
                Box("Sidewalk", city, new Vector3(side * 11f, -0.5f, 0f), new Vector3(6f, 0.2f, 400f), M("Sidewalk", Palette.Sidewalk, 0.05f));
                Box("Curb", city, new Vector3(side * 8.0f, -0.48f, 0f), new Vector3(0.2f, 0.24f, 400f), M("Trim", Palette.Trim));
                Box("Grass", city, new Vector3(side * 40f, -0.6f, 0f), new Vector3(46f, 0.1f, 400f), M("Leaf", Palette.Leaf, 0.02f));
            }

            var moving = new GameObject("Moving").transform;
            moving.SetParent(city, false);
            var scroller = city.gameObject.AddComponent<CityScroller>();
            scroller.movingRoot = moving;
            scroller.loopLength = 240f;
            moving.gameObject.name = "Moving";

            var rng = new System.Random(12);
            float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
            Color[] fronts = { Palette.Coral, Palette.Mint, Palette.Butter, Palette.Lilac, Palette.Peach, Palette.Interior, Palette.Sky };

            // Lane dashes.
            for (float z = -120f; z < 120f; z += 6f)
                Box("Dash", moving, new Vector3(-2.2f, -0.565f, z), new Vector3(0.15f, 0.01f, 2.6f), U("Lane", Palette.Lane));

            foreach (int side in new[] { -1, 1 })
            {
                float z = -120f;
                while (z < 118f)
                {
                    float w = R(7f, 14f), h = R(6f, 19f), d = R(8f, 13f);
                    var col = fronts[rng.Next(fronts.Length)];
                    var b = new GameObject("Building").transform;
                    b.SetParent(moving, false);
                    b.localPosition = new Vector3(side * (14f + d * 0.5f), -0.4f, z + w * 0.5f);
                    Box("Mass", b, new Vector3(0f, h * 0.5f, 0f), new Vector3(d, h, w - 0.4f), M("Bld" + ColorUtility.ToHtmlStringRGB(col), col, 0.08f));
                    Box("Cornice", b, new Vector3(0f, h + 0.15f, 0f), new Vector3(d + 0.4f, 0.3f, w), M("Trim", Palette.Trim));
                    Box("Awning", b, new Vector3(-side * (d * 0.5f + 0.5f), 3.1f, 0f), new Vector3(1.0f, 0.12f, w * 0.7f), M("Stripe", Palette.Stripe));
                    for (float fy = 4.4f; fy < h - 1.2f; fy += 3.2f)
                        Box("Windows", b, new Vector3(-side * (d * 0.5f + 0.01f), fy, 0f), new Vector3(0.02f, 1.3f, w * 0.7f), M("Shadow", Palette.Shadow, 0.6f));
                    Box("Door", b, new Vector3(-side * (d * 0.5f + 0.01f), 1.2f, 0f), new Vector3(0.02f, 2.4f, 1.2f), M("Door", Palette.Door));
                    z += w + R(0.2f, 4f);
                }
                // Trees and lamp posts along the curb.
                for (float tz = -116f; tz < 116f; tz += R(9f, 15f))
                {
                    var t = new GameObject("Tree").transform;
                    t.SetParent(moving, false);
                    t.localPosition = new Vector3(side * 9.4f, -0.4f, tz);
                    Figure.Prim(PrimitiveType.Cylinder, "Trunk", t, new Vector3(0f, 1.2f, 0f), new Vector3(0.3f, 1.2f, 0.3f), M("Bark", Palette.Bark));
                    float s = R(2.4f, 3.4f);
                    Figure.Prim(PrimitiveType.Sphere, "Crown", t, new Vector3(0f, 2.6f + s * 0.4f, 0f), new Vector3(s, s * 0.9f, s), M("Leaf", Palette.Leaf, 0.02f));
                }
                for (float lz = -112f; lz < 120f; lz += 24f)
                {
                    var l = new GameObject("Lamp").transform;
                    l.SetParent(moving, false);
                    l.localPosition = new Vector3(side * 8.5f, -0.4f, lz);
                    Figure.Prim(PrimitiveType.Cylinder, "Post", l, new Vector3(0f, 2.4f, 0f), new Vector3(0.12f, 2.4f, 0.12f), M("Charcoal", Palette.Charcoal));
                    Box("Head", l, new Vector3(-side * 0.5f, 4.8f, 0f), new Vector3(1.1f, 0.15f, 0.3f), M("Charcoal", Palette.Charcoal));
                }
            }
        }

        // ==================================================================== people & phones

        static Npc MakeNpc(string goName, string id, string display, Seat seat, FigureLook look, bool aboard, float boardTime)
        {
            var go = new GameObject(goName);
            var npc = go.AddComponent<Npc>();
            npc.id = id; npc.displayName = display; npc.seat = seat;
            npc.aboardAtStart = aboard; npc.boardTime = boardTime;
            npc.figure = Figure.Build("Figure", go.transform, look, FigMat);
            if (!aboard) seat.reservedFor = npc;
            var marker = Figure.Prim(PrimitiveType.Cube, "AttentionMarker", go.transform, Vector3.up * 2f, Vector3.one * 0.22f, U("Marker", Color.white));
            marker.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
            npc.attentionMarker = marker.GetComponent<Renderer>();
            if (aboard)
            {
                npc.figure.transform.SetPositionAndRotation(new Vector3(seat.transform.position.x, seat.floorY, seat.transform.position.z), seat.transform.rotation);
                npc.figure.pose = Pose.Seated;
            }
            return npc;
        }

        static Phone MakePhone(Npc owner, System.Type scriptType, string label)
        {
            var go = new GameObject(owner.displayName + "Phone");
            go.transform.SetParent(owner.figure.phoneMount, false);
            go.transform.localPosition = Vector3.zero;
            var phone = go.AddComponent<Phone>();
            phone.owner = owner;
            phone.script = (PhoneScript)go.AddComponent(scriptType);
            owner.phone = phone;

            var screenRoot = new GameObject("ScreenRoot").transform;
            screenRoot.SetParent(go.transform, false);
            phone.screenRoot = screenRoot;
            var quad = Figure.Prim(PrimitiveType.Quad, "Screen", screenRoot, Vector3.zero, new Vector3(0.1f, 0.2f, 1f), ScreenTemplate());
            Box("Body", screenRoot, new Vector3(0f, 0f, 0.006f), new Vector3(0.11f, 0.21f, 0.01f), M("Charcoal", Palette.Charcoal));

            var ws = go.AddComponent<WorldScreen>();
            ws.quad = quad.GetComponent<Renderer>();
            ws.screenMaterialTemplate = ScreenTemplate();
            ws.theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Root + "/UI/HeadsUpTheme.tss");
            ws.styles = AssetDatabase.LoadAssetAtPath<StyleSheet>(Root + "/UI/PhoneScreen.uss");
            ws.resolution = new Vector2Int(270, 540);
            phone.screen = ws;

            var glowGo = new GameObject("Glow");
            glowGo.transform.SetParent(screenRoot, false);
            glowGo.transform.localPosition = new Vector3(0f, 0f, -0.22f);
            var glow = glowGo.AddComponent<Light>();
            glow.type = LightType.Point; glow.range = 1.6f; glow.intensity = 0.12f; glow.shadows = LightShadows.None;
            phone.glow = glow;

            var sr = go.AddComponent<ScreenReadable>();
            sr.label = label;
            sr.phone = phone;
            sr.screen = ws;
            sr.surface = quad.transform;
            sr.maxDistance = 1.6f;
            sr.readableAngle = 60f;

            // Battery bar, shown in the isometric view.
            var barGo = new GameObject(owner.displayName + "BatteryBar");
            barGo.transform.SetParent(owner.transform, false);
            barGo.transform.localScale = Vector3.one * 1.8f;
            var bar = barGo.AddComponent<BatteryBar>();
            bar.phone = phone;
            bar.back = Figure.Prim(PrimitiveType.Quad, "Back", barGo.transform, new Vector3(0f, 0f, 0.002f), new Vector3(0.5f, 0.13f, 1f), U("BatteryBack", Palette.BatteryBack)).GetComponent<Renderer>();
            for (int i = 0; i < 5; i++)
                bar.segments[i] = Figure.Prim(PrimitiveType.Quad, "Seg" + i, barGo.transform, new Vector3(-0.192f + i * 0.096f, 0f, 0f), new Vector3(0.08f, 0.09f, 1f), U("BatterySeg", Color.white)).GetComponent<Renderer>();
            phone.batteryBar = bar;
            return phone;
        }

        static GameObject MakePaper(Npc ama)
        {
            var go = new GameObject("AmaConfirmation");
            go.transform.SetParent(ama.figure.phoneMount, false);
            go.transform.localPosition = new Vector3(0.02f, -0.04f, 0.02f);
            go.transform.localRotation = Quaternion.Euler(50f, 0f, 0f);
            var quad = Figure.Prim(PrimitiveType.Quad, "Sheet", go.transform, Vector3.zero, new Vector3(0.21f, 0.15f, 1f), ScreenTemplate());
            var ws = go.AddComponent<WorldScreen>();
            ws.quad = quad.GetComponent<Renderer>();
            ws.screenMaterialTemplate = ScreenTemplate();
            ws.theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Root + "/UI/HeadsUpTheme.tss");
            ws.styles = AssetDatabase.LoadAssetAtPath<StyleSheet>(Root + "/UI/PhoneScreen.uss");
            ws.resolution = new Vector2Int(420, 300);
            ws.isStatic = true;
            ws.staticTitle = "Halberd & Finch";
            ws.staticBody = "Interview confirmation\nAma Boateng · Junior Designer\nCommerce Plaza, Floor 9\nToday, 12:00";
            var sign = go.AddComponent<StaticSign>();
            sign.observationId = "AMA-O04";
            var sr = go.AddComponent<ScreenReadable>();
            sr.label = "Ama's printout";
            sr.screen = ws;
            sr.surface = quad.transform;
            sr.maxDistance = 1.25f;
            sr.readableAngle = 60f;
            go.SetActive(false);
            return go;
        }

        // ==================================================================== cameras & UI

        static ViewModeController BuildCameras(GameObject rideGo, GameObject roof, GameObject bus)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 300f;
            camGo.AddComponent<AudioListener>();
            var data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality = AntialiasingQuality.High;
            var brain = camGo.AddComponent<CinemachineBrain>();
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.5f);
            brain.IgnoreTimeScale = true;

            CinemachineCamera Vcam(string name)
            {
                var go = new GameObject(name);
                var vc = go.AddComponent<CinemachineCamera>();
                go.AddComponent<CinemachineImpulseListener>();
                return vc;
            }
            var iso = Vcam("IsoCam");
            var fp = Vcam("FirstPersonCam");

            var view = rideGo.AddComponent<ViewModeController>();
            view.isoCam = iso;
            view.fpCam = fp;
            view.hideInIso = new[] { roof };
            iso.transform.SetPositionAndRotation(Quaternion.Euler(52f, -45f, 0f) * Vector3.back * 40f, Quaternion.Euler(52f, -45f, 0f));
            var lens = iso.Lens; lens.FieldOfView = 8.5f; lens.NearClipPlane = 5f; lens.FarClipPlane = 200f; iso.Lens = lens;
            camGo.transform.SetPositionAndRotation(iso.transform.position, iso.transform.rotation);
            cam.fieldOfView = 8.5f;
            return view;
        }

        static Hud BuildHud()
        {
            string psPath = Root + "/UI/HudPanel.asset";
            var ps = AssetDatabase.LoadAssetAtPath<PanelSettings>(psPath);
            if (!ps)
            {
                ps = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(ps, psPath);
            }
            ps.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Root + "/UI/HeadsUpTheme.tss");
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = new Vector2Int(1920, 1080);
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            ps.sortingOrder = 10;
            EditorUtility.SetDirty(ps);

            var go = new GameObject("HUD");
            go.SetActive(false);
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = ps;
            var hud = go.AddComponent<Hud>();
            hud.styles = AssetDatabase.LoadAssetAtPath<StyleSheet>(Root + "/UI/Hud.uss");
            go.SetActive(true);
            return hud;
        }
    }
}

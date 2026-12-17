using UnityEngine;
using UnityEngine.UIElements;

namespace HeadsUp
{
    /// <summary>
    /// A UI Toolkit panel rendered to a RenderTexture and shown on a quad in the world (spec §13.2):
    /// phone screens, the route map, Ama's printed confirmation.
    /// Readability blurs it through the texture's mip bias, so text visibly sharpens as you find the angle.
    /// </summary>
    public class WorldScreen : MonoBehaviour
    {
        public Renderer quad;
        public Material screenMaterialTemplate;   // URP Unlit
        public ThemeStyleSheet theme;
        public StyleSheet styles;
        public Vector2Int resolution = new Vector2Int(270, 540);
        public bool isStatic;
        public string staticTitle;
        [TextArea] public string staticBody;

        RenderTexture rt;
        Material mat;
        UIDocument doc;
        VisualElement root, status, header, body, banner, popup, darkOverlay;
        Label statusClock, statusDnd, statusBattery, lockClock;
        Label bannerTitle, bannerBody, popupLabel, headerLabel;
        string lastKey;
        float sharpness = -1f;

        void Awake()
        {
            rt = new RenderTexture(resolution.x, resolution.y, 0, RenderTextureFormat.ARGB32)
            {
                useMipMap = true,
                autoGenerateMips = true,
                filterMode = FilterMode.Trilinear,
                name = name + "_Screen",
            };
            rt.Create();

            var ps = ScriptableObject.CreateInstance<PanelSettings>();
            ps.name = name + "_Panel";
            ps.themeStyleSheet = theme;
            ps.targetTexture = rt;
            ps.scaleMode = PanelScaleMode.ConstantPixelSize;
            ps.scale = 1f;
            ps.clearColor = true;
            ps.colorClearValue = Color.black;

            var docGo = new GameObject("ScreenPanel");
            docGo.SetActive(false);
            docGo.transform.SetParent(transform, false);
            doc = docGo.AddComponent<UIDocument>();
            doc.panelSettings = ps;
            docGo.SetActive(true);
            EnsureBuilt();

            if (quad && screenMaterialTemplate)
            {
                mat = new Material(screenMaterialTemplate) { name = name + "_ScreenMat" };
                mat.SetTexture("_BaseMap", rt);
                quad.sharedMaterial = mat;
            }
            SetSharpness(0f);
        }

        void OnDestroy()
        {
            if (rt) { rt.Release(); Destroy(rt); }
            if (mat) Destroy(mat);
        }

        /// <summary>0 = a blurred glow (unreadable), 1 = crisp.</summary>
        public void SetSharpness(float s)
        {
            s = Mathf.Clamp01(s);
            if (Mathf.Abs(s - sharpness) < 0.01f) return;
            sharpness = s;
            if (rt) rt.mipMapBias = Mathf.Lerp(5.5f, 0f, s);
        }

        /// <summary>The document can recreate its root after enabling; (re)build whenever it comes back empty.</summary>
        void EnsureBuilt()
        {
            if (doc == null || doc.rootVisualElement == null || doc.rootVisualElement.childCount > 0) return;
            Build(doc.rootVisualElement);
            lastKey = null;
        }

        void LateUpdate() => EnsureBuilt();

        void Build(VisualElement r)
        {
            if (styles) r.styleSheets.Add(styles);
            root = new VisualElement();
            root.AddToClassList("phone");
            root.style.flexGrow = 1;
            r.Add(root);

            if (isStatic)
            {
                root.AddToClassList("sign");
                var t = new Label(staticTitle); t.AddToClassList("sign-title"); root.Add(t);
                foreach (var line in (staticBody ?? "").Split('\n'))
                {
                    var l = new Label(line); l.AddToClassList("sign-line"); root.Add(l);
                }
                return;
            }

            status = new VisualElement(); status.AddToClassList("status"); root.Add(status);
            statusClock = new Label(); statusClock.AddToClassList("status-clock"); status.Add(statusClock);
            statusDnd = new Label("DND"); statusDnd.AddToClassList("status-dnd"); status.Add(statusDnd);
            statusBattery = new Label(); statusBattery.AddToClassList("status-battery"); status.Add(statusBattery);

            header = new VisualElement(); header.AddToClassList("app-header"); root.Add(header);
            headerLabel = new Label(); headerLabel.AddToClassList("app-header-label"); header.Add(headerLabel);

            lockClock = new Label(); lockClock.AddToClassList("lock-clock"); root.Add(lockClock);

            body = new VisualElement(); body.AddToClassList("body"); root.Add(body);

            banner = new VisualElement(); banner.AddToClassList("banner"); root.Add(banner);
            bannerTitle = new Label(); bannerTitle.AddToClassList("banner-title"); banner.Add(bannerTitle);
            bannerBody = new Label(); bannerBody.AddToClassList("banner-body"); banner.Add(bannerBody);

            popup = new VisualElement(); popup.AddToClassList("popup"); root.Add(popup);
            popupLabel = new Label(); popupLabel.AddToClassList("popup-label"); popup.Add(popupLabel);

            darkOverlay = new VisualElement(); darkOverlay.AddToClassList("dark"); root.Add(darkOverlay);
        }

        public void Render(PhoneState s)
        {
            EnsureBuilt();
            if (isStatic || root == null) return;
            string key = s.Key();
            if (key == lastKey) { ApplyBrightness(s); return; }   // also follows the view mode
            lastKey = key;

            foreach (App a in System.Enum.GetValues(typeof(App))) root.RemoveFromClassList("app-" + a.ToString().ToLowerInvariant());
            root.AddToClassList("app-" + s.app.ToString().ToLowerInvariant());

            bool dead = s.Dead;
            status.style.display = dead ? DisplayStyle.None : DisplayStyle.Flex;
            statusClock.text = s.clock;
            statusDnd.style.display = s.dnd ? DisplayStyle.Flex : DisplayStyle.None;
            statusBattery.text = s.battery + "%";
            statusBattery.EnableInClassList("low", s.battery <= 20);

            bool isLock = s.app == App.Lock;
            header.style.display = (dead || isLock) ? DisplayStyle.None : DisplayStyle.Flex;
            headerLabel.text = s.header;
            lockClock.style.display = isLock ? DisplayStyle.Flex : DisplayStyle.None;
            lockClock.text = s.clock;

            body.Clear();
            if (!dead)
            {
                foreach (var line in s.lines)
                {
                    var l = new Label(line.text);
                    if (line.bubble)
                    {
                        l.AddToClassList("bubble");
                        l.AddToClassList(line.mine ? "bubble-mine" : "bubble-theirs");
                    }
                    else l.AddToClassList(line.bold ? "line-bold" : "line");
                    body.Add(l);
                }
            }

            bool hasBanner = s.bannerTitle != null && !dead;
            banner.style.display = hasBanner ? DisplayStyle.Flex : DisplayStyle.None;
            banner.EnableInClassList("banner-center", s.app == App.NotificationCenter);
            bannerTitle.text = s.bannerTitle ?? "";
            bannerBody.text = s.bannerBody ?? "";

            popup.style.display = s.popup != null && !dead ? DisplayStyle.Flex : DisplayStyle.None;
            popupLabel.text = s.popup ?? "";

            darkOverlay.style.display = (dead || s.dark) ? DisplayStyle.Flex : DisplayStyle.None;
            ApplyBrightness(s);
        }

        void ApplyBrightness(PhoneState s)
        {
            if (!mat) return;
            // In the isometric view screens bloom, so a glow reads from across the bus.
            bool iso = Ride.I && Ride.I.view && Ride.I.view.IsIsometric;
            float k = Mathf.Lerp(0.35f, 1f, s.brightness) * (iso && !s.Dead && !s.dark ? 2.6f : 1f);
            mat.SetColor("_BaseColor", new Color(k, k, k, 1f));
        }
    }
}

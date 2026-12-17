using UnityEngine;

namespace HeadsUp
{
    /// <summary>
    /// The phone runner (spec §13.2 PhoneRunner, v0): evaluates its timeline every frame, owns the battery
    /// (authored curve until the player intervenes, then simulated from the drain table), Low Power,
    /// battery popups, the colored glow, and the screen that faces its owner's eyes.
    /// </summary>
    public class Phone : MonoBehaviour
    {
        public PhoneScript script;
        public Npc owner;
        public WorldScreen screen;
        public Transform screenRoot;     // rotated to face the owner's eyes
        public Light glow;
        public BatteryBar batteryBar;

        public PhoneState State { get; } = new PhoneState();
        public float Battery { get; private set; }
        public float DeathTime { get; private set; } = -1f;
        public bool Diverged { get; private set; }
        public float AwayYaw { get; set; }          // angled away after a catch
        public bool InHand => !(State.Dead && Ride.I && Ride.I.Now > DeathTime + 4f);

        float lastT = -1f;
        float popupUntil;
        string popupText;
        int lastThreshold = 101;

        Ride R => Ride.I;

        void Start()
        {
            Battery = script ? script.BatteryStart : 50f;
        }

        /// <summary>Called by the story when the player changes this phone's future (warning, charge).</summary>
        public void Diverge() => Diverged = true;

        public void AddCharge(float percent)
        {
            Diverged = true;
            Battery = Mathf.Min(100f, Battery + percent);
            if (State.Dead) DeathTime = -1f;
            lastThreshold = 101;
        }

        void Update()
        {
            if (R == null || !script) return;
            float t = R.Now;
            float dt = lastT < 0f ? 0f : Mathf.Max(0f, t - lastT);
            lastT = t;

            // Battery: authored until diverged (deterministic deaths), simulated after.
            if (!Diverged && script is IAuthoredBattery authored && authored.AuthoredBattery(t, out float pct))
                Battery = pct;
            else if (DeathTime < 0f)
                Battery = Mathf.Max(0f, Battery - script.DrainPerMinute(State.app) * dt / 60f);

            if (Battery <= 0f && DeathTime < 0f) DeathTime = t;

            // Threshold popups (§5.5).
            int[] thresholds = { 20, 10, 5 };
            foreach (int th in thresholds)
            {
                if (Battery <= th && lastThreshold > th)
                {
                    lastThreshold = th;
                    popupText = th == 20 ? "Low Battery: 20% remaining. Low Power Mode on." : th == 10 ? "Low Battery: 10% remaining" : "Battery critically low: 5%";
                    popupUntil = t + 4f;
                }
            }

            // Evaluate the timeline.
            State.lines.Clear();
            State.bannerTitle = State.bannerBody = State.popup = null;
            State.header = "";
            State.dark = false;
            State.observationId = null;
            State.observationSize = TextSize.Small;
            State.brightness = 1f;
            State.dnd = false;
            State.clock = RideTime.Format(t, false);
            State.battery = Mathf.CeilToInt(Battery);
            script.Evaluate(t, State);

            if (DeathTime >= 0f)
            {
                State.app = App.Dead;
                State.lines.Clear();
                State.bannerTitle = null;
                State.observationId = null;
                State.dark = t < DeathTime + 1.5f;  // the black frame as it dies
            }
            else
            {
                if (Battery <= 20f) State.brightness *= 0.7f;
                if (t < popupUntil) State.popup = popupText;
            }

            if (screen) screen.Render(State);
            UpdateGlow();
        }

        void LateUpdate()
        {
            // Keep the screen facing the owner's eyes (phones are held to be read).
            if (!screenRoot || !owner || !owner.figure || !owner.figure.eye) return;
            Vector3 fromEye = screenRoot.position - owner.figure.eye.position;
            if (fromEye.sqrMagnitude < 1e-4f) return;
            var look = Quaternion.LookRotation(fromEye.normalized, owner.figure.transform.up);
            screenRoot.rotation = Quaternion.AngleAxis(AwayYaw, owner.figure.transform.up) * look;
        }

        void UpdateGlow()
        {
            if (!glow) return;
            bool lit = !State.Dead && !State.dark && InHand;
            glow.enabled = lit;
            if (!lit) return;
            glow.color = State.GlowColor;
            // Up close the glow is subtle; from the isometric view it's how you read the bus (§5.1).
            bool iso = R && R.view && R.view.IsIsometric;
            // In first person the light sits a hand's width from the owner's face (inverse-square falloff),
            // so it stays a faint tint on the skin rather than painting the face its colour.
            glow.intensity = (iso ? 1.4f : 0.018f) * State.brightness;
            glow.range = iso ? 2.2f : 0.6f;
        }
    }

    /// <summary>Phones with an authored battery curve hit their death time to the second (Ama: 11:38:10).</summary>
    public interface IAuthoredBattery
    {
        bool AuthoredBattery(float t, out float percent);
    }
}

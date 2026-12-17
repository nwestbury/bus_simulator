using UnityEngine;

namespace HeadsUp
{
    /// <summary>
    /// Peeking (spec §5.3–5.4) in first person: picks the screen you're looking at, scores readability,
    /// sharpens that screen, accumulates dwell to record Screen Observations, reads battery %, and
    /// catches you in the owner's black-screen reflection during dark frames.
    /// </summary>
    public class PeekSystem : MonoBehaviour
    {
        public ScreenReadable[] screens;
        public float dwellBig = 0.6f;
        public float dwellSmall = 1.4f;
        public float readThresholdSmall = 0.7f;
        public float readThresholdBig = 0.45f;

        public ScreenReadable Target { get; private set; }
        public float Score { get; private set; }
        public float Dwell01 { get; private set; }
        public string Status { get; private set; }

        string dwellingOn;
        float dwell;
        float caughtCooldownUntil;
        Ride R => Ride.I;

        void Update()
        {
            Target = null; Score = 0f; Dwell01 = 0f; Status = null;
            foreach (var s in screens) if (s && s.screen) s.screen.SetSharpness(0f);
            if (R == null || R.flow.State != RunState.Running || !R.view.IsFirstPerson) { dwell = 0f; return; }

            var cam = R.view.FirstPersonCamera;
            Vector3 eye = cam.position, fwd = cam.forward;
            bool focusing = R.view.Focusing;

            // The screen nearest the center of view, within reach.
            float best = focusing ? 9f : 14f;
            foreach (var s in screens)
            {
                if (!s || !s.Visible) continue;
                Vector3 to = s.Center - eye;
                if (to.magnitude > 3.5f) continue;
                float ang = Vector3.Angle(fwd, to);
                if (ang < best) { best = ang; Target = s; }
            }
            if (!Target) { dwell = 0f; return; }

            Score = Target.Score(eye, focusing);
            Target.screen.SetSharpness(Score);

            var phone = Target.phone;
            if (phone != null)
            {
                CheckCaught(phone, eye);
                if (Score >= 0.55f && !phone.State.Dead) R.notebook.SawBattery(phone.owner.displayName, phone.State.battery);
            }

            var sign = Target.GetComponentInParent<StaticSign>();
            string obs = phone != null ? phone.State.observationId : (sign ? sign.observationId : null);
            TextSize size = phone != null ? phone.State.observationSize : TextSize.Big;
            float threshold = size == TextSize.Big ? readThresholdBig : readThresholdSmall;

            if (Score < 0.15f) Status = Target.Visible ? "Can't read it from here" : null;
            else if (Score < threshold) Status = focusing ? "Too blurry: get closer, or behind their shoulder" : "Hold RMB to focus";
            else Status = "Reading…";

            if (obs == null || R.notebook.Has(obs) || Score < threshold)
            {
                if (obs != null && R.notebook.Has(obs) && Score >= threshold) Status = "Already noted";
                dwell = 0f; dwellingOn = null; return;
            }
            if (dwellingOn != obs) { dwellingOn = obs; dwell = 0f; }
            dwell += Time.unscaledDeltaTime;
            float need = size == TextSize.Big ? dwellBig : dwellSmall;
            Dwell01 = Mathf.Clamp01(dwell / need);
            if (dwell >= need) { R.notebook.Note(obs); dwell = 0f; dwellingOn = null; }
        }

        /// <summary>Dark frame + you peeking over their shoulder = they see you reflected (spec §5.4).</summary>
        void CheckCaught(Phone phone, Vector3 eye)
        {
            if (!phone.State.dark || phone.State.Dead || Time.time < caughtCooldownUntil) return;
            if (Target.Score(eye, true, ignoreDark: true) < 0.25f) return;
            var owner = phone.owner;
            if (!owner || !owner.figure || owner.attention == Attention.Asleep) return;
            Vector3 toRider = eye - owner.figure.head.position; toRider.y = 0f;
            Vector3 facing = owner.figure.transform.forward; facing.y = 0f;
            bool behind = Vector3.Angle(facing, toRider) > 90f;
            if (!behind) return;
            caughtCooldownUntil = Time.time + 20f;
            owner.CaughtPeeking();
        }
    }
}

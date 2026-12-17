using UnityEngine;

namespace HeadsUp
{
    /// <summary>
    /// Readability of one screen from a viewpoint (spec §5.3), 0–1: distance, viewing angle against the
    /// screen normal (plus an optional privacy cone), Focus, and brightness. Glare and occluders are M1.
    /// </summary>
    public class ScreenReadable : MonoBehaviour
    {
        public string label = "Ama's phone";
        public Phone phone;                 // null for signs and paper
        public WorldScreen screen;
        public Transform surface;           // the quad; its -forward is the visible face
        [Tooltip("Small text is fully readable within 70% of this, gone beyond 125%.")]
        public float maxDistance = 1.2f;
        public float readableAngle = 50f;   // degrees off the screen normal
        public float privacyCone = 0f;      // > 0 narrows the angle (Okafor)
        public bool requiresFocus = true;

        public Vector3 Normal => surface ? -surface.forward : -transform.forward;
        public Vector3 Center => surface ? surface.position : transform.position;

        public bool Visible => gameObject.activeInHierarchy && (phone == null || phone.InHand);

        /// <summary><paramref name="ignoreDark"/>: geometry only (are you in a peeking position?).</summary>
        public float Score(Vector3 eye, bool focusing, bool ignoreDark = false)
        {
            if (!Visible) return 0f;
            Vector3 toEye = eye - Center;
            float dist = toEye.magnitude;
            float d = 1f - Mathf.InverseLerp(maxDistance * 0.7f, maxDistance * 1.25f, dist);

            float limit = privacyCone > 0f ? privacyCone : readableAngle;
            float angle = Vector3.Angle(Normal, toEye);
            float a = 1f - Mathf.InverseLerp(limit * 0.6f, limit, angle);

            float f = focusing || !requiresFocus ? 1f : 0.55f;
            float b = 1f;
            if (phone)
            {
                if (!ignoreDark && (phone.State.Dead || phone.State.dark)) return 0f;
                b = Mathf.Lerp(0.75f, 1f, phone.State.brightness);
            }
            return Mathf.Clamp01(d * a * f * b);
        }
    }
}

using UnityEngine;

namespace HeadsUp
{
    /// <summary>Clock-time helpers. Ride times are seconds since midnight (11:24:20 = 41060).</summary>
    public static class RideTime
    {
        public static float T(int h, int m, int s = 0) => h * 3600 + m * 60 + s;

        public static string Format(float t, bool seconds = true)
        {
            int total = Mathf.FloorToInt(t);
            int h = total / 3600, m = (total / 60) % 60, s = total % 60;
            return seconds ? $"{h:00}:{m:00}:{s:00}" : $"{h:00}:{m:00}";
        }

        public static bool Between(float t, float a, float b) => t >= a && t < b;
    }

    /// <summary>
    /// The one ride clock (spec §13.3). Advances with scaled game time, so pausing (timeScale 0)
    /// and the debug speed control (timeScale 1–16) move everything together.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class RideClock : MonoBehaviour
    {
        [Tooltip("Ride start: the doors close at Harbor Terminal.")]
        public float startTime = 40500f;   // 11:15:00
        [Tooltip("Hilltop, the terminus.")]
        public float endTime = 43080f;     // 11:58:00

        public float Now { get; private set; }
        public bool Running { get; private set; }
        public float Speed { get; private set; } = 1f;
        public bool Paused { get; private set; }

        public string Display => RideTime.Format(Now);

        void Awake() { Now = startTime; }

        public void Begin() { Running = true; ApplyTimeScale(); }
        public void Stop() { Running = false; }

        public void SetPaused(bool paused) { Paused = paused; ApplyTimeScale(); }

        public void SetSpeed(float speed) { Speed = Mathf.Clamp(speed, 0.25f, 16f); ApplyTimeScale(); }

        void ApplyTimeScale() => Time.timeScale = Paused ? 0f : Speed;

        void Update()
        {
            if (!Running) return;
            Now = Mathf.Min(Now + Time.deltaTime, endTime);
        }

        void OnDestroy() { Time.timeScale = 1f; }
    }
}

using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace HeadsUp
{
    public enum RunState { Ready, Running, Ended }

    /// <summary>
    /// The single owner of run state (playable-loop floor). Ready (title card) → Running (the ride)
    /// → Ended (you got off, or reached Hilltop) → restart by reloading the scene.
    /// </summary>
    public class GameFlow : MonoBehaviour
    {
        public RunState State { get; private set; } = RunState.Ready;
        public event Action<RunState> StateChanged;

        public EndingResult Ending { get; private set; }

        static readonly float[] Speeds = { 1f, 2f, 4f, 8f, 16f };
        int speedIndex;

        Ride R => Ride.I;

        void Start()
        {
            Time.timeScale = 1f;
            Set(RunState.Ready);
        }

        public void StartRun()
        {
            if (State != RunState.Ready) return;
            R.clock.Begin();
            Set(RunState.Running);
        }

        /// <summary>The Rider steps off at <paramref name="stop"/> (null = stayed to Hilltop).</summary>
        public void EndRun(Stop stop)
        {
            if (State != RunState.Running) return;
            Ending = EndingResolver.Resolve(R, stop);
            R.clock.Stop();
            Time.timeScale = 1f;
            Set(RunState.Ended);
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void Set(RunState s) { State = s; StateChanged?.Invoke(s); }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            switch (State)
            {
                case RunState.Ready:
                    if (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame) StartRun();
                    break;
                case RunState.Running:
                    // Debug speed control (spec §14): [ and ].
                    if (kb.rightBracketKey.wasPressedThisFrame) { speedIndex = Mathf.Min(speedIndex + 1, Speeds.Length - 1); R.clock.SetSpeed(Speeds[speedIndex]); }
                    if (kb.leftBracketKey.wasPressedThisFrame) { speedIndex = Mathf.Max(speedIndex - 1, 0); R.clock.SetSpeed(Speeds[speedIndex]); }
                    if (R.route.AtTerminus(R.clock.Now)) EndRun(null);
                    break;
                case RunState.Ended:
                    if (kb.rKey.wasPressedThisFrame) Restart();
                    break;
            }
        }
    }
}

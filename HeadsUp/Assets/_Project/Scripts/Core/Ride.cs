using UnityEngine;

namespace HeadsUp
{
    /// <summary>
    /// Scene-level references to the ride's systems, wired by the scene builder.
    /// Systems reach each other through here instead of searching the scene.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class Ride : MonoBehaviour
    {
        public RideClock clock;
        public Route route;
        public GameFlow flow;
        public Notebook notebook;
        public Hearing hearing;
        public Hud hud;
        public RiderController rider;
        public ViewModeController view;
        public PeekSystem peek;
        public Interactor interactor;
        public AmaStory ama;
        public Transform busRoot;
        public BusDoors doors;
        public Seat[] seats;
        public Npc[] npcs;

        static Ride instance;
        public static Ride I => instance ? instance : (instance = FindAnyObjectByType<Ride>());

        void Awake() { instance = this; }
        void OnDestroy() { if (instance == this) instance = null; }

        public float Now => clock.Now;
    }
}

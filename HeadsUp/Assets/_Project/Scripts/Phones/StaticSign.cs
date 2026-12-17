using UnityEngine;

namespace HeadsUp
{
    /// <summary>A readable non-phone surface (the route map, Ama's printed confirmation) and the observation it gives.</summary>
    public class StaticSign : MonoBehaviour
    {
        public string observationId;
        [Tooltip("Only readable after this ride time (Ama takes the paper out at 11:33).")]
        public float visibleFrom;
        public float visibleUntil = 1e9f;
        public GameObject visual;

        void Update()
        {
            var r = Ride.I;
            if (!r || !visual) return;
            bool show = r.Now >= visibleFrom && r.Now < visibleUntil;
            if (visual.activeSelf != show) visual.SetActive(show);
        }
    }
}

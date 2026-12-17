using UnityEngine;

namespace HeadsUp
{
    /// <summary>
    /// Floating-origin city (spec §13.4): the bus stays at the origin and the street moves past it.
    /// Every child of <see cref="movingRoot"/> scrolls toward -Z and wraps around a loop of <see cref="loopLength"/>.
    /// </summary>
    public class CityScroller : MonoBehaviour
    {
        public Transform movingRoot;
        public float loopLength = 240f;

        Ride R => Ride.I;

        void Update()
        {
            if (!movingRoot || R == null) return;
            float speed = R.flow.State == RunState.Running ? R.route.SpeedAt(R.Now) : 0f;
            float dz = speed * Time.deltaTime;
            if (dz <= 0f) return;
            float half = loopLength * 0.5f;
            for (int i = 0; i < movingRoot.childCount; i++)
            {
                var c = movingRoot.GetChild(i);
                var p = c.localPosition;
                p.z -= dz;
                if (p.z < -half) p.z += loopLength;
                c.localPosition = p;
            }
        }
    }
}

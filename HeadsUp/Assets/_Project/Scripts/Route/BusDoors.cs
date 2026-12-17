using Unity.Cinemachine;
using UnityEngine;

namespace HeadsUp
{
    /// <summary>Door panels slide open at stops; the bus body leans with acceleration; the hard brake kicks the camera.</summary>
    public class BusDoors : MonoBehaviour
    {
        [System.Serializable]
        public class Door
        {
            public string name;
            public Transform panelA, panelB;
            public Vector3 closedA, closedB;
            public Vector3 openOffset = new Vector3(0, 0, 0.45f);
            public Transform exitPoint;     // where the Rider stands to get off
        }

        public Door front = new Door { name = "Front door" };
        public Door rear = new Door { name = "Rear door" };
        public Transform leanRoot;          // bus body that tilts slightly
        public CinemachineImpulseSource impulse;

        float open;
        float lastSpeed;
        float lean;
        bool brakeKicked;

        Ride R => Ride.I;

        public bool Open => open > 0.9f;

        void Update()
        {
            if (R == null) return;
            float t = R.Now;
            bool shouldOpen = R.flow.State == RunState.Running && R.route.DoorsOpenAt(t) != null;
            open = Mathf.MoveTowards(open, shouldOpen ? 1f : 0f, Time.deltaTime * 1.6f);
            Apply(front, open);
            Apply(rear, open);

            float speed = R.flow.State == RunState.Running ? R.route.SpeedAt(t) : 0f;
            float accel = Time.deltaTime > 0 ? (speed - lastSpeed) / Time.deltaTime : 0f;
            lastSpeed = speed;
            lean = Mathf.Lerp(lean, Mathf.Clamp(accel * -0.35f, -2.5f, 2.5f), 1f - Mathf.Exp(-Time.deltaTime * 4f));
            if (leanRoot) leanRoot.localRotation = Quaternion.Euler(lean, 0f, 0f);

            if (!brakeKicked && t >= Route.HardBrake && t < Route.HardBrake + 1f)
            {
                brakeKicked = true;
                if (impulse) impulse.GenerateImpulseWithForce(1.2f);
            }
        }

        static void Apply(Door d, float k)
        {
            if (d.panelA) d.panelA.localPosition = d.closedA + d.openOffset * k;
            if (d.panelB) d.panelB.localPosition = d.closedB - d.openOffset * k;
        }

        public Door NearestDoor(Vector3 worldPos, out float distance)
        {
            float df = front.exitPoint ? Vector3.Distance(worldPos, front.exitPoint.position) : float.MaxValue;
            float dr = rear.exitPoint ? Vector3.Distance(worldPos, rear.exitPoint.position) : float.MaxValue;
            distance = Mathf.Min(df, dr);
            return df <= dr ? front : rear;
        }
    }
}

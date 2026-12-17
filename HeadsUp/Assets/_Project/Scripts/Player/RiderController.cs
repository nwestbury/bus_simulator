using UnityEngine;
using UnityEngine.InputSystem;

namespace HeadsUp
{
    /// <summary>
    /// The Rider (spec §8): walks the aisle, sits and stands, carries the power bank.
    /// WASD moves relative to the active camera; in first person the mouse looks around.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class RiderController : MonoBehaviour
    {
        public Figure figure;
        public Seat startSeat;
        public float walkSpeed = 1.6f;
        public float accel = 10f;
        public float standingEye = 1.58f;
        public float seatedEye = 1.18f;
        public Vector2 boundsX = new Vector2(-1.05f, 1.05f);
        public Vector2 boundsZ = new Vector2(-4.45f, 4.7f);

        [Header("Inventory")]
        public int powerBankCharges = 3;

        public Seat CurrentSeat { get; private set; }
        public bool Seated => CurrentSeat != null;
        public bool Frozen { get; set; }           // dialogue, notebook, getting off
        // Look angles reject non-finite values at the source, so a bad input frame can't reach any transform.
        public float Yaw { get => yaw; set { if (float.IsFinite(value)) yaw = value; } }
        public float Pitch { get => pitch; set { if (float.IsFinite(value)) pitch = value; } }
        float yaw, pitch;

        public Vector3 HeadPosition => transform.position + Vector3.up * (Seated ? seatedEye : standingEye);

        CharacterController cc;
        Vector3 velocity;
        Ride R => Ride.I;

        void Awake() { cc = GetComponent<CharacterController>(); }

        void Start()
        {
            Yaw = transform.eulerAngles.y;
            if (startSeat) SitIn(startSeat);
        }

        void Update()
        {
            if (R == null) return;
            var kb = Keyboard.current;
            bool canAct = R.flow.State == RunState.Running && !Frozen;
            // First person is for looking: the camera turns, the Rider doesn't walk or change seats.
            bool lookOnly = R.view && R.view.IsFirstPerson;

            if (canAct && !lookOnly && kb != null && kb.cKey.wasPressedThisFrame)
            {
                if (Seated) StandUp();
                else { var s = NearestFreeSeat(1.3f); if (s) SitIn(s); }
            }

            Vector2 input = Vector2.zero;
            if (canAct && !lookOnly && kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1;
            }
            if (input.sqrMagnitude > 1f) input.Normalize();

            // Moving while seated stands you up.
            if (Seated && input.sqrMagnitude > 0.1f) StandUp();

            if (!Seated)
            {
                if (!float.IsFinite(velocity.x) || !float.IsFinite(velocity.z)) velocity = Vector3.zero;
                float camYaw = R.view && R.view.IsFirstPerson ? Yaw : (R.view ? R.view.IsoYaw : 0f);
                Quaternion basis = Quaternion.Euler(0f, camYaw, 0f);
                Vector3 want = basis * new Vector3(input.x, 0f, input.y) * walkSpeed;
                velocity = Vector3.MoveTowards(velocity, want, accel * Time.deltaTime);
                if (cc.enabled) cc.Move((velocity + Vector3.down) * Time.deltaTime);

                var p = transform.position;
                p.x = Mathf.Clamp(p.x, boundsX.x, boundsX.y);
                p.z = Mathf.Clamp(p.z, boundsZ.x, boundsZ.y);
                p.y = 0f;
                transform.position = p;

                // In isometric, face where you walk; in first person the body follows the look.
                if (R.view && R.view.IsFirstPerson) transform.rotation = Quaternion.Euler(0f, Yaw, 0f);
                else if (velocity.sqrMagnitude > 0.05f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(velocity.normalized), 1f - Mathf.Exp(-Time.deltaTime * 12f));
            }

            if (figure)
            {
                figure.pose = Seated ? Pose.Seated : (velocity.magnitude > 0.15f ? Pose.Walking : Pose.Standing);
                figure.stepFreq = Mathf.Lerp(1.4f, 2.0f, velocity.magnitude / walkSpeed);
                figure.headPitchTarget = R.view && R.view.IsFirstPerson ? Mathf.Clamp(Pitch, -20f, 50f) : 4f;
            }
        }

        public void SitIn(Seat s)
        {
            if (!s || !s.Free) return;
            CurrentSeat = s;
            s.occupant = this;
            velocity = Vector3.zero;
            cc.enabled = false;
            transform.SetPositionAndRotation(new Vector3(s.transform.position.x, s.floorY, s.transform.position.z), s.transform.rotation);
            Yaw = s.transform.eulerAngles.y;
        }

        public void StandUp()
        {
            if (!CurrentSeat) return;
            var s = CurrentSeat;
            s.occupant = null;
            CurrentSeat = null;
            // Step into the aisle.
            transform.position = new Vector3(0f, 0f, Mathf.Clamp(s.transform.position.z, boundsZ.x, boundsZ.y));
            cc.enabled = true;
        }

        public Seat NearestFreeSeat(float within)
        {
            Seat best = null; float bestD = within;
            foreach (var s in R.seats)
            {
                if (!s.Free) continue;
                Vector3 a = s.transform.position; a.y = 0f;
                Vector3 b = transform.position; b.y = 0f;
                float d = Vector3.Distance(a, b);
                if (d < bestD) { bestD = d; best = s; }
            }
            return best;
        }

        public void SetFigureVisible(bool v) { if (figure) figure.SetVisible(v); }
    }
}

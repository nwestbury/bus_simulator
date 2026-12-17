using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HeadsUp
{
    /// <summary>
    /// The two views (spec §4): isometric overview (a long-lens perspective that reads like an
    /// orthographic dollhouse, roof hidden) and first person (peeking). F switches; Q/E turn the iso view;
    /// RMB focuses in first person. Both are Cinemachine cameras moved by this script; the Brain blends.
    /// </summary>
    public class ViewModeController : MonoBehaviour
    {
        public CinemachineCamera isoCam;
        public CinemachineCamera fpCam;
        public GameObject[] hideInIso;          // the roof
        public float isoDistance = 40f;
        public float isoPitch = 52f;
        public float isoFov = 8.5f;          // close on the Rider; the scroll wheel zooms
        public Vector2 isoFovRange = new Vector2(5.5f, 15f);
        public float fpFov = 62f;
        public float focusFov = 30f;
        public float mouseSensitivity = 0.11f;
        public bool attentionOverlay = true;

        public bool IsFirstPerson { get; private set; }
        public bool IsIsometric => !IsFirstPerson;
        public bool Focusing { get; private set; }
        public float IsoYaw => isoYaw;
        public Transform FirstPersonCamera => fpCam.transform;

        float isoYaw = -45f, isoYawTarget = -45f, isoFovTarget = -1f, isoFovNow;
        Vector3 isoFocus;
        float fov;
        Vector3 lean;
        Ride R => Ride.I;

        void Start()
        {
            fov = fpFov;
            isoFocus = Vector3.zero;
            SetMode(false, instant: true);
        }

        public void SetMode(bool firstPerson, bool instant = false)
        {
            IsFirstPerson = firstPerson;
            isoCam.Priority = firstPerson ? 0 : 10;
            fpCam.Priority = firstPerson ? 10 : 0;
            if (firstPerson && R && R.rider) { R.rider.Pitch = 8f; }
            foreach (var g in hideInIso) if (g) g.SetActive(firstPerson);
            if (R && R.rider) R.rider.SetFigureVisible(!firstPerson);
            ApplyCursor();
            if (instant) { UpdateIso(true); UpdateFp(); }
        }

        [Tooltip("Lock the cursor in first person. Off by default in the Linux Editor, where a pointer grab can stall the X server (WSLg).")]
        public bool lockCursor = Application.platform != RuntimePlatform.LinuxEditor;
        bool? cursorLocked;

        void ApplyCursor()
        {
            bool modal = R && R.hud && R.hud.Modal;
            bool locked = IsFirstPerson && !modal && R && R.flow.State == RunState.Running;
            if (cursorLocked == locked) return;      // only touch the OS cursor when the state changes
            cursorLocked = locked;
            Cursor.lockState = locked && lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !(locked && lockCursor);
        }

        void Update()
        {
            if (R == null) return;
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            bool playing = R.flow.State == RunState.Running;
            bool modal = R.hud && R.hud.Modal;

            if (playing && !modal && kb != null)
            {
                if (kb.fKey.wasPressedThisFrame) SetMode(!IsFirstPerson);
                if (IsIsometric)
                {
                    if (kb.qKey.wasPressedThisFrame) isoYawTarget -= 90f;
                    if (kb.eKey.wasPressedThisFrame && !(R.interactor && R.interactor.HasTarget)) isoYawTarget += 90f;
                }
                if (kb.oKey.wasPressedThisFrame) attentionOverlay = !attentionOverlay;
                if (IsIsometric && mouse != null)
                {
                    float scroll = mouse.scroll.ReadValue().y;
                    if (Mathf.Abs(scroll) > 0.01f) isoFovTarget = Mathf.Clamp(isoFovTarget - Mathf.Sign(scroll) * 1.0f, isoFovRange.x, isoFovRange.y);
                }
            }
            ApplyCursor();

            Focusing = IsFirstPerson && playing && !modal && mouse != null && mouse.rightButton.isPressed;
            if (IsFirstPerson && playing && !modal && mouse != null)
            {
                Vector2 raw = mouse.delta.ReadValue();
                // Some backends (WSLg) report garbage deltas, and the first frame after a lock can jump: reject both.
                if (!float.IsFinite(raw.x) || !float.IsFinite(raw.y)) raw = Vector2.zero;
                raw = Vector2.ClampMagnitude(raw, 120f);
                Vector2 d = raw * mouseSensitivity * (Focusing ? 0.5f : 1f);
                var rider = R.rider;
                rider.Yaw += d.x;
                rider.Pitch = Mathf.Clamp(rider.Pitch - d.y, -70f, 75f);
                if (rider.Seated)
                {
                    // Seated, you can turn your head but not spin around.
                    float seatYaw = rider.CurrentSeat.transform.eulerAngles.y;
                    rider.Yaw = seatYaw + Mathf.Clamp(Mathf.DeltaAngle(seatYaw, rider.Yaw), -150f, 150f);
                }
            }
        }

        void LateUpdate()
        {
            if (R == null) return;
            UpdateIso(false);
            UpdateFp();
        }

        void UpdateIso(bool instant)
        {
            float k = instant ? 1f : 1f - Mathf.Exp(-Time.unscaledDeltaTime * 6f);
            isoYaw = Mathf.Lerp(isoYaw, isoYawTarget, k);
            if (isoFovTarget < 0f) { isoFovTarget = isoFov; isoFovNow = isoFov; }
            isoFovNow = Mathf.Lerp(isoFovNow, isoFovTarget, instant ? 1f : 1f - Mathf.Exp(-Time.unscaledDeltaTime * 8f));
            // Follow the Rider along the bus; zoomed out, drift back toward the middle so the whole bus fits.
            float wide = Mathf.InverseLerp(isoFovRange.x, isoFovRange.y, isoFovNow);
            Vector3 target = R.rider ? new Vector3(R.rider.transform.position.x * (1f - wide), 0.8f, Mathf.Lerp(Mathf.Clamp(R.rider.transform.position.z, -4.2f, 4.2f), 0f, wide)) : Vector3.zero;
            isoFocus = Vector3.Lerp(isoFocus, target, instant ? 1f : 1f - Mathf.Exp(-Time.unscaledDeltaTime * 2f));
            var rot = Quaternion.Euler(isoPitch, isoYaw, 0f);
            isoCam.transform.SetPositionAndRotation(isoFocus - rot * Vector3.forward * isoDistance, rot);
            var lens = isoCam.Lens; lens.FieldOfView = isoFovNow; lens.NearClipPlane = 5f; lens.FarClipPlane = 200f; isoCam.Lens = lens;
        }

        void UpdateFp()
        {
            if (!R.rider) return;
            float target = Focusing ? focusFov : fpFov;
            fov = Mathf.Lerp(fov, target, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 10f));
            var rider = R.rider;
            Vector3 eye = rider.HeadPosition;
            // Leaning while focusing: a little forward, for over-the-shoulder reads.
            var look = Quaternion.Euler(rider.Pitch, rider.Yaw, 0f);
            if (Focusing)
            {
                // Lean toward what you're reading (spec §5.3), never more than a hand's width.
                Vector3 toward = R.peek && R.peek.Target ? R.peek.Target.Center - eye : Quaternion.Euler(0f, rider.Yaw, 0f) * Vector3.forward;
                toward.y = 0f;
                lean = Vector3.Lerp(lean, Vector3.ClampMagnitude(toward, 1f).normalized * 0.16f, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 8f));
            }
            else lean = Vector3.Lerp(lean, Vector3.zero, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 8f));
            eye += lean;
            fpCam.transform.SetPositionAndRotation(eye, look);
            var lens = fpCam.Lens; lens.FieldOfView = fov; lens.NearClipPlane = 0.05f; lens.FarClipPlane = 300f; fpCam.Lens = lens;
        }
    }
}

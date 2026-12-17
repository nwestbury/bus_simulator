using UnityEngine;

namespace HeadsUp
{
    /// <summary>
    /// The isometric battery bar above every phone (spec §5.5): 5 segments, green → yellow (≤ 50%) →
    /// orange (≤ 20%) → red and pulsing (≤ 10%). Shown only in the isometric view.
    /// </summary>
    public class BatteryBar : MonoBehaviour
    {
        public Phone phone;
        public Renderer back;
        public Renderer[] segments = new Renderer[5];
        public Vector3 offset = new Vector3(0f, 0.75f, 0f);

        MaterialPropertyBlock mpb;
        Ride R => Ride.I;

        void LateUpdate()
        {
            bool show = phone && phone.isActiveAndEnabled && R && R.view && R.view.IsIsometric && phone.InHand;
            if (back) back.enabled = show;
            foreach (var s in segments) if (s) s.enabled = show;
            if (!show) return;

            var cam = Camera.main;
            if (phone.owner && phone.owner.figure && phone.owner.figure.head)
                transform.position = phone.owner.figure.head.position + offset;
            if (cam) transform.rotation = Quaternion.LookRotation(cam.transform.forward, cam.transform.up);

            float pct = phone.Battery;
            Color c = pct <= 10f ? Palette.BatteryRed : pct <= 20f ? Palette.BatteryOrange : pct <= 50f ? Palette.BatteryYellow : Palette.BatteryGreen;
            if (pct <= 10f && pct > 0f) c *= 0.75f + 0.25f * Mathf.Sin(Time.unscaledTime * 8f);
            if (phone.State.Dead) c = Palette.BatteryBack;

            mpb ??= new MaterialPropertyBlock();
            int lit = Mathf.CeilToInt(pct / 20f);
            for (int i = 0; i < segments.Length; i++)
            {
                if (!segments[i]) continue;
                mpb.SetColor("_BaseColor", i < lit ? c : Palette.BatteryBack * 1.6f);
                segments[i].SetPropertyBlock(mpb);
            }
        }
    }
}

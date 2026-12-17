using System;
using UnityEngine;

namespace HeadsUp
{
    public enum Expression
    {
        None, Neutral, Absorbed, Glancing, Present, Asleep,
        Guarded, Avoidant, Startled, Shocked, Panic, Annoyed,
        Grateful, Happy, Deadpan, Awe, Determined, Nervous,
    }

    /// <summary>
    /// A stylised, deliberately "heavy" face: big eyes with moving pupils, lids, angled brows and a
    /// two-bar mouth. Expressions are exaggerated poses that snap in fast and ease out, so they read
    /// from the isometric view as well as up close. A base expression comes from the passenger's state;
    /// emotes override it for a few seconds; talking flaps the mouth; blinks happen on their own.
    /// </summary>
    public class Face : MonoBehaviour
    {
        // Rig ---------------------------------------------------------------------------------
        public Transform eyeL, eyeR, pupilL, pupilR, lidL, lidR, lowL, lowR, browL, browR;
        public Transform mouthL, mouthR, mouthInner;

        // Driving ------------------------------------------------------------------------------
        public Expression baseExpression = Expression.Neutral;
        public Vector3? lookTarget;          // world point to look at; null = straight ahead

        Expression emote = Expression.None;
        float emoteUntil, talkUntil, nextBlink, blinkUntil, talkPhase;

        // Current pose (smoothed)
        float browY, browTilt, lid = 1f, squint, curve, open, width = 1f;
        Vector2 gaze;

        const float EyeH = 0.05f, BrowBaseY = 0.066f, MouthY = -0.058f;

        struct Pose
        {
            public float browY, browTilt, lid, squint, curve, open, width;
            public Pose(float browY, float browTilt, float lid, float squint, float curve, float open, float width)
            { this.browY = browY; this.browTilt = browTilt; this.lid = lid; this.squint = squint; this.curve = curve; this.open = open; this.width = width; }
        }

        //                                        browY browTilt lid  squint curve  open  width
        static Pose PoseFor(Expression e) => e switch
        {
            Expression.Absorbed   => new Pose(-0.2f,   0f,   0.55f, 0f,   0f,    0f,   0.85f),
            Expression.Glancing   => new Pose( 0.3f,   0f,   0.95f, 0f,   0f,    0.05f, 0.9f),
            Expression.Present    => new Pose( 0.2f,   0f,   1.0f,  0f,   0.35f, 0f,   1.0f),
            Expression.Asleep     => new Pose(-0.4f,  -4f,   0f,    0f,  -0.1f,  0.35f, 0.7f),
            Expression.Guarded    => new Pose( 0.3f,  14f,   0.9f,  0f,  -0.45f, 0f,   0.75f),
            Expression.Avoidant   => new Pose(-0.1f,  20f,   0.7f,  0.3f,-0.7f,  0f,   0.65f),
            Expression.Startled   => new Pose( 1.0f,   6f,   1.3f,  0f,  -0.2f,  0.5f, 0.8f),
            Expression.Shocked    => new Pose( 1.3f,   0f,   1.45f, 0f,   0f,    1.0f, 0.75f),
            Expression.Panic      => new Pose( 1.2f,  24f,   1.4f,  0f,  -0.6f,  0.9f, 1.15f),
            Expression.Annoyed    => new Pose(-0.8f, -24f,   0.6f,  0.4f,-0.8f,  0f,   0.9f),
            Expression.Grateful   => new Pose( 0.8f,  16f,   0.75f, 0.6f, 1.0f,  0.45f, 1.3f),
            Expression.Happy      => new Pose( 0.5f,   4f,   0.85f, 0.5f, 0.9f,  0.25f, 1.2f),
            Expression.Deadpan    => new Pose(-0.3f,   0f,   0.45f, 0f,  -0.25f, 0f,   1.1f),
            Expression.Awe        => new Pose( 0.9f,  10f,   1.25f, 0f,   0.4f,  0.55f, 0.8f),
            Expression.Determined => new Pose(-0.4f, -16f,   0.85f, 0.2f, 0.6f,  0f,   1.1f),
            Expression.Nervous    => new Pose( 0.6f,  20f,   1.05f, 0f,   0.35f, 0.1f, 1.15f),
            _                     => new Pose( 0f,     0f,   1.0f,  0f,   0.1f,  0f,   1.0f),
        };

        public void Emote(Expression e, float seconds = 2.5f)
        {
            emote = e;
            emoteUntil = Time.time + seconds;
        }

        public void Talk(float seconds) => talkUntil = Mathf.Max(talkUntil, Time.time + seconds);

        public Expression Current => emote != Expression.None && Time.time < emoteUntil ? emote : baseExpression;

        void Start() { nextBlink = Time.time + UnityEngine.Random.Range(1f, 4f); }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) dt = Time.unscaledDeltaTime;
            var e = Current;
            var p = PoseFor(e);

            // Heavy: snap into a new pose fast, settle slower.
            float k = 1f - Mathf.Exp(-dt * 16f);
            browY = Mathf.Lerp(browY, p.browY, k);
            browTilt = Mathf.Lerp(browTilt, p.browTilt, k);
            lid = Mathf.Lerp(lid, p.lid, k);
            squint = Mathf.Lerp(squint, p.squint, k);
            curve = Mathf.Lerp(curve, p.curve, k);
            width = Mathf.Lerp(width, p.width, k);

            // Talking flaps the mouth (a little irregular, so it doesn't look like a metronome).
            float talk = 0f;
            if (Time.time < talkUntil && e != Expression.Asleep)
            {
                talkPhase += dt * 15f;
                talk = Mathf.Clamp01(0.55f + 0.45f * Mathf.Sin(talkPhase) * Mathf.Sin(talkPhase * 0.37f + 1.3f));
            }
            open = Mathf.Lerp(open, Mathf.Max(p.open, talk * 0.75f), 1f - Mathf.Exp(-dt * 22f));

            // Blinks (not while asleep or wide-eyed in shock).
            if (Time.time >= nextBlink)
            {
                blinkUntil = Time.time + 0.12f;
                nextBlink = Time.time + UnityEngine.Random.Range(2.2f, 5.5f);
            }
            float lidNow = Time.time < blinkUntil && e != Expression.Shocked && e != Expression.Panic ? 0f : lid;

            // Gaze: pupils slide toward the look target, in the head's frame.
            Vector2 want = Vector2.zero;
            if (lookTarget.HasValue)
            {
                Vector3 local = transform.InverseTransformDirection(lookTarget.Value - transform.TransformPoint(0f, 0.03f, 0.1f));
                if (local.sqrMagnitude > 1e-6f)
                {
                    local.Normalize();
                    want = new Vector2(Mathf.Clamp(local.x * 1.6f, -1f, 1f), Mathf.Clamp(local.y * 1.6f, -1f, 1f));
                }
            }
            if (e == Expression.Absorbed) want = new Vector2(want.x * 0.3f, -0.9f);
            if (e == Expression.Avoidant) want = new Vector2(-Mathf.Sign(want.x == 0 ? 1f : want.x) * 0.9f, -0.3f);
            gaze = Vector2.Lerp(gaze, want, 1f - Mathf.Exp(-dt * 20f));

            Apply(lidNow);
        }

        void Apply(float lidNow)
        {
            float wide = Mathf.Max(0f, lidNow - 1f);
            float closed = 1f - Mathf.Clamp01(lidNow);
            foreach (var (eye, sign) in new[] { (eyeL, -1f), (eyeR, 1f) })
                if (eye) eye.localScale = new Vector3(0.052f * (1f + wide * 0.25f), EyeH * (1f + wide * 0.7f), 0.022f);
            Vector2 po = new Vector2(gaze.x * 0.011f, gaze.y * 0.012f);
            if (pupilL) pupilL.localPosition = eyeL.localPosition + new Vector3(po.x, po.y, 0.012f);
            if (pupilR) pupilR.localPosition = eyeR.localPosition + new Vector3(po.x, po.y, 0.012f);
            float pupilScale = 1f - wide * 0.35f;   // shock shrinks the pupils
            if (pupilL) pupilL.localScale = new Vector3(0.024f, 0.028f, 0.01f) * pupilScale;
            if (pupilR) pupilR.localScale = new Vector3(0.024f, 0.028f, 0.01f) * pupilScale;

            float eyeTop = EyeH * (1f + wide * 0.7f) * 0.5f;
            SetLid(lidL, eyeL, eyeTop, closed);
            SetLid(lidR, eyeR, eyeTop, closed);
            SetLower(lowL, eyeL, eyeTop, squint);
            SetLower(lowR, eyeR, eyeTop, squint);

            float by = BrowBaseY + browY * 0.011f + wide * 0.005f;   // stays on the forehead, clear of the hairline
            if (browL) { browL.localPosition = new Vector3(-0.048f, by, 0.108f); browL.localRotation = Quaternion.Euler(0f, 0f, -browTilt); }
            if (browR) { browR.localPosition = new Vector3(0.048f, by, 0.108f); browR.localRotation = Quaternion.Euler(0f, 0f, browTilt); }

            // Mouth: two half-bars hinged at the centre (smile lifts the outer ends), and a dark opening.
            float half = 0.028f * width;
            float ang = curve * 28f;
            float drop = open * 0.012f;
            if (mouthL)
            {
                mouthL.localPosition = new Vector3(0f, MouthY + drop * 0.5f, 0.111f);
                mouthL.localRotation = Quaternion.Euler(0f, 0f, -ang);
                mouthL.localScale = new Vector3(half, 1f, 1f);
            }
            if (mouthR)
            {
                mouthR.localPosition = new Vector3(0f, MouthY + drop * 0.5f, 0.111f);
                mouthR.localRotation = Quaternion.Euler(0f, 0f, ang);
                mouthR.localScale = new Vector3(half, 1f, 1f);
            }
            if (mouthInner)
            {
                // An oval opening: wider as it opens, wider still in a smile.
                float h = 0.004f + open * 0.03f;
                float w = (0.024f + open * 0.018f + Mathf.Max(0f, curve) * 0.014f) * Mathf.Lerp(1f, width, 0.5f);
                mouthInner.gameObject.SetActive(open > 0.04f);
                mouthInner.localPosition = new Vector3(0f, MouthY - h * 0.5f + Mathf.Max(0f, curve) * 0.006f, 0.106f);
                mouthInner.localScale = new Vector3(w, h, 0.012f);
            }
        }

        static void SetLid(Transform lidPivot, Transform eye, float eyeTop, float closed)
        {
            if (!lidPivot || !eye) return;
            lidPivot.localPosition = eye.localPosition + new Vector3(0f, eyeTop + 0.002f, 0.004f);
            lidPivot.localScale = new Vector3(1f, Mathf.Max(0.001f, closed), 1f);
        }

        static void SetLower(Transform lowPivot, Transform eye, float eyeTop, float amount)
        {
            if (!lowPivot || !eye) return;
            lowPivot.localPosition = eye.localPosition + new Vector3(0f, -eyeTop - 0.002f, 0.004f);
            lowPivot.localScale = new Vector3(1f, Mathf.Max(0.001f, amount * 0.45f), 1f);
        }

        // ---------------------------------------------------------------- construction

        public static Face Build(Transform head, FigureLook look, Func<Color, Material> mat)
        {
            var face = head.gameObject.AddComponent<Face>();
            var white = mat(Palette.EyeWhite);
            var ink = mat(Palette.Ink);
            var skin = mat(look.skin);
            var brow = mat(look.hair == Palette.HairGrey ? Palette.HairGrey * 0.8f : look.hair * 0.8f);
            var inner = mat(Palette.MouthInner);
            var lip = mat(Palette.Ink * 1.1f);

            Transform Eye(string n, float x)
            {
                var e = Figure.Prim(PrimitiveType.Sphere, n, head, new Vector3(x, 0.028f, 0.104f), new Vector3(0.052f, EyeH, 0.022f), white).transform;
                return e;
            }
            face.eyeL = Eye("EyeL", -0.045f);
            face.eyeR = Eye("EyeR", 0.045f);
            face.pupilL = Figure.Prim(PrimitiveType.Sphere, "PupilL", head, face.eyeL.localPosition + new Vector3(0, 0, 0.012f), new Vector3(0.024f, 0.028f, 0.01f), ink).transform;
            face.pupilR = Figure.Prim(PrimitiveType.Sphere, "PupilR", head, face.eyeR.localPosition + new Vector3(0, 0, 0.012f), new Vector3(0.024f, 0.028f, 0.01f), ink).transform;

            // Lids: pivots at the top/bottom edge of each eye; a skin box hangs from each and scales in Y.
            Transform Lid(string n, Transform eye, bool upper)
            {
                var pivot = new GameObject(n).transform;
                pivot.SetParent(head, false);
                pivot.localPosition = eye.localPosition;
                Figure.Prim(PrimitiveType.Sphere, n + "Skin", pivot, new Vector3(0f, upper ? -EyeH * 0.5f : EyeH * 0.5f, 0f), new Vector3(0.06f, EyeH * 1.05f, 0.03f), skin);
                return pivot;
            }
            face.lidL = Lid("LidL", face.eyeL, true);
            face.lidR = Lid("LidR", face.eyeR, true);
            face.lowL = Lid("LowL", face.eyeL, false);
            face.lowR = Lid("LowR", face.eyeR, false);

            face.browL = Figure.Prim(PrimitiveType.Cube, "BrowL", head, new Vector3(-0.048f, BrowBaseY, 0.112f), new Vector3(0.052f, 0.016f, 0.016f), brow).transform;
            face.browR = Figure.Prim(PrimitiveType.Cube, "BrowR", head, new Vector3(0.048f, BrowBaseY, 0.112f), new Vector3(0.052f, 0.016f, 0.016f), brow).transform;

            // Mouth halves: a pivot at the centre, the bar extends outward, so rotating lifts/drops the corner.
            Transform Half(string n, float dir)
            {
                var pivot = new GameObject(n).transform;
                pivot.SetParent(head, false);
                pivot.localPosition = new Vector3(0f, MouthY, 0.111f);
                Figure.Prim(PrimitiveType.Cube, n + "Bar", pivot, new Vector3(dir * 0.5f, 0f, 0f), new Vector3(1f, 0.01f, 0.012f), lip);
                return pivot;
            }
            face.mouthL = Half("MouthL", -1f);
            face.mouthR = Half("MouthR", 1f);
            face.mouthInner = Figure.Prim(PrimitiveType.Sphere, "MouthInner", head, new Vector3(0f, MouthY, 0.106f), new Vector3(0.03f, 0.004f, 0.012f), inner).transform;
            Figure.Prim(PrimitiveType.Sphere, "Tongue", face.mouthInner, new Vector3(0f, -0.28f, 0.12f), new Vector3(0.6f, 0.4f, 0.7f), mat(Palette.Coral));
            return face;
        }
    }
}

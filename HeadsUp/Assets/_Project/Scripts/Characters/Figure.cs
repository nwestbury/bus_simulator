using System;
using UnityEngine;

namespace HeadsUp
{
    public enum Pose { Standing, Seated, Walking }

    [Serializable]
    public class FigureLook
    {
        public Color skin = Palette.Skin2;
        public Color hair = Palette.Hair;
        public Color top = Palette.SeatBlue;
        public Color bottom = Palette.Charcoal;
        public Color shoes = Palette.Charcoal;
        public string hat;          // null, "cap", "beret", "beanie"
        public Color hatColor = Palette.Charcoal;
        public bool earbuds;
        public float height = 1f;   // uniform scale
        public float build = 1f;    // torso width
    }

    /// <summary>
    /// A chunky primitive person with procedural motion (character-motion floor):
    /// gait bob, opposite limb swing, breathing when idle, damped head pitch for heads-down / heads-up.
    /// </summary>
    public class Figure : MonoBehaviour
    {
        public Transform hips, torso, neck, head;
        public Transform thighL, thighR, shinL, shinR, armL, armR;
        public Transform phoneMount;
        public Face face;
        public Transform eye;               // eye point, used for first-person and for screen facing
        public Renderer[] bodyRenderers;

        public Pose pose = Pose.Standing;
        [Range(-30, 60)] public float headPitchTarget;    // + looks down
        public float headYawTarget;
        public bool holdingPhone;

        public float stepFreq = 1.9f;
        public float bobAmp = 0.035f;

        float headPitch, headYaw, gait, phase, breathT;
        float seatedHipY = 0.47f, standingHipY = 0.92f;
        float hipY;

        void Start() { hipY = pose == Pose.Seated ? seatedHipY : standingHipY; breathT = UnityEngine.Random.value * 10f; }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            // Never let a bad value poison the pose forever (it would log errors every frame).
            if (!float.IsFinite(phase) || phase > 1e4f) phase = 0f;
            if (!float.IsFinite(hipY)) hipY = standingHipY;
            if (!float.IsFinite(headPitch)) headPitch = 0f;
            if (!float.IsFinite(headYaw)) headYaw = 0f;
            if (!float.IsFinite(stepFreq)) stepFreq = 1.9f;
            bool walking = pose == Pose.Walking;
            gait = Mathf.MoveTowards(gait, walking ? 1f : 0f, dt / 0.3f);
            phase += dt * stepFreq * Mathf.PI * 2f * (walking ? 1f : 0.3f);
            breathT += dt;

            float targetHip = pose == Pose.Seated ? seatedHipY : standingHipY;
            hipY = Mathf.Lerp(hipY, targetHip, 1f - Mathf.Exp(-dt * 10f));
            float bob = Mathf.Abs(Mathf.Sin(phase)) * bobAmp * gait;
            float breathe = Mathf.Sin(breathT * 0.6f * Mathf.PI * 2f) * 0.006f;
            if (hips) hips.localPosition = new Vector3(0f, hipY + bob, 0f);
            if (torso)
            {
                torso.localScale = new Vector3(1f + breathe, 1f + breathe * 1.5f, 1f + breathe);
                torso.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phase * 0.5f) * 2f * gait);
            }

            // Legs: seated = thighs forward, shins down; walking = swing.
            float swing = Mathf.Sin(phase) * 24f * gait;
            float seated = pose == Pose.Seated ? 1f : 0f;
            if (thighL) thighL.localRotation = Quaternion.Euler(Mathf.Lerp(swing, -88f, seated), 0f, 0f);
            if (thighR) thighR.localRotation = Quaternion.Euler(Mathf.Lerp(-swing, -88f, seated), 0f, 0f);
            if (shinL) shinL.localRotation = Quaternion.Euler(Mathf.Lerp(Mathf.Max(0f, -swing) * 0.8f, 88f, seated), 0f, 0f);
            if (shinR) shinR.localRotation = Quaternion.Euler(Mathf.Lerp(Mathf.Max(0f, swing) * 0.8f, 88f, seated), 0f, 0f);

            // Arms: hold the phone in front of the chest, or swing.
            float armPitch = holdingPhone ? -76f : -swing * 0.8f;
            float armPitchR = holdingPhone ? -76f : swing * 0.8f;
            float armYaw = holdingPhone ? 26f : 0f;
            if (armL) armL.localRotation = Quaternion.Euler(armPitch, armYaw, 4f);
            if (armR) armR.localRotation = Quaternion.Euler(armPitchR, -armYaw, -4f);

            // Head: damped look.
            headPitch = Mathf.Lerp(headPitch, headPitchTarget, 1f - Mathf.Exp(-dt * 4f));
            headYaw = Mathf.Lerp(headYaw, headYawTarget, 1f - Mathf.Exp(-dt * 4f));
            if (neck) neck.localRotation = Quaternion.Euler(headPitch, headYaw, 0f);
        }

        public void SetVisible(bool visible)
        {
            // Everything under the figure, including what it carries (the Rider's cake).
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = visible;
        }

        // ---------------------------------------------------------------- construction

        /// <summary>Builds a figure from primitives. <paramref name="mat"/> returns a palette material for a color.</summary>
        public static Figure Build(string name, Transform parent, FigureLook look, Func<Color, Material> mat)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localScale = Vector3.one * look.height;
            var f = root.gameObject.AddComponent<Figure>();

            f.hips = Node("Hips", root, new Vector3(0, 0.92f, 0));

            // Legs (pivot at the hip joint, the primitive hangs below)
            f.thighL = Node("ThighL", f.hips, new Vector3(-0.1f, 0, 0));
            f.thighR = Node("ThighR", f.hips, new Vector3(0.1f, 0, 0));
            Prim(PrimitiveType.Cube, "Thigh", f.thighL, new Vector3(0, -0.22f, 0), new Vector3(0.15f, 0.46f, 0.16f), mat(look.bottom));
            Prim(PrimitiveType.Cube, "Thigh", f.thighR, new Vector3(0, -0.22f, 0), new Vector3(0.15f, 0.46f, 0.16f), mat(look.bottom));
            f.shinL = Node("ShinL", f.thighL, new Vector3(0, -0.45f, 0));
            f.shinR = Node("ShinR", f.thighR, new Vector3(0, -0.45f, 0));
            Prim(PrimitiveType.Cube, "Shin", f.shinL, new Vector3(0, -0.21f, 0), new Vector3(0.13f, 0.42f, 0.13f), mat(look.bottom));
            Prim(PrimitiveType.Cube, "Shin", f.shinR, new Vector3(0, -0.21f, 0), new Vector3(0.13f, 0.42f, 0.13f), mat(look.bottom));
            Prim(PrimitiveType.Cube, "Shoe", f.shinL, new Vector3(0, -0.44f, 0.05f), new Vector3(0.14f, 0.07f, 0.24f), mat(look.shoes));
            Prim(PrimitiveType.Cube, "Shoe", f.shinR, new Vector3(0, -0.44f, 0.05f), new Vector3(0.14f, 0.07f, 0.24f), mat(look.shoes));

            // Torso: tapered (wider shoulders), two-tone
            f.torso = Node("Torso", f.hips, Vector3.zero);
            Prim(PrimitiveType.Cube, "Belly", f.torso, new Vector3(0, 0.14f, 0), new Vector3(0.34f * look.build, 0.28f, 0.22f), mat(look.top));
            Prim(PrimitiveType.Cube, "Chest", f.torso, new Vector3(0, 0.4f, 0), new Vector3(0.42f * look.build, 0.26f, 0.25f), mat(look.top));

            // Arms (pivot at the shoulder)
            f.armL = Node("ArmL", f.torso, new Vector3(-0.25f * look.build, 0.5f, 0));
            f.armR = Node("ArmR", f.torso, new Vector3(0.25f * look.build, 0.5f, 0));
            Prim(PrimitiveType.Cube, "Arm", f.armL, new Vector3(0, -0.24f, 0), new Vector3(0.11f, 0.5f, 0.12f), mat(look.top));
            Prim(PrimitiveType.Cube, "Arm", f.armR, new Vector3(0, -0.24f, 0), new Vector3(0.11f, 0.5f, 0.12f), mat(look.top));
            Prim(PrimitiveType.Sphere, "Hand", f.armL, new Vector3(0, -0.52f, 0), Vector3.one * 0.09f, mat(look.skin));
            Prim(PrimitiveType.Sphere, "Hand", f.armR, new Vector3(0, -0.52f, 0), Vector3.one * 0.09f, mat(look.skin));

            // Neck + head (pivot at the neck so heads-down tilts the whole head)
            f.neck = Node("Neck", f.torso, new Vector3(0, 0.56f, 0));
            Prim(PrimitiveType.Cylinder, "NeckMesh", f.neck, new Vector3(0, 0.04f, 0), new Vector3(0.09f, 0.05f, 0.09f), mat(look.skin));
            f.head = Node("Head", f.neck, new Vector3(0, 0.17f, 0.01f));
            Prim(PrimitiveType.Sphere, "Face", f.head, Vector3.zero, new Vector3(0.23f, 0.26f, 0.24f), mat(look.skin));
            Prim(PrimitiveType.Sphere, "Hair", f.head, new Vector3(0, 0.05f, -0.025f), new Vector3(0.25f, 0.21f, 0.25f), mat(look.hair));
            Prim(PrimitiveType.Cube, "Nose", f.head, new Vector3(0, -0.01f, 0.12f), new Vector3(0.035f, 0.05f, 0.04f), mat(look.skin));
            switch (look.hat)
            {
                case "cap":
                    Prim(PrimitiveType.Cylinder, "Cap", f.head, new Vector3(0, 0.11f, 0), new Vector3(0.26f, 0.05f, 0.26f), mat(look.hatColor));
                    Prim(PrimitiveType.Cube, "Brim", f.head, new Vector3(0, 0.08f, 0.14f), new Vector3(0.2f, 0.02f, 0.12f), mat(look.hatColor));
                    break;
                case "beret":
                    Prim(PrimitiveType.Sphere, "Beret", f.head, new Vector3(0.03f, 0.12f, -0.01f), new Vector3(0.29f, 0.08f, 0.27f), mat(look.hatColor));
                    break;
                case "beanie":
                    Prim(PrimitiveType.Sphere, "Beanie", f.head, new Vector3(0, 0.08f, -0.01f), new Vector3(0.27f, 0.2f, 0.27f), mat(look.hatColor));
                    break;
            }
            if (look.earbuds)
            {
                Prim(PrimitiveType.Sphere, "Earbud", f.head, new Vector3(-0.115f, -0.01f, 0.01f), Vector3.one * 0.03f, mat(Palette.Accent));
                Prim(PrimitiveType.Sphere, "Earbud", f.head, new Vector3(0.115f, -0.01f, 0.01f), Vector3.one * 0.03f, mat(Palette.Accent));
            }
            f.eye = Node("Eye", f.head, new Vector3(0, 0.02f, 0.1f));
            f.face = Face.Build(f.head, look, mat);

            // The phone sits between the hands, in front of the chest.
            f.phoneMount = Node("PhoneMount", f.torso, new Vector3(0, 0.47f, 0.44f));

            f.bodyRenderers = root.GetComponentsInChildren<Renderer>();
            return f;
        }

        static Transform Node(string name, Transform parent, Vector3 pos)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            return t;
        }

        public static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material m, bool keepCollider = false)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (!keepCollider)
            {
                var c = go.GetComponent<Collider>();
                if (c) DestroyCollider(c);
            }
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = m;
            return go;
        }

        static void DestroyCollider(Collider c)
        {
            if (Application.isPlaying) Destroy(c); else DestroyImmediate(c);
        }
    }
}

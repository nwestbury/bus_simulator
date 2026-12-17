using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HeadsUp
{
    public enum Attention { Absorbed, Glancing, Present, Asleep }

    /// <summary>
    /// A passenger: attention state (spec §5.2), Awkwardness (§5.7, short-term) and Reputation (§5.9, whole ride),
    /// boarding and exiting, and the walk between door and seat.
    /// </summary>
    public class Npc : MonoBehaviour
    {
        public string id = "AMA";
        public string displayName = "Ama";
        public Figure figure;
        public Seat seat;
        public Phone phone;
        public Renderer attentionMarker;

        [Header("Schedule")]
        public float boardTime;              // appears at the front door (0 = aboard from the start)
        public bool aboardAtStart = true;

        [Header("Social")]
        public Attention attention = Attention.Absorbed;
        [Range(0, 100)] public float awkwardness;
        public float awkwardnessMultiplier = 1f;
        public float awkwardnessDecayPerSecond = 2f;
        [Range(-100, 100)] public int reputation;

        public bool Aboard { get; private set; }
        public bool Exited { get; private set; }
        public bool Walking { get; private set; }

        MaterialPropertyBlock mpb;
        Ride R => Ride.I;

        public string ReputationLabel =>
            reputation >= 60 ? "Ally" : reputation >= 30 ? "Trusts you" : reputation > -30 ? "Stranger" : reputation > -60 ? "Wary" : "Done";

        public string AwkwardnessLabel => awkwardness >= 100 ? "Done" : awkwardness >= 70 ? "Avoidant" : awkwardness >= 40 ? "Guarded" : "Comfortable";

        void Start()
        {
            Aboard = aboardAtStart;
            SetShown(Aboard);
            if (Aboard && seat) SitNow();
        }

        void Update()
        {
            if (R == null) return;
            if (!Aboard && !Exited && R.flow.State == RunState.Running && R.Now >= boardTime) Board();

            awkwardness = Mathf.Max(0f, awkwardness - awkwardnessDecayPerSecond * Time.deltaTime);
            if (phone && phone.AwayYaw > 0f && Time.time > awayUntil && timesCaught < 2) phone.AwayYaw = 0f;
            if (figure && lookBackUntil > 0f && Time.time > lookBackUntil) { figure.headYawTarget = 0f; lookBackUntil = 0f; }

            if (figure && !Walking)
            {
                figure.headPitchTarget = attention switch
                {
                    Attention.Absorbed => 32f,
                    Attention.Glancing => 14f,
                    Attention.Asleep => 40f,
                    _ => 2f,
                };
                figure.holdingPhone = phone && phone.InHand && attention != Attention.Asleep;
            }
            UpdateFace();
            UpdateMarker();
        }

        public void Emote(Expression e, float seconds = 2.5f) { if (figure && figure.face) figure.face.Emote(e, seconds); }

        /// <summary>The face shows state (§5.2, §5.7, §5.9): attention sets the base, awkwardness and trust colour it.</summary>
        void UpdateFace()
        {
            var f = figure ? figure.face : null;
            if (!f) return;
            var e = attention switch
            {
                Attention.Absorbed => Expression.Absorbed,
                Attention.Glancing => Expression.Glancing,
                Attention.Asleep => Expression.Asleep,
                _ => Expression.Present,
            };
            if (attention != Attention.Asleep)
            {
                if (awkwardness >= 70f) e = Expression.Avoidant;
                else if (awkwardness >= 40f) e = Expression.Guarded;
                else if (attention == Attention.Present && reputation >= 60) e = Expression.Happy;
            }
            f.baseExpression = e;

            // Gaze: the phone when absorbed, the Rider when they're close and she's looking up.
            var rider = R.rider;
            float d = rider ? Vector3.Distance(rider.HeadPosition, figure.head.position) : 99f;
            if (attention == Attention.Absorbed && phone && phone.InHand) f.lookTarget = phone.transform.position;
            else if (rider && d < 3.5f && attention != Attention.Asleep) f.lookTarget = rider.HeadPosition;
            else f.lookTarget = null;
        }

        /// <summary>They saw you in their black screen (spec §5.4): +40 Awkwardness, −20 Reputation, phone angled away.</summary>
        public void CaughtPeeking()
        {
            AddAwkwardness(40f);
            AddReputation(-20);
            Emote(Expression.Shocked, 1.4f);
            StartCoroutine(After(1.4f, () => Emote(Expression.Annoyed, 6f)));
            timesCaught++;
            if (phone) phone.AwayYaw = 50f;
            awayUntil = Time.time + 90f;
            R.hearing.Say(displayName, timesCaught > 1 ? "Seriously? Stop reading my phone." : "Uh. Can I help you?", figure.head, Loudness.Normal);
            if (figure) figure.headYawTarget = 150f;
            lookBackUntil = Time.time + 2.5f;
        }

        public int timesCaught;
        float awayUntil, lookBackUntil;

        public void AddAwkwardness(float amount) => awkwardness = Mathf.Clamp(awkwardness + amount * awkwardnessMultiplier, 0f, 100f);

        public void AddReputation(int amount) => reputation = Mathf.Clamp(reputation + amount, -100, 100);

        // ---------------------------------------------------------------- boarding, sitting, exiting

        void Board()
        {
            Aboard = true;
            SetShown(true);
            var doors = R.doors;
            var path = new List<Vector3>();
            Vector3 door = doors.front.exitPoint.position;
            path.Add(door);
            path.Add(new Vector3(0f, 0f, door.z - 0.6f));
            path.Add(new Vector3(0f, 0f, seat.transform.position.z));
            path.Add(OnDeck(seat));
            StartCoroutine(WalkPath(path, SitNow));
        }

        public void ExitByRearDoor(System.Action onGone)
        {
            if (!Aboard || Exited || Walking) return;
            if (seat) seat.occupant = null;
            var doors = R.doors;
            Vector3 door = doors.rear.exitPoint.position;
            var path = new List<Vector3>
            {
                new Vector3(0f, 0f, figure.transform.position.z),
                new Vector3(0f, 0f, door.z),
                door,
                door + new Vector3(1.6f, 0f, 0f),
            };
            StartCoroutine(WalkPath(path, () => { Exited = true; Aboard = false; SetShown(false); onGone?.Invoke(); }));
        }

        void SitNow()
        {
            if (!seat || !figure) return;
            seat.occupant = this;
            seat.reservedFor = null;
            figure.transform.SetPositionAndRotation(OnDeck(seat), seat.transform.rotation);
            figure.pose = Pose.Seated;
        }

        IEnumerator WalkPath(List<Vector3> path, System.Action done)
        {
            Walking = true;
            figure.pose = Pose.Walking;
            figure.headPitchTarget = 5f;
            figure.holdingPhone = false;
            figure.transform.position = path[0];
            for (int i = 1; i < path.Count; i++)
            {
                Vector3 target = path[i];
                while (true)
                {
                    Vector3 p = figure.transform.position;
                    Vector3 d = target - p; d.y = 0f;
                    if (d.magnitude < 0.03f) break;
                    figure.transform.rotation = Quaternion.Slerp(figure.transform.rotation, Quaternion.LookRotation(d.normalized), 1f - Mathf.Exp(-Time.deltaTime * 10f));
                    figure.transform.position = Vector3.MoveTowards(p, target, 1.1f * Time.deltaTime);
                    yield return null;
                }
            }
            Walking = false;
            done?.Invoke();
        }

        static IEnumerator After(float seconds, System.Action a) { yield return new WaitForSeconds(seconds); a(); }

        static Vector3 OnDeck(Seat s) => new Vector3(s.transform.position.x, s.floorY, s.transform.position.z);

        void SetShown(bool shown)
        {
            if (figure) figure.gameObject.SetActive(shown);
            if (phone) phone.gameObject.SetActive(shown);
            if (attentionMarker) attentionMarker.gameObject.SetActive(shown);
        }

        void UpdateMarker()
        {
            if (!attentionMarker || !figure) return;
            bool show = R.view && R.view.IsIsometric && R.view.attentionOverlay && Aboard;
            attentionMarker.enabled = show;
            if (!show) return;
            attentionMarker.transform.position = figure.head.position + Vector3.up * 0.45f;
            attentionMarker.transform.Rotate(0f, 90f * Time.unscaledDeltaTime, 0f, Space.World);
            mpb ??= new MaterialPropertyBlock();
            Color c = attention switch
            {
                Attention.Absorbed => Palette.AttAbsorbed,
                Attention.Glancing => Palette.AttGlancing,
                Attention.Present => Palette.AttPresent,
                _ => Palette.AttAsleep,
            };
            mpb.SetColor("_BaseColor", c);
            attentionMarker.SetPropertyBlock(mpb);
        }
    }
}

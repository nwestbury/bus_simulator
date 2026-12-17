using System.Collections.Generic;
using UnityEngine;

namespace HeadsUp
{
    /// <summary>
    /// S1 "The Moved Interview" (characters/07_ama_boateng.md). Ama boards at Library Square, sits at 3A
    /// with earbuds in and Do Not Disturb on. At 11:24:20 a silent banner says her interview moved to
    /// 14 Kiln Lane (Arts District, 11:42:30). Her phone dies at 11:38:10. If she knows (and knows which
    /// stop), she gets off at the Arts District; otherwise at Commerce Plaza, 12 minutes too far.
    /// </summary>
    public class AmaStory : MonoBehaviour, ITalkable
    {
        public Npc ama;
        public Phone phone;
        public Transform paper;                 // the printed confirmation (11:33)
        public Transform tommy;                 // the driver, for his answer over the PA

        // Story state -------------------------------------------------------
        public bool Knows { get; private set; }
        public bool StopKnown { get; private set; }
        public bool FoundItHerself { get; private set; }
        public bool PepTalk { get; private set; }
        public bool Honest { get; private set; }
        public bool CoverCaught { get; private set; }
        public bool Disbelieved { get; private set; }
        public bool Charged { get; private set; }
        public float CheckedMailAt { get; private set; } = -1f;
        public float WarnedAt { get; private set; } = -1f;
        public string ExitedAt { get; private set; }
        public bool PhoneDead => phone && phone.State.Dead;

        bool smallTalked, askTommyNextStop, engaged, warned, wishLuckSaid, toldInPerson;
        float engagedUntil, chargeUntil = -1f, nearTimer;
        int timeRep;                            // reputation earned by time spent near her
        readonly HashSet<string> fired = new HashSet<string>();

        static float T(int h, int m, int s = 0) => RideTime.T(h, m, s);
        static readonly float ArtsDistrict = T(11, 42, 30), CommercePlaza = T(11, 45);
        Ride R => Ride.I;

        // ITalkable ----------------------------------------------------------
        public string TalkVerb => ama.attention == Attention.Absorbed && !EngagedNow ? "Tap Ama's shoulder" : "Talk to Ama";
        public Vector3 TalkPoint => ama.figure ? ama.figure.transform.position : transform.position;
        public bool CanTalk => ama.Aboard && !ama.Walking && !ama.Exited && ama.awkwardness < 100f && ama.reputation > -60;
        bool EngagedNow => engaged && R.Now < engagedUntil;

        void Update()
        {
            if (R == null || R.flow.State != RunState.Running || !ama.Aboard) return;
            float t = R.Now;

            // Attention (spec §5.2): Absorbed on her phone; Glancing in Heads-Up moments; Present once it dies.
            if (PhoneDead || EngagedNow) ama.attention = Attention.Present;
            else if (Between(t, Route.HardBrake, Route.HardBrake + 8f) || Between(t, T(11, 24, 20), T(11, 24, 30)) || Between(t, T(11, 26), T(11, 26, 8)))
                ama.attention = Attention.Glancing;
            else if (CheckedMailAt >= 0f && t >= CheckedMailAt && t < CheckedMailAt + 30f) ama.attention = Attention.Glancing;
            else ama.attention = Attention.Absorbed;

            Schedule(t);
            Learn(t);
            TimeTogether();
            Charging(t);
            Exit(t);
        }

        static bool Between(float t, float a, float b) => t >= a && t < b;

        bool Once(string key, float t, float at)
        {
            if (t < at || fired.Contains(key)) return false;
            fired.Add(key);
            return t < at + 5f;     // skip lines if time was jumped past them
        }

        void Say(string text, Loudness l = Loudness.Normal, string obs = null, Expression e = Expression.None, float hold = 3f)
        {
            if (e != Expression.None) ama.Emote(e, hold);
            R.hearing.Say("Ama", text, ama.figure.head, l, obs);
        }

        /// <summary>A line in conversation: her face reacts and her mouth moves while the line is up.</summary>
        void Face(string line, Expression e, float hold = 3.5f)
        {
            if (e != Expression.None) ama.Emote(e, hold);
            if (ama.figure && ama.figure.face) ama.figure.face.Talk(Mathf.Clamp(line.Length * 0.05f, 0.8f, 4.5f));
        }

        // Body schedule (profile §7) ------------------------------------------
        void Schedule(float t)
        {
            if (Once("whisper", t, T(11, 20, 25))) Say("My biggest weakness is… I'm a perfectionist. Ugh. No.", Loudness.Whisper);
            if (Once("brake", t, Route.HardBrake + 0.4f)) Say("NO. No no no.", Loudness.Normal, null, Expression.Panic, 2.5f);
            if (Once("dab", t, T(11, 22, 30))) Say("Okay. Okay. It's fine. Blouse is fine.", Loudness.Normal, null, Expression.Nervous, 3f);
            if (Once("latte", t, T(11, 27, 2)) && CheckedMailAt < 0f && WarnedAt < 0f)
                Say("Omg I spilled coffee on my blazer I look like I lost a fight with a latte.", Loudness.Normal, "AMA-O02", Expression.Deadpan, 4f);
            if (Once("kerning", t, T(11, 29)) && ama.attention != Attention.Absorbed) Say("That kerning is a crime.", Loudness.Normal, null, Expression.Annoyed, 2.5f);
            if (Once("confirm", t, T(11, 33)) && !Knows) Say("Commerce Plaza, twelve o'clock. Commerce Plaza.", Loudness.Whisper, "AMA-O03", Expression.Determined, 3f);
            if (Once("dies", t, T(11, 38, 11)) && PhoneDead) Say("Perfect. Great. Love that.", Loudness.Normal, null, Expression.Deadpan, 6f);
            if (Once("rainbow", t, T(11, 40, 10))) Say("Oh.", Loudness.Whisper, null, Expression.Awe, 5f);

            if (paper) paper.gameObject.SetActive(t >= T(11, 33) && t < T(11, 34, 10) && !Knows);
        }

        // Finding out ------------------------------------------------------------
        void Learn(float t)
        {
            if (!Knows && CheckedMailAt >= 0f && t >= CheckedMailAt)
            {
                Knows = true;
                if (Once("kiln", t, CheckedMailAt) && !toldInPerson)
                {
                    Say("Wait. WAIT. It moved? 14 Kiln Lane. 11:50. KILN LANE. Where is Kiln Lane??", Loudness.Normal, null, Expression.Panic, 5f);
                }
                if (!StopKnown) askTommyNextStop = true;
            }
            // She asks Tommy when the bus is stopped (she won't shout over the engine).
            if (askTommyNextStop && !StopKnown && R.route.DoorsOpenAt(t) != null)
            {
                askTommyNextStop = false;
                R.hearing.Say("Ama", "Sorry! Driver? Which stop is Kiln Lane?", ama.figure.head, Loudness.Loud);
                R.hearing.Say("Tommy", "The Kiln? Arts District. Top floor's some design studio.", tommy, Loudness.PA, "TOM-O01");
                StopKnown = true;
            }
        }

        // Ally is slow on purpose (§5.9): time near her, once you've talked, slowly builds trust.
        void TimeTogether()
        {
            if (!engaged || timeRep >= 25) return;
            float d = Vector3.Distance(R.rider.HeadPosition, ama.figure.head.position);
            if (d > 1.6f) return;
            nearTimer += Time.deltaTime;
            if (nearTimer >= 24f) { nearTimer = 0f; timeRep += 5; ama.AddReputation(5); }
        }

        void Charging(float t)
        {
            if (chargeUntil < 0f) return;
            if (t >= chargeUntil)
            {
                chargeUntil = -1f;
                Charged = true;
                phone.AddCharge(25f);
                ama.AddReputation(20);
                Say("You're an angel. What do I owe you? A logo? I'll design you a logo.", Loudness.Normal, null, Expression.Grateful, 4f);
                // She checks "one last time" before her stop (profile §5.5), sooner if you already told her.
                if (!Knows) CheckedMailAt = Mathf.Max(t + 4f, Disbelieved ? t + 4f : T(11, 40));
                Disbelieved = false;
            }
        }

        void Exit(float t)
        {
            if (ama.Exited || ama.Walking) return;
            bool goesToKiln = Knows && (StopKnown || !PhoneDead);
            if (goesToKiln && t >= ArtsDistrict + 3f && t < ArtsDistrict + 25f)
            {
                if (!wishLuckSaid) { wishLuckSaid = true; Say(ama.reputation >= 30 ? "Wish me luck. No. Wish me competence." : "Okay okay okay. This is me.", Loudness.Normal, null, Expression.Determined, 4f); }
                ExitedAt = "Arts District";
                ama.ExitByRearDoor(null);
            }
            else if (!goesToKiln && t >= CommercePlaza + 3f && t < CommercePlaza + 25f)
            {
                Say("Here we go.", Loudness.Normal, null, Expression.Nervous, 3f);
                ExitedAt = "Commerce Plaza";
                ama.ExitByRearDoor(null);
            }
        }

        // Conversation (profile §9) ----------------------------------------------
        public void OpenTalk()
        {
            var hud = R.hud;
            if (ama.attention == Attention.Absorbed && !EngagedNow)
            {
                // Opener: tap her shoulder. She pulls one earbud out.
                ama.AddAwkwardness(15f);
                Engage();
                Face("Sorry, yeah?", Expression.Startled, 1.2f);
                hud.ShowDialogue("Ama", "Sorry, yeah?", Topics());
                return;
            }
            bool first = !engaged;
            Engage();
            string opener = PhoneDead && first ? "Hi. Sorry. I'm having a day." : first ? "Hi?" : "Yeah?";
            Face(opener, PhoneDead ? Expression.Deadpan : Expression.Glancing, 2f);
            hud.ShowDialogue("Ama", opener, Topics());
        }

        void Engage() { engaged = true; engagedUntil = R.Now + 40f; }

        List<Choice> Topics()
        {
            var nb = R.notebook;
            var list = new List<Choice>();
            bool sawMove = nb.HasAny("AMA-S03", "AMA-S05");

            if (sawMove && !Knows && !CoverCaught)
                list.Add(new Choice("\"I think your interview moved.\"", TellMoved));
            if (Knows && !StopKnown && nb.HasAny("ROUTE-O01", "TOM-O01"))
                list.Add(new Choice("\"Kiln Lane is the Arts District stop. 11:42.\"", TellStop));
            if (!warned && !PhoneDead && (nb.batterySeen.ContainsKey("Ama") || nb.Has("AMA-S06")))
                list.Add(new Choice("\"Your phone's about to die.\"", WarnBattery));
            if (R.rider.powerBankCharges > 0 && !Charged && chargeUntil < 0f && (PhoneDead || phone.Battery < 30f) && ama.reputation > -30)
                list.Add(new Choice($"Offer your power bank ({R.rider.powerBankCharges} charges left)", OfferPowerBank));
            if (!smallTalked)
                list.Add(new Choice("\"Big day?\"", SmallTalk));
            if (Knows && !PepTalk)
                list.Add(new Choice("\"You've got this.\"", Pep));
            list.Add(new Choice("\"Never mind. Sorry.\"", () => R.hud.CloseDialogue()));
            return list;
        }

        void Reply(string line, Expression e = Expression.None) { Face(line, e); R.hud.ShowDialogue("Ama", line, Topics()); }

        void SmallTalk()
        {
            smallTalked = true;
            ama.AddReputation(5);
            Reply("Interview. Second round, design studio. I'm trying very hard not to think about it. Love that for me.", Expression.Nervous);
        }

        void TellMoved()
        {
            Face("…Moved? How would you know that?", Expression.Startled, 6f);
            R.hud.ShowDialogue("Ama", "…Moved? How would you know that?", new List<Choice>
            {
                new Choice("Be honest: \"Sorry. I saw the email banner on your screen.\"", () => Answer(true)),
                new Choice("Cover story: \"I heard the Arts District studio is where they're doing interviews.\"", () => Answer(false)),
            });
        }

        void Answer(bool honest)
        {
            if (honest)
            {
                Honest = true;
                ama.AddAwkwardness(10f);
                ama.AddReputation(10);
                if (!PhoneDead)
                {
                    ama.AddReputation(30);
                    CheckedMailAt = R.Now;
                    toldInPerson = true;
                    Knows = true;
                    askTommyNextStop = !StopKnown;
                    phone.Diverge();
                    Reply(StopKnown
                        ? "You read my— okay. Okay. Weird. Thank you. Weird. Thank you. And it's the Arts District stop?"
                        : "You read my— okay. Weird. Thank you. Oh my god. 14 Kiln Lane, 11:50. Where IS Kiln Lane?", Expression.Panic);
                }
                else if (ama.reputation >= 30)
                {
                    ama.AddReputation(30);
                    Knows = true;
                    toldInPerson = true;
                    askTommyNextStop = true;
                    Reply("My phone's dead, so I can't check. But… okay. I believe you. Weirdly. Kiln Lane. Where is that?", Expression.Panic);
                }
                else
                {
                    Disbelieved = true;
                    Reply("My phone's dead, so I can't check. And no offense, but you're a stranger who's been reading my phone.", Expression.Guarded);
                }
            }
            else
            {
                // No public source for a private email: the cover story is caught (§5.8).
                CoverCaught = true;
                ama.AddAwkwardness(30f);
                ama.AddReputation(-30);
                if (!PhoneDead) { CheckedMailAt = R.Now + 3f; phone.Diverge(); }
                Face("…Were you reading my phone?", Expression.Annoyed, 8f);
                R.hud.ShowDialogue("Ama", "…Were you reading my phone?", new List<Choice> { new Choice("…", () => R.hud.CloseDialogue()) });
            }
        }

        void TellStop()
        {
            StopKnown = true;
            askTommyNextStop = false;
            ama.AddReputation(10);
            Reply("Arts District. 11:42. Okay. Okay okay okay. I can do that.", Expression.Determined);
        }

        void WarnBattery()
        {
            warned = true;
            ama.AddReputation(10);
            phone.Diverge();
            float t = R.Now;
            if (!Knows)
            {
                WarnedAt = t;
                // Before 11:31 she opens Mail at 11:31 (profile §5.5); after that, a few seconds later.
                CheckedMailAt = t < T(11, 31) ? T(11, 31) : t + 6f;
                FoundItHerself = true;
            }
            Reply("Oh. Yeah. Ten hours of rain sounds was ambitious. Thanks. I'll stop the video.", Expression.Grateful);
        }

        void OfferPowerBank()
        {
            R.rider.powerBankCharges--;
            chargeUntil = R.Now + 30f;
            phone.Diverge();
            Face("Wait, really? Okay. I'll hold still. Thirty seconds.", Expression.Awe, 3f);
            R.hud.ShowDialogue("Ama", "Wait, really? Okay. I'll hold still. Thirty seconds.", new List<Choice> { new Choice("…", () => R.hud.CloseDialogue()) });
        }

        void Pep()
        {
            PepTalk = true;
            ama.AddReputation(10);
            Reply("If I get this, I'm designing a poster about you. 'The Stranger on the Twelve.'", Expression.Grateful);
        }

        public bool Charging01(out float k)
        {
            k = chargeUntil < 0f ? 0f : 1f - (chargeUntil - R.Now) / 30f;
            return chargeUntil >= 0f;
        }

        // Endings ----------------------------------------------------------------
        /// <summary>Will she make it to Kiln Lane on time (from what she knows now)?</summary>
        public bool WillMakeIt => ExitedAt == "Arts District" || (ExitedAt == null && Knows && (StopKnown || !PhoneDead));

        public string Postcard()
        {
            if (!WillMakeIt) return Knows
                ? "She worked out Kiln Lane too late, and ran the twelve minutes back from Commerce Plaza. They waited. Mostly."
                : "She waited at the wrong office for twenty minutes. They rescheduled. She's still a bit mad about it.";
            if (FoundItHerself && !Honest) return "She ran the last block in her interview shoes. Got a second interview.";
            if (PepTalk && ama.reputation >= 60) return "She got the job. Her first project was the poster for next year's fair. Look closely at the bus in the corner.";
            return "She got the job. She still has the coffee-stained blazer. Lucky blazer.";
        }
    }
}

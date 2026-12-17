using System.Collections.Generic;
using UnityEngine;

namespace HeadsUp
{
    /// <summary>
    /// Tommy, the driver (characters/01_tommy.md): Present, always. Talks at stops only (eyes on the road
    /// while moving), and makes the PA announcements.
    /// </summary>
    public class TommyTalk : MonoBehaviour, ITalkable
    {
        public Npc tommy;
        Ride R => Ride.I;
        readonly HashSet<string> announced = new HashSet<string>();
        bool greeted, askedKiln;

        public string TalkVerb => "Talk to Tommy (the driver)";
        public Vector3 TalkPoint => tommy.figure.transform.position + new Vector3(0.6f, 0f, -0.3f);
        public bool CanTalk => R.route.DoorsOpenAt(R.Now) != null;

        void Update()
        {
            if (R == null || R.flow.State != RunState.Running) return;
            tommy.attention = Attention.Present;
            float t = R.Now;
            foreach (var s in R.route.stops)
            {
                // Announce 25 s before arriving (and at the start).
                float at = s.arrive - 25f;
                if (s.name == "Harbor Terminal") at = R.clock.startTime + 1f;
                if (t >= at && t < at + 5f && announced.Add(s.name))
                    R.hearing.Say("Tommy", s.name == "Harbor Terminal" ? s.announcement : "Next stop, " + s.announcement, tommy.figure.head, Loudness.PA);
            }
            if (t >= Route.HardBrake + 1f && t < Route.HardBrake + 6f && announced.Add("brake"))
            {
                tommy.Emote(Expression.Nervous, 3f);
                R.hearing.Say("Tommy", "Sorry folks! Van cut me off. Everybody alright?", tommy.figure.head, Loudness.PA);
            }
            if (t >= RideTime.T(11, 26, 2) && t < RideTime.T(11, 26, 8) && announced.Add("goose"))
            {
                tommy.Emote(Expression.Shocked, 1.5f);
                R.hearing.Say("Tommy", "Whoa, whoa. Is that a goose? Go on, mate, get on, I'll hold the door.", tommy.figure.head, Loudness.PA);
            }
        }

        public void OpenTalk()
        {
            var nb = R.notebook;
            var list = new List<Choice>();
            if (!askedKiln && nb.HasAny("AMA-S03", "AMA-S05"))
                list.Add(new Choice("\"Which stop is Kiln Lane?\"", () =>
                {
                    askedKiln = true;
                    R.hearing.Say("Tommy", "The Kiln? Arts District. Top floor's some design studio.", tommy.figure.head, Loudness.Normal, "TOM-O01");
                    R.hud.ShowDialogue("Tommy", "The Kiln? Arts District. Top floor's some design studio. Stop after Greenway.", Options());
                }));
            list.AddRange(Options());
            string opener = greeted ? "Still here?" : "Morning! Mind the line.";
            greeted = true;
            R.hud.ShowDialogue("Tommy", opener, list);
        }

        List<Choice> Options() => new List<Choice>
        {
            new Choice($"\"How far to {Route.RiderStop}?\"", () =>
            {
                int here = R.route.IndexOf(R.route.CurrentOrPrevious(R.Now).name);
                int target = R.route.IndexOf(Route.RiderStop);
                int n = target - here;
                string line = n > 0 ? $"{n} stop{(n == 1 ? "" : "s")}. Fair's on, so it'll be busy. Twelve minutes, give or take." : n == 0 ? "This is it! Mind the step." : "Ah, that's behind us, I'm afraid.";
                R.hud.ShowDialogue("Tommy", line, new List<Choice> { new Choice("\"Thanks.\"", () => R.hud.CloseDialogue()) });
            }),
            new Choice("\"Thanks.\"", () => R.hud.CloseDialogue()),
        };
    }
}

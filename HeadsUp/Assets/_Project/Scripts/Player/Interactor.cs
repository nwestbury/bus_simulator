using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HeadsUp
{
    public class Choice
    {
        public string label;
        public System.Action pick;
        public Choice(string label, System.Action pick) { this.label = label; this.pick = pick; }
    }

    /// <summary>Someone (or something) the Rider can talk to with E.</summary>
    public interface ITalkable
    {
        string TalkVerb { get; }            // "Talk to Ama"
        Vector3 TalkPoint { get; }
        bool CanTalk { get; }
        void OpenTalk();
    }

    /// <summary>
    /// E to interact (spec §8): talk to whoever is within reach, or get off at an open door.
    /// Builds the prompt line the HUD shows.
    /// </summary>
    public class Interactor : MonoBehaviour
    {
        public float reach = 1.4f;
        public List<MonoBehaviour> talkables = new List<MonoBehaviour>();

        public string Prompt { get; private set; }
        public bool HasTarget => target != null || doorStop != null;

        ITalkable target;
        Stop doorStop;
        Ride R => Ride.I;

        void Update()
        {
            target = null; doorStop = null; Prompt = null;
            if (R == null || R.flow.State != RunState.Running || R.hud.Modal) return;
            var rider = R.rider;
            Vector3 p = rider.transform.position;

            float best = reach;
            foreach (var mb in talkables)
            {
                if (!mb || !(mb is ITalkable t) || !t.CanTalk) continue;
                Vector3 tp = t.TalkPoint; tp.y = 0f;
                float d = Vector3.Distance(new Vector3(p.x, 0f, p.z), tp);
                if (d < best) { best = d; target = t; }
            }

            var open = R.route.DoorsOpenAt(R.Now);
            if (open != null && R.doors.Open)
            {
                R.doors.NearestDoor(p, out float dd);
                if (dd < 1.3f && (target == null || dd < best)) { doorStop = open; target = null; }
            }

            if (target != null) Prompt = "[E] " + target.TalkVerb;
            else if (doorStop != null) Prompt = "[E] Get off at " + doorStop.name;
            else if (R.view.IsFirstPerson) Prompt = null;   // look-only: no sitting or standing here
            else if (!rider.Seated && rider.NearestFreeSeat(1.3f)) Prompt = "[C] Sit";
            else if (rider.Seated) Prompt = "[C] Stand up";

            var kb = Keyboard.current;
            if (kb == null || !kb.eKey.wasPressedThisFrame) return;
            if (target != null) target.OpenTalk();
            else if (doorStop != null) ConfirmGetOff(doorStop);
        }

        void ConfirmGetOff(Stop stop)
        {
            bool yours = stop.name == Route.RiderStop;
            string line = yours
                ? $"{stop.name}. Your stop. The picnic's a five-minute walk."
                : $"Get off at {stop.name}? Your stop is {Route.RiderStop}. This ends the ride.";
            R.hud.ShowDialogue("Get off", line, new List<Choice>
            {
                new Choice("Get off here", () => { R.hud.CloseDialogue(); R.flow.EndRun(stop); }),
                new Choice("Stay on", () => R.hud.CloseDialogue()),
            });
        }
    }
}

using System.Collections.Generic;

namespace HeadsUp
{
    public class EndingResolver
    {
        public static EndingResult Resolve(Ride r, Stop stop)
        {
            var res = new EndingResult();
            var ama = r.ama;
            bool s1 = ama.WillMakeIt && ama.ama.reputation >= 60;   // a full ending needs its owner at Ally (§5.9)

            if (s1)
            {
                res.code = "E2";
                res.title = "Kiln Lane";
                res.text = ama.ExitedAt == "Arts District"
                    ? "From the bus, you watch Ama run up Kiln Lane, two minutes early. She doesn't look back. She doesn't need to."
                    : "You step off, and the bus pulls away with Ama on it, shoes changed, sitting on the edge of her seat. Arts District is two stops on. She'll make it.";
            }
            else
            {
                res.code = "E1";
                res.title = "Heads Down";
                res.text = "You step off. Through the window the bus glows blue, purple and green: everyone's still on their phones. You plug your phone into your friend's charger, and the picnic is nice.";
            }

            if (stop == null) res.note = "You rode all the way to Hilltop. The picnic started without you; they saved you a sandwich.";
            else if (stop.name != Route.RiderStop) res.note = $"You got off at {stop.name}, not {Route.RiderStop}. It's a long walk with a cake.";
            else res.note = "Fairgrounds, 11:48. The cake survived.";

            if (ama.ama.Aboard || ama.ExitedAt != null || ama.ama.Exited)
                res.postcards.Add(("Ama", ama.Postcard()));
            res.reputation = $"Ama: {ama.ama.ReputationLabel}";
            res.observations = r.notebook.known.Count;
            return res;
        }
    }

    public class EndingResult
    {
        public string code, title, text, note, reputation;
        public int observations;
        public readonly List<(string who, string text)> postcards = new List<(string, string)>();
    }
}

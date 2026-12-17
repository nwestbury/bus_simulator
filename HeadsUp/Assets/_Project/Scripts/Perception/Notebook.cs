using System.Collections.Generic;
using UnityEngine;

namespace HeadsUp
{
    public enum NoteKind { Screen, Overheard, Outside, Timetable }

    public class Observation
    {
        public string id, who, text, feeds;
        public NoteKind kind;
        public float seenAt;
        public Observation(string id, NoteKind kind, string who, string text, string feeds)
        { this.id = id; this.kind = kind; this.who = who; this.text = text; this.feeds = feeds; }
    }

    /// <summary>
    /// The Rider's notebook (spec §6): what you have read, overheard and seen, plus battery forecasts
    /// and the Problems that the connections form.
    /// </summary>
    public class Notebook : MonoBehaviour
    {
        // The authored catalog (ids from the character profiles).
        static readonly Dictionary<string, Observation> Catalog = new Dictionary<string, Observation>
        {
            { "AMA-S01", new Observation("AMA-S01", NoteKind.Screen, "Ama (3A)", "She's watching \"10 Interview Tips That Actually Work\".", "She has an interview today.") },
            { "AMA-S03", new Observation("AMA-S03", NoteKind.Screen, "Ama (3A)", "Lock-screen banner, Halberd & Finch: \"We've moved your interview to our Arts District studio at 14 Kiln Lane, at 11:50.\" She never saw it: DND.", "Problem: her interview moved and she doesn't know.") },
            { "AMA-S04", new Observation("AMA-S04", NoteKind.Screen, "Ama (3A)", "Texting her sister: coffee on her blazer. \"blazer is DEAD\".", "Her blazer is stained.") },
            { "AMA-S05", new Observation("AMA-S05", NoteKind.Screen, "Ama (3A)", "The Halberd & Finch email again: interview moved to 14 Kiln Lane, 11:50.", "Problem: her interview moved and she doesn't know.") },
            { "AMA-S06", new Observation("AMA-S06", NoteKind.Screen, "Ama (3A)", "To her sister: \"phone dying lol\".", "Her phone will die soon.") },
            { "AMA-S07", new Observation("AMA-S07", NoteKind.Screen, "Ama (3A)", "To her sister: \"INTERVIEW MOVED. 14 KILN LANE. 11:50\".", "She knows now.") },
            { "AMA-O02", new Observation("AMA-O02", NoteKind.Overheard, "Ama (3A)", "\"I look like I lost a fight with a latte.\"", "Her blazer is stained.") },
            { "AMA-O03", new Observation("AMA-O03", NoteKind.Overheard, "Ama (3A)", "(whispered) \"Commerce Plaza, twelve o'clock. Commerce Plaza.\"", "She's heading to the wrong place.") },
            { "AMA-O04", new Observation("AMA-O04", NoteKind.Outside, "Ama (3A)", "Her printed confirmation: \"Halberd & Finch, Commerce Plaza, 12:00\".", "She's heading to the wrong place.") },
            { "PRI-S01", new Observation("PRI-S01", NoteKind.Screen, "Priya (4B)", "Chatting on Spark with \"S.\": \"good morning, last-page-first criminal\".", "Context") },
            { "PRI-S02", new Observation("PRI-S02", NoteKind.Screen, "Priya (4B)", "To S. on Spark: \"on a bus. a goose just chased a man onto it\".", "Someone on a bus. Which bus?") },
            { "ROUTE-O01", new Observation("ROUTE-O01", NoteKind.Outside, "Route map", "Stop 11, Arts District (11:42): Kiln Lane, galleries.", "Kiln Lane is the Arts District stop.") },
            { "TOM-O01", new Observation("TOM-O01", NoteKind.Overheard, "Tommy", "\"The Kiln? Arts District. Top floor's some design studio.\"", "Kiln Lane is the Arts District stop.") },
        };

        public readonly List<Observation> known = new List<Observation>();
        public readonly List<(float t, string who, string text)> overheard = new List<(float, string, string)>();
        public readonly Dictionary<string, (float t, int pct)> batterySeen = new Dictionary<string, (float, int)>();

        public event System.Action<Observation> Noted;

        Ride R => Ride.I;

        public bool Has(string id) => known.Exists(o => o.id == id);
        public bool HasAny(params string[] ids) { foreach (var id in ids) if (Has(id)) return true; return false; }

        public static Observation Lookup(string id) => Catalog.TryGetValue(id, out var o) ? o : null;

        public bool Note(string id)
        {
            if (Has(id) || !Catalog.TryGetValue(id, out var o)) return false;
            var copy = new Observation(o.id, o.kind, o.who, o.text, o.feeds) { seenAt = R ? R.Now : 0f };
            known.Add(copy);
            Noted?.Invoke(copy);
            return true;
        }

        public void Overheard(string who, string text) => overheard.Add((R ? R.Now : 0f, who, text));

        public void SawBattery(string who, int pct)
        {
            bool first = !batterySeen.ContainsKey(who);
            batterySeen[who] = (R.Now, pct);
            if (first) Noted?.Invoke(new Observation("BAT-" + who, NoteKind.Timetable, who, $"Battery {pct}% at {RideTime.Format(R.Now, false)}.", "Forecast") { seenAt = R.Now });
        }

        /// <summary>Notebook forecast line ("Ama: dies ≈ 11:38") from the last sighting and the app's drain.</summary>
        public string Forecast(string who, float drainPerMinute)
        {
            if (!batterySeen.TryGetValue(who, out var seen) || drainPerMinute <= 0f) return null;
            float dies = seen.t + seen.pct / drainPerMinute * 60f;
            return $"{who}: {seen.pct}% at {RideTime.Format(seen.t, false)}, dies ≈ {RideTime.Format(dies, false)}";
        }

        /// <summary>Problems and Ideas formed from what you know (spec §6, Connections).</summary>
        public List<string> Connections()
        {
            var list = new List<string>();
            var ama = R ? R.ama : null;
            bool moved = HasAny("AMA-S03", "AMA-S05");
            if (moved && ama != null && !ama.Knows)
            {
                list.Add("PROBLEM  Ama's interview moved to 14 Kiln Lane, 11:50, and she doesn't know.");
                if (HasAny("AMA-O03", "AMA-O04")) list.Add("  She's heading to Commerce Plaza for 12:00: the wrong place.");
                if (!ama.PhoneDead) list.Add("  IDEA  Tell her before her phone dies.");
                else list.Add("  IDEA  Her phone is dead: be honest, and give her proof (a charge?).");
                if (HasAny("ROUTE-O01", "TOM-O01")) list.Add("  IDEA  Kiln Lane is the Arts District stop (11:42).");
                else list.Add("  ?  Which stop is Kiln Lane? (the route map, or ask the driver at a stop)");
            }
            if (ama != null && ama.Knows) list.Add("Ama knows about the move" + (ama.StopKnown ? ", and that it's the Arts District stop." : "."));
            if (HasAny("AMA-S04", "AMA-O02")) list.Add("Ama's blazer is coffee-stained. (Someone handy with fabric could help. Not on this bus yet.)");
            return list;
        }
    }
}

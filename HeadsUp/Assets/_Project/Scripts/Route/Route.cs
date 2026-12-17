using System.Collections.Generic;
using UnityEngine;

namespace HeadsUp
{
    [System.Serializable]
    public class Stop
    {
        public string name;
        public float arrive;
        public float depart;
        public string announcement;
        public Stop(string name, float arrive, float depart, string announcement)
        { this.name = name; this.arrive = arrive; this.depart = depart; this.announcement = announcement; }
    }

    /// <summary>Route 12 Crosstown (spec §3.4): stop table, door state and bus speed over time.</summary>
    public class Route : MonoBehaviour
    {
        public const float CruiseSpeed = 10f;   // m/s past the windows
        const float BrakeSeconds = 7f;          // decelerate into / accelerate out of stops

        public readonly List<Stop> stops = new List<Stop>
        {
            new Stop("Harbor Terminal", RideTime.T(11,14), RideTime.T(11,15), "Route Twelve Crosstown to Hilltop. Please hold on, folks. Stand behind the yellow line."),
            new Stop("Fishmarket",      RideTime.T(11,17,30), RideTime.T(11,18),     "Fishmarket."),
            new Stop("Library Square",  RideTime.T(11,20),    RideTime.T(11,20,40),  "Library Square."),
            new Stop("Mill Street",     RideTime.T(11,23,30), RideTime.T(11,24),     "Mill Street."),
            new Stop("University",      RideTime.T(11,26),    RideTime.T(11,26,50),  "University."),
            new Stop("Old Town Hall",   RideTime.T(11,29),    RideTime.T(11,29,40),  "Old Town Hall."),
            new Stop("Central Station", RideTime.T(11,32),    RideTime.T(11,32,50),  "Central Station. Transfer here for Route Thirty to Ferry Pier, Route Five, Route Nine."),
            new Stop("Riverside Park",  RideTime.T(11,35),    RideTime.T(11,35,30),  "Riverside Park."),
            new Stop("Molen Street",    RideTime.T(11,37,30), RideTime.T(11,38),     "Molen Street. Molen Street."),
            new Stop("Greenway Vets",   RideTime.T(11,40),    RideTime.T(11,40,40),  "Greenway Vets."),
            new Stop("Arts District",   RideTime.T(11,42,30), RideTime.T(11,43),     "Arts District. Kiln Lane, galleries."),
            new Stop("Commerce Plaza",  RideTime.T(11,45),    RideTime.T(11,45,30),  "Commerce Plaza."),
            new Stop("Fairgrounds",     RideTime.T(11,48),    RideTime.T(11,48,50),  "Fairgrounds. Spring Fair. Mind the step, folks. Mind the step."),
            new Stop("City Hall Annex", RideTime.T(11,51),    RideTime.T(11,51,30),  "City Hall Annex."),
            new Stop("Hillcrest",       RideTime.T(11,54),    RideTime.T(11,54,30),  "Hillcrest."),
            new Stop("Hilltop",         RideTime.T(11,58),    RideTime.T(12,30),     "End of the line, folks."),
        };

        public const string RiderStop = "Fairgrounds";
        public static readonly float HardBrake = RideTime.T(11, 22, 10);

        /// <summary>The stop whose doors are open now, or null while moving.</summary>
        public Stop DoorsOpenAt(float t)
        {
            foreach (var s in stops)
                if (t >= s.arrive + 2f && t < s.depart - 1f) return s;
            return null;
        }

        public bool AtTerminus(float t) => t >= stops[stops.Count - 1].arrive;

        public Stop NextStop(float t)
        {
            foreach (var s in stops)
                if (t < s.depart) return s;
            return stops[stops.Count - 1];
        }

        public Stop CurrentOrPrevious(float t)
        {
            Stop last = stops[0];
            foreach (var s in stops) { if (s.arrive <= t) last = s; }
            return last;
        }

        public int IndexOf(string stopName) => stops.FindIndex(s => s.name == stopName);

        /// <summary>Bus speed in m/s at time t: zero at stops, easing in and out.</summary>
        public float SpeedAt(float t)
        {
            float speed = CruiseSpeed;
            foreach (var s in stops)
            {
                if (t >= s.arrive && t < s.depart) return 0f;
                float toArrive = s.arrive - t;
                if (toArrive > 0 && toArrive < BrakeSeconds) speed = Mathf.Min(speed, CruiseSpeed * Ease(toArrive / BrakeSeconds));
                float sinceDepart = t - s.depart;
                if (sinceDepart >= 0 && sinceDepart < BrakeSeconds) speed = Mathf.Min(speed, CruiseSpeed * Ease(sinceDepart / BrakeSeconds));
            }
            // The hard brake (a van cuts in): a sharp dip.
            float b = t - HardBrake;
            if (b >= 0 && b < 4f) speed *= Mathf.Lerp(0.15f, 1f, b / 4f);
            return speed;
        }

        static float Ease(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }
    }
}

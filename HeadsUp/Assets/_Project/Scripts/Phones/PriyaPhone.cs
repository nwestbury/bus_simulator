namespace HeadsUp
{
    /// <summary>
    /// Priya Shah's phone (characters/11_priya_shah.md §6), the M0 second phone: a Spark chat with "S.".
    /// Flavor only in M0 (S5 comes later), but it is a real, readable, deterministic screen.
    /// </summary>
    public class PriyaPhone : PhoneScript
    {
        public override string Owner => "Priya";
        public override int BatteryStart => 48;
        public override float BatteryStartTime => RideTime.T(11, 20);

        public override void Evaluate(float t, PhoneState s)
        {
            float T(int h, int m, int sec = 0) => RideTime.T(h, m, sec);
            if (t < T(11, 21)) { s.app = App.Lock; s.header = "Lock"; return; }

            s.app = App.Spark;
            s.header = "S.";
            s.Bubble("good morning, last-page-first criminal", false);
            if (t >= T(11, 21, 30)) s.Bubble("morning. I read the last page of your bio first too", true);
            if (t >= T(11, 25)) s.Bubble("what are you up to today?", true);
            if (t >= T(11, 27, 10)) s.Bubble("on a bus. heading to Hillcrest. you?", false);
            if (t >= T(11, 27, 20)) s.Bubble("on a bus. a goose just chased a man onto it", true);
            if (t >= T(11, 28, 30)) s.Bubble("no way, me too", false);
            if (t >= T(11, 28, 40)) s.Bubble("must be a goose kind of day", true);
            // Keep the last few bubbles: the screen scrolls as she reads.
            while (s.lines.Count > 5) s.lines.RemoveAt(0);
            s.observationId = t >= T(11, 27, 20) ? "PRI-S02" : "PRI-S01";
        }
    }
}

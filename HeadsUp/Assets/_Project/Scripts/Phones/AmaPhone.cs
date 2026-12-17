using UnityEngine;

namespace HeadsUp
{
    /// <summary>
    /// Ama Boateng's phone timeline (characters/07_ama_boateng.md §5–6).
    /// The key beat: 11:24:20–11:24:26 a silent recruiter banner on her lock screen (AMA-S03).
    /// </summary>
    public class AmaPhone : PhoneScript, IAuthoredBattery
    {
        public override string Owner => "Ama";
        public override int BatteryStart => 23;
        public override float BatteryStartTime => RideTime.T(11, 20);

        static readonly float Death = RideTime.T(11, 38, 10);

        public const string BannerTitle = "Halberd & Finch · Mail";
        public const string BannerBody = "Change of plans for today! Hi Ama, the main office has lost power. We've moved your interview to our Arts District studio at 14 Kiln Lane, at 11:50…";

        // Video, earbuds, 60% brightness: a steady drain that reaches 0% at 11:38:10 (profile §5.5).
        public bool AuthoredBattery(float t, out float percent)
        {
            float start = BatteryStartTime;
            percent = t <= start ? BatteryStart : Mathf.Max(0f, BatteryStart * (1f - (t - start) / (Death - start)));
            return true;
        }

        public override float DrainPerMinute(App app) => app switch
        {
            App.Video => 1.27f,
            App.Lock => 0.05f,
            App.Dead => 0f,
            _ => 0.4f,
        };

        public override void Evaluate(float t, PhoneState s)
        {
            s.dnd = true;
            var story = Ride.I ? Ride.I.ama : null;

            // Branch: she has read the email (told, warned, or charged and checked).
            if (story != null && story.CheckedMailAt >= 0f && t >= story.CheckedMailAt)
            {
                if (t < story.CheckedMailAt + 45f) { Email(s); return; }
                s.app = App.Messages;
                s.header = "Efua";
                s.Bubble("GO GET IT AMZ!!", false);
                s.Bubble("INTERVIEW MOVED. 14 KILN LANE. 11:50", true);
                s.Bubble("wait WHAT", false);
                s.Bubble("someone on the bus told me. long story", true);
                s.Bubble("GO GO GO", false);
                s.observationId = "AMA-S07";
                return;
            }

            float T(int h, int m, int sec = 0) => RideTime.T(h, m, sec);
            // Warned about the battery: she stopped the video and locked the phone to save it.
            if (story != null && story.WarnedAt >= 0f && t >= story.WarnedAt) { Lock(s); return; }

            if (t < T(11, 20, 20)) { Lock(s); return; }

            if (t < T(11, 24, 20))
            {
                Video(s, "10 Interview Tips That Actually Work", "AMA-S01");
                if (RideTime.Between(t, Route.HardBrake, Route.HardBrake + 1.2f)) s.dark = true;
                return;
            }
            if (t < T(11, 24, 26))
            {
                Lock(s);
                s.bannerTitle = BannerTitle;
                s.bannerBody = BannerBody;
                s.observationId = "AMA-S03";
                return;
            }
            if (t < T(11, 24, 27)) { s.app = App.Lock; s.dark = true; return; }     // unlock flash
            if (t < T(11, 26)) { Video(s, "10 Interview Tips That Actually Work", "AMA-S01"); return; }
            if (t < T(11, 27)) { Video(s, "How to Answer 'What's Your Biggest Weakness'", null); return; }
            if (t < T(11, 28, 30))
            {
                s.app = App.Messages;
                s.header = "Efua";
                s.Bubble("GO GET IT AMZ!!", false);
                s.Bubble("omg I spilled coffee on my blazer I look like I lost a fight with a latte", true);
                if (t >= T(11, 28)) { s.Bubble("blouse ok??", false); s.Bubble("blouse is fine. blazer is DEAD", true); }
                s.observationId = "AMA-S04";
                return;
            }
            if (t < T(11, 29, 40)) { Video(s, "How to Answer 'What's Your Biggest Weakness'", null); return; }
            if (t < T(11, 29, 42))
            {
                s.app = App.NotificationCenter;
                s.header = "Notifications";
                s.bannerTitle = BannerTitle;
                s.bannerBody = BannerBody;
                s.observationId = "AMA-S05";
                return;
            }
            if (t < T(11, 31)) { Video(s, "How to Answer 'What's Your Biggest Weakness'", null); return; }
            if (t < T(11, 31, 3)) { s.app = App.Video; s.dark = true; return; }    // Rain Sounds starts on black
            if (t >= T(11, 34, 20) && t < T(11, 34, 50))
            {
                s.app = App.Messages;
                s.header = "Efua";
                s.Bubble("you don't need the blazer, you need the CONFIDENCE", false);
                s.Bubble("phone dying lol", true);
                s.observationId = "AMA-S06";
                return;
            }
            Video(s, "Calming Rain Sounds · 10 Hours", null);
        }

        static void Lock(PhoneState s)
        {
            s.app = App.Lock;
            s.header = "Lock";
        }

        static void Video(PhoneState s, string title, string obs)
        {
            s.app = App.Video;
            s.header = "Video";
            s.Line(title, bold: true);
            s.Line("2:14 / 8:51");
            if (obs != null) { s.observationId = obs; s.observationSize = TextSize.Big; }
        }

        static void Email(PhoneState s)
        {
            s.app = App.Mail;
            s.header = "Mail";
            s.Line("Halberd & Finch", bold: true);
            s.Line("Change of plans for today");
            s.Line("Hi Ama, the main office has lost power! We've moved your interview to our Arts District studio at 14 Kiln Lane, and moved the time to 11:50 so we can make it work before lunch. Sorry for the shuffle!");
            s.Line("— Priscilla");
            s.observationId = "AMA-S05";
        }
    }
}

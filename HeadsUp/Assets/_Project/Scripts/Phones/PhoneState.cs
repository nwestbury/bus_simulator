using System.Collections.Generic;
using UnityEngine;

namespace HeadsUp
{
    public enum App { Lock, Video, Mail, Messages, Notes, Spark, NotificationCenter, Dead }

    public enum TextSize { Big, Small }

    /// <summary>One line of screen content. Bubbles are message bubbles (mine = right-aligned).</summary>
    public struct ScreenLine
    {
        public string text;
        public bool bubble;
        public bool mine;
        public bool bold;
        public ScreenLine(string text, bool bubble = false, bool mine = false, bool bold = false)
        { this.text = text; this.bubble = bubble; this.mine = mine; this.bold = bold; }
    }

    /// <summary>
    /// What a phone shows at one instant. Produced by a <see cref="PhoneScript"/> from the ride clock,
    /// so the same second always shows the same screen (spec pillar 6: clockwork you can learn).
    /// </summary>
    public class PhoneState
    {
        public App app = App.Lock;
        public string header = "";
        public readonly List<ScreenLine> lines = new List<ScreenLine>();
        public string bannerTitle, bannerBody;      // lock-screen / heads-up banner
        public string popup;                        // battery popup
        public bool dark;                           // a dark frame: reflection risk for peekers (§5.4)
        public bool dnd;
        public float brightness = 1f;               // Low Power dims about 30%
        public string observationId;                // the Screen Observation this screen carries, if any
        public TextSize observationSize = TextSize.Small;
        public string clock = "";
        public int battery;

        public bool Dead => app == App.Dead;

        public PhoneState Line(string text, bool bold = false) { lines.Add(new ScreenLine(text, bold: bold)); return this; }
        public PhoneState Bubble(string text, bool mine) { lines.Add(new ScreenLine(text, true, mine)); return this; }

        public Color GlowColor => app switch
        {
            App.Video => Palette.AppVideo,
            App.Mail => Palette.AppMail,
            App.Messages => Palette.AppMessages,
            App.Notes => Palette.AppNotes,
            App.Spark => Palette.AppSpark,
            App.NotificationCenter => Palette.AppMail,
            App.Lock => bannerTitle != null ? Palette.AppMail : Palette.AppLock,
            _ => Color.black,
        };

        /// <summary>A stable key: the screen texture is only rebuilt when this changes.</summary>
        public string Key()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(app).Append('|').Append(header).Append('|').Append(clock).Append('|').Append(battery)
              .Append('|').Append(bannerTitle).Append('|').Append(popup).Append('|').Append(dark).Append('|').Append(dnd);
            foreach (var l in lines) sb.Append('|').Append(l.text);
            return sb.ToString();
        }
    }

    /// <summary>A deterministic phone timeline. Branches read story flags (the player's interventions).</summary>
    public abstract class PhoneScript : MonoBehaviour
    {
        public abstract string Owner { get; }
        public abstract int BatteryStart { get; }
        public abstract float BatteryStartTime { get; }

        /// <summary>Drain in %/min for the current app (spec §5.5 table), used by <see cref="Phone"/>.</summary>
        public virtual float DrainPerMinute(App app) => app switch
        {
            App.Video => 1.2f,
            App.Lock => 0.05f,
            App.Dead => 0f,
            _ => 0.4f,
        };

        public abstract void Evaluate(float t, PhoneState s);
    }
}

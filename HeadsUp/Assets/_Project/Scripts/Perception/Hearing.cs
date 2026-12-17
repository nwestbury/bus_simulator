using System.Collections.Generic;
using UnityEngine;

namespace HeadsUp
{
    public enum Loudness { Whisper, Normal, Loud, PA }

    /// <summary>
    /// Speech and subtitles within hearing range (spec §5.6): Clear ≤ 1.8 m, Partial up to 4 m (with gaps),
    /// Murmur beyond. Whispers carry 1 m. Tommy's PA reaches the whole bus.
    /// </summary>
    public class Hearing : MonoBehaviour
    {
        public struct Subtitle { public string speaker, text; public float until; public bool partial; }

        public readonly List<Subtitle> active = new List<Subtitle>();
        public event System.Action Changed;

        Ride R => Ride.I;

        /// <summary>Someone speaks at <paramref name="source"/>. Returns true if the Rider heard it clearly.</summary>
        public bool Say(string speaker, string text, Transform source, Loudness loudness, string observationId = null)
        {
            float clear, partial;
            switch (loudness)
            {
                case Loudness.Whisper: clear = 1.0f; partial = 1.6f; break;
                case Loudness.Loud: clear = 4f; partial = 8f; break;
                case Loudness.PA: clear = 100f; partial = 100f; break;
                default: clear = 1.8f; partial = 4f; break;
            }
            // The speaker's mouth moves whether or not the Rider can hear it.
            var fig = source ? source.GetComponentInParent<Figure>() : null;
            if (fig && fig.face) fig.face.Talk(Mathf.Clamp(text.Length * 0.055f, 0.6f, 5f));

            float d = source && R.rider ? Vector3.Distance(R.rider.HeadPosition, source.position) : 0f;
            if (d > partial) return false;

            bool isClear = d <= clear;
            string shown = isClear ? text : WithGaps(text, Mathf.InverseLerp(clear, partial, d));
            active.Add(new Subtitle { speaker = speaker, text = shown, partial = !isClear, until = Time.unscaledTime + 2.5f + text.Length * 0.045f });
            if (active.Count > 3) active.RemoveAt(0);
            Changed?.Invoke();

            if (isClear)
            {
                R.notebook.Overheard(speaker, text);
                if (observationId != null) R.notebook.Note(observationId);
            }
            return isClear;
        }

        void Update()
        {
            int before = active.Count;
            active.RemoveAll(s => Time.unscaledTime > s.until);
            if (active.Count != before) Changed?.Invoke();
        }

        /// <summary>Partial hearing: drop a share of the words, deterministically.</summary>
        static string WithGaps(string text, float amount)
        {
            var words = text.Split(' ');
            int drop = Mathf.Clamp(Mathf.RoundToInt(words.Length * Mathf.Lerp(0.3f, 0.7f, amount)), 1, words.Length);
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < words.Length; i++)
            {
                bool gap = ((i * 7 + words.Length) % words.Length) < drop && words.Length > 1;
                sb.Append(gap ? "…" : words[i]);
                if (i < words.Length - 1) sb.Append(' ');
            }
            return sb.ToString();
        }
    }
}

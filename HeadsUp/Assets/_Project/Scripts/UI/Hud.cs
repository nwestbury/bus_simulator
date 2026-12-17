using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace HeadsUp
{
    /// <summary>
    /// The screen-space UI (UI Toolkit): the bus LED (clock, next stop), your goal, prompts, the first-person
    /// read meter, subtitles, "noted" toasts, dialogue choices, the notebook (Tab, pauses), and the title and
    /// end cards. Built in code from Hud.uss classes.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class Hud : MonoBehaviour
    {
        public StyleSheet styles;

        public bool Modal => dialogueOpen || notebookOpen;
        public bool DialogueOpen => dialogueOpen;
        public bool NotebookOpen => notebookOpen;

        VisualElement root, led, goal, crosshair, meter, meterFill, dwellFill, subtitles, toasts, dialogue, choices, notebook, title, end, help, charge, chargeFill;
        Label ledClock, ledStop, ledSpeed, goalLabel, prompt, meterLabel, dialogueSpeaker, dialogueLine, nbBody, endTitle, endText, endNote, endCards, endStats, chargeLabel;
        bool dialogueOpen, notebookOpen;
        readonly List<Choice> current = new List<Choice>();
        int nbPage;
        static readonly string[] Pages = { "Connections", "Seen", "Heard", "Batteries" };

        Ride R => Ride.I;

        void OnEnable()
        {
            var doc = GetComponent<UIDocument>();
            root = doc.rootVisualElement;
            root.Clear();
            if (styles) root.styleSheets.Add(styles);
            root.AddToClassList("hud");
            root.pickingMode = PickingMode.Ignore;
            Build();
        }

        void Start()
        {
            R.flow.StateChanged += OnState;
            R.notebook.Noted += OnNoted;
            R.hearing.Changed += RefreshSubtitles;
            OnState(R.flow.State);
        }

        void OnDestroy()
        {
            if (R == null) return;
            if (R.flow) R.flow.StateChanged -= OnState;
            if (R.notebook) R.notebook.Noted -= OnNoted;
            if (R.hearing) R.hearing.Changed -= RefreshSubtitles;
        }

        static T Add<T>(VisualElement parent, T e, params string[] classes) where T : VisualElement
        {
            foreach (var c in classes) e.AddToClassList(c);
            parent.Add(e);
            return e;
        }

        static VisualElement Box(VisualElement parent, params string[] classes) => Add(parent, new VisualElement { pickingMode = PickingMode.Ignore }, classes);
        static Label Text(VisualElement parent, string text, params string[] classes) => Add(parent, new Label(text) { pickingMode = PickingMode.Ignore }, classes);

        void Build()
        {
            // The bus LED sign: clock and next stop.
            led = Box(root, "led");
            ledClock = Text(led, "11:15:00", "led-clock");
            ledStop = Text(led, "", "led-stop");
            ledSpeed = Text(led, "", "led-speed");

            goal = Box(root, "goal");
            Text(goal, "YOUR STOP", "goal-kicker");
            goalLabel = Text(goal, $"{Route.RiderStop} · 11:48", "goal-label");

            crosshair = Box(root, "crosshair");
            meter = Box(root, "meter");
            var track = Box(meter, "meter-track");
            meterFill = Box(track, "meter-fill");
            var dtrack = Box(meter, "dwell-track");
            dwellFill = Box(dtrack, "dwell-fill");
            meterLabel = Text(meter, "", "meter-label");

            charge = Box(root, "charge");
            chargeLabel = Text(charge, "Charging Ama's phone… hold still", "charge-label");
            var ctrack = Box(charge, "meter-track");
            chargeFill = Box(ctrack, "charge-fill");

            toasts = Box(root, "toasts");
            subtitles = Box(root, "subtitles");
            prompt = Text(root, "", "prompt");

            help = Box(root, "help");
            Text(help, "WASD walk · C sit/stand · F first person (look only) · RMB focus · E talk · Tab notebook · Q/E turn view · wheel zoom · O attention · [ ] speed", "help-label");

            dialogue = Box(root, "dialogue");
            dialogueSpeaker = Text(dialogue, "", "dialogue-speaker");
            dialogueLine = Text(dialogue, "", "dialogue-line");
            choices = Box(dialogue, "choices");

            notebook = Box(root, "notebook");
            var nbHead = Box(notebook, "nb-head");
            Text(nbHead, "Notebook", "nb-title");
            Text(nbHead, "Tab close · ← → pages · the ride is paused", "nb-hint");
            nbBody = Text(notebook, "", "nb-body");

            title = Box(root, "card");
            Text(title, "HEADS UP", "card-title");
            Text(title, "Route 12 Crosstown · Harbor Terminal → Hilltop · 11:15", "card-sub");
            Text(title, "Your phone died at the stop. You're carrying a cake to a picnic at the Fairgrounds (11:48).\nEveryone else is on their phone. Read the glow. Peek, if you must. Then look up and talk.", "card-body");
            Text(title, "[Enter] Ride", "card-cta");

            end = Box(root, "card");
            endTitle = Text(end, "", "card-title");
            endText = Text(end, "", "card-body");
            endNote = Text(end, "", "card-note");
            endCards = Text(end, "", "card-postcard");
            endStats = Text(end, "", "card-note");
            Text(end, "[R] Ride again", "card-cta");
        }

        // ---------------------------------------------------------------- state

        void OnState(RunState s)
        {
            Show(title, s == RunState.Ready);
            Show(end, s == RunState.Ended);
            bool running = s == RunState.Running;
            Show(led, running); Show(goal, running); Show(help, running);
            if (!running) { CloseDialogue(); SetNotebook(false); }
            if (s == RunState.Ended) FillEnd(R.flow.Ending);
        }

        void FillEnd(EndingResult e)
        {
            if (e == null) return;
            endTitle.text = $"{e.code} · {e.title}";
            endText.text = e.text;
            endNote.text = e.note;
            var sb = new System.Text.StringBuilder();
            foreach (var (who, text) in e.postcards) sb.Append("POSTCARD · ").Append(who).Append('\n').Append(text).Append('\n');
            endCards.text = sb.ToString().TrimEnd();
            endStats.text = $"{e.reputation} · {e.observations} notebook entries";
        }

        static void Show(VisualElement e, bool on) => e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;

        void Update()
        {
            if (R == null) return;
            var kb = Keyboard.current;
            bool running = R.flow.State == RunState.Running;

            if (running)
            {
                float t = R.Now;
                ledClock.text = R.clock.Display;
                var open = R.route.DoorsOpenAt(t);
                ledStop.text = open != null ? open.name.ToUpperInvariant() : "NEXT: " + R.route.NextStop(t).name.ToUpperInvariant();
                ledSpeed.text = R.clock.Speed > 1f ? $"×{R.clock.Speed:0}" : "";
                bool missed = R.route.IndexOf(R.route.CurrentOrPrevious(t).name) > R.route.IndexOf(Route.RiderStop);
                goalLabel.text = missed ? $"{Route.RiderStop} · missed" : $"{Route.RiderStop} · 11:48";
            }

            // Prompt and read meter.
            string p = running && !Modal ? R.interactor.Prompt : null;
            prompt.text = p ?? "";
            Show(prompt, !string.IsNullOrEmpty(p));

            bool fp = running && R.view.IsFirstPerson && !Modal;
            Show(crosshair, fp);
            var peek = R.peek;
            bool reading = fp && peek.Target != null;
            Show(meter, reading);
            if (reading)
            {
                meterFill.style.width = Length.Percent(peek.Score * 100f);
                meterFill.EnableInClassList("good", peek.Score >= peek.readThresholdBig);
                dwellFill.style.width = Length.Percent(peek.Dwell01 * 100f);
                meterLabel.text = peek.Target.label + (peek.Status != null ? " · " + peek.Status : "");
            }

            float ck = 0f;
            bool charging = running && R.ama.Charging01(out ck);
            Show(charge, charging);
            if (charging) chargeFill.style.width = Length.Percent(Mathf.Clamp01(ck) * 100f);

            if (kb == null) return;
            if (running && kb.tabKey.wasPressedThisFrame) SetNotebook(!notebookOpen);
            if (notebookOpen)
            {
                if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) { nbPage = (nbPage + 1) % Pages.Length; RefreshNotebook(); }
                if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) { nbPage = (nbPage + Pages.Length - 1) % Pages.Length; RefreshNotebook(); }
                if (kb.escapeKey.wasPressedThisFrame) SetNotebook(false);
            }
            else if (dialogueOpen)
            {
                for (int i = 0; i < current.Count && i < 9; i++)
                    if (kb[Key.Digit1 + i].wasPressedThisFrame) { Pick(i); break; }
                if (dialogueOpen && kb.escapeKey.wasPressedThisFrame) CloseDialogue();
            }
        }

        // ---------------------------------------------------------------- dialogue

        public void ShowDialogue(string speaker, string line, List<Choice> options)
        {
            dialogueOpen = true;
            R.rider.Frozen = true;
            Show(dialogue, true);
            dialogueSpeaker.text = speaker;
            dialogueLine.text = line;
            choices.Clear();
            current.Clear();
            current.AddRange(options);
            for (int i = 0; i < options.Count; i++)
            {
                int idx = i;
                var b = new Button(() => Pick(idx)) { text = $"{i + 1}   {options[i].label}" };
                b.AddToClassList("choice");
                choices.Add(b);
            }
        }

        void Pick(int i)
        {
            if (i < 0 || i >= current.Count) return;
            var c = current[i];
            c.pick?.Invoke();
        }

        public void CloseDialogue()
        {
            dialogueOpen = false;
            if (R && R.rider) R.rider.Frozen = notebookOpen;
            if (dialogue != null) Show(dialogue, false);
            current.Clear();
        }

        // ---------------------------------------------------------------- notebook

        void SetNotebook(bool open)
        {
            notebookOpen = open;
            if (notebook != null) Show(notebook, open);
            if (R && R.clock) R.clock.SetPaused(open);
            if (R && R.rider) R.rider.Frozen = open || dialogueOpen;
            if (open) RefreshNotebook();
        }

        void RefreshNotebook()
        {
            var nb = R.notebook;
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Pages.Length; i++) sb.Append(i == nbPage ? $"[{Pages[i].ToUpperInvariant()}]" : Pages[i]).Append("    ");
            sb.Append("\n\n");
            switch (nbPage)
            {
                case 0:
                    var con = nb.Connections();
                    if (con.Count == 0) sb.Append("Nothing connects yet. Watch the glows; peek; listen.");
                    foreach (var c in con) sb.Append(c).Append('\n');
                    break;
                case 1:
                    if (nb.known.Count == 0) sb.Append("Nothing yet. In first person, hold RMB to focus on a screen until it's sharp.");
                    foreach (var o in nb.known) sb.Append(RideTime.Format(o.seenAt, false)).Append("  ").Append(o.who).Append(": ").Append(o.text).Append('\n');
                    break;
                case 2:
                    if (nb.overheard.Count == 0) sb.Append("Nothing overheard yet. Stand close: speech is clear within about 2 m.");
                    int start = Mathf.Max(0, nb.overheard.Count - 14);
                    for (int i = start; i < nb.overheard.Count; i++)
                    {
                        var (t, who, text) = nb.overheard[i];
                        sb.Append(RideTime.Format(t, false)).Append("  ").Append(who).Append(": \"").Append(text).Append("\"\n");
                    }
                    break;
                case 3:
                    if (nb.batterySeen.Count == 0) sb.Append("Read someone's status bar to see their battery.");
                    foreach (var kv in nb.batterySeen)
                    {
                        float drain = kv.Key == "Ama" ? 1.3f : 0.4f;
                        sb.Append(nb.Forecast(kv.Key, drain)).Append('\n');
                    }
                    break;
            }
            nbBody.text = sb.ToString();
        }

        // ---------------------------------------------------------------- toasts and subtitles

        void OnNoted(Observation o)
        {
            var t = Box(toasts, "toast");
            Text(t, o.kind == NoteKind.Timetable ? "BATTERY" : "NOTED", "toast-kicker");
            Text(t, o.text, "toast-text");
            t.schedule.Execute(() => t.AddToClassList("toast-out")).StartingIn(3800);
            t.schedule.Execute(() => t.RemoveFromHierarchy()).StartingIn(4400);
            while (toasts.childCount > 3) toasts.RemoveAt(0);
        }

        void RefreshSubtitles()
        {
            subtitles.Clear();
            foreach (var s in R.hearing.active)
            {
                var line = Box(subtitles, "subtitle");
                if (s.partial) line.AddToClassList("partial");
                Text(line, s.speaker, "subtitle-speaker");
                Text(line, s.text, "subtitle-text");
            }
        }
    }
}

# HEADS UP — Game Design Specification

> Working title. Status: **Draft v0.4** (2026-12-15). It replaces v0.3. **v0.4 changes:** Marcus is now a homeless man asleep on the rear bench all ride.
> **[DECIDED]** marks your choices. **[PROPOSAL]** marks my ideas, which you can accept, change, or cut.
> Open questions are in §20.

---

## 0. Decisions So Far

| Topic | Decision |
|---|---|
| Player | **An unnamed passenger, a blank slate.** No backstory. Fixed look: **navy coat, hat, bag.** You never drive. **[DECIDED]** |
| Opening | **You wait at the stop; the bus arrives; your phone dies; you board and choose a seat.** **[DECIDED]** |
| Reputation | **Per person**: each passenger has their own trust level with you. **[DECIDED]** |
| Time of day | **Daytime**: a sunny Saturday late morning. **[DECIDED]** |
| Story type | **Everyone's small problems**, and they start **mundane**: nothing seems wrong at first. **[DECIDED]** |
| The cast at the start | **Almost everyone is distracted, and most are on their phones.** **[DECIDED]** |
| Core mechanic | **What's on people's phones** is the main source of information and a big part of play. **[DECIDED]** |
| Batteries | **Every phone's battery level is visible and drains through the ride. There are no charging ports on the bus.** Batteries only ever go down. **[DECIDED]** |
| Structure | **One ride per playthrough** in real time, with no loop. **[DECIDED]** |
| Endings | **A few different endings**, plus epilogue postcards. **[DECIDED]** |
| Walking | **Third-person isometric view only.** **[DECIDED]** |
| Looking | **First-person, look-only** (plus talking and handing things over). **[DECIDED]** |
| Art | **Bright low-poly diorama.** **[DECIDED]** |
| Setting | **Entirely inside one city bus.** **[DECIDED]** |
| Cast (v0.4) | **Marcus Reyes is a homeless man asleep at R5 who never wakes.** **[DECIDED]** |
| Stories per ride (v0.4) | **Roughly one.** There's no cap, but a story's full ending needs its owner at **Ally**, and getting there takes so much time that a ride fits about one. Small helps for everyone else are still possible. **[DECIDED]** |
| Endings (v0.4) | **Decided by whose story you completed**, then by where you got off. **[DECIDED]** |
| Achievements (v0.4) | **One per ending**, shown as **???** until you've found it. **[DECIDED]** |
| Engine / platform | Unity 6 LTS, URP; PC (Windows/Linux/Steam Deck). **[PROPOSAL]** |

---

## 1. High Concept

**One-liner:** *Your phone dies on the bus. For the first time in years, you look up.*

**Pitch:** *Heads Up* is a cozy observation game set on one city bus on an ordinary Saturday. You're waiting at the bus stop when your phone dies, just as the Route 12 pulls in. You climb aboard. Everyone else is staring at theirs: scrolling, texting, gaming, watching videos. One man is asleep on the back bench. Nothing is wrong. It's just a bus.

But you can see their screens, and every screen is a small window into someone's day. A recruiter's email that nobody opened. A dead phone in the pocket of a sleeping man nobody looks at. A map whose blue dot is going the wrong way. Two strangers on a dating app chatting with each other from six seats apart, neither knowing the other is on this bus. Problems that start as nothing turn into something as the battery drops, the notification lands, the stop passes.

You can't fix anyone's day by looking at your own phone. You have to look at theirs, then look **up**, and say something to a stranger.

### 1.1 Design Pillars

1. **The bus is the whole world.** Everything happens inside one bus. The city goes past the windows.
2. **Mundane first.** The first ten minutes are deliberately uneventful: heads down, nothing wrong. Problems grow out of normal life (batteries, missed notifications, wrong turns, small annoyances) and only build stakes over time.
3. **Every screen is a story.** Phones are the game's main clue system. Reading them takes positioning, timing, angle, and nerve.
4. **Looking is cheap, talking is brave.** Peeking at a screen is easy. Turning what you saw into a conversation with a stranger is the real challenge, and the real reward.
5. **The bus doesn't wait.** Real time, fixed schedule, deadlines at stops. You can't do everything in one ride.
6. **Clockwork you can learn.** It's deterministic: the same notification arrives at the same second every playthrough.
7. **Heads up is the goal.** Success is measured less by "quests completed" than by how many people on the bus end the ride **looking up and talking**.

### 1.2 Tone

Gentle, observational, funny. The game isn't anti-phone. Phones are where people's lives are, and that's why they matter. It's about the moment you notice the person *holding* one.

---

## 2. The Two Views **[DECIDED, details PROPOSAL]**

### 2.1 Isometric View (walking & overview)

- Orthographic dollhouse cutaway of the whole bus, about 30° pitch, rotatable in 90° steps.
- **The only view you can move in.** Click to move or use the stick; click seats, poles, or straps.
- **Phone glow:** from above, every active phone shows as a **colored glow** on its owner's face and hands. The color reflects the kind of app (see §5.2), so the isometric view is a **heat map of distraction**: you can see at a glance who's gaming, texting, or watching.
- **Heads up / heads down** is readable from silhouettes: bowed heads versus raised heads. A small **attention icon** shows above each NPC in an optional overlay.
- Speech bubbles for talking; subtitles only within hearing range (§5.6).
- **Can't do:** read screens, see faces, talk, give things.

### 2.2 First-Person View (looking, peeking, talking)

- Toggle `F` / `Y`. A 0.5 s blend from isometric into the Rider's eyes.
- **No movement.** Look around from your seat or standing spot; sit or stand in place.
- **Focus** (hold RMB / LT) to zoom. This is how you **read phone screens** (§5.3), signs, and small details.
- **Talk / Give / Show / Introduce / Tap shoulder** to the person you're facing within reach.
- **Cost:** tunnel vision, and peeking can get you caught (§5.4).

### 2.3 The core rhythm

> From isometric you notice Ama in 3A with a **purple glow** (video), head down, earbuds in. At 11:24 the glow goes **white**: a notification lights up her lock screen while she reaches for her water. You walk to 4B behind her, switch to first-person, and Focus over her shoulder. There's a recruiter's email banner: *"Change of plans! Interview now 11:50 at our Arts District studio…"* Then the screen locks. She never saw it; she's back on her video. Her phone says 11%. Now you know something she doesn't. How do you tell a stranger you read their notifications?

---

## 3. Setting

### 3.1 The City: Marlow Bay **[PROPOSAL]**

A friendly harbor city in late May, with a Spring Fair at the Fairgrounds today. The transit agency is Marlow Bay Transit (MBT).

### 3.2 The Day

**Saturday, late May, 11:15 AM.** Sunny. A short rain shower 11:36–11:39, then a rainbow at 11:40.

### 3.3 The Bus: MBT #412, Route 12 Crosstown

A 40-ft low-floor city bus, cheerful and worn.

| Zone | Contents | Notes |
|---|---|---|
| Driver's area | Wheel, dash, fare box, radio, convex mirror, die-cast taxi (#2214), Code of Conduct card, **lost-property box**, Tommy's lunch bag | Tommy talks only at stops (rules). |
| Front door | Validator, ramp | **Getting off ends the game.** |
| Priority section | P1–P6 side-facing seats (P5–P6 fold for strollers) | |
| Mid section | Rows 1–4 | Rows 3–4 over the wheel. |
| Rear door | Push-bar exit | Also ends the game. |
| Rear section | Rows 6–9 | |
| Rear bench | R1–R5 | |
| **Charging** | **None.** No USB ports, no outlets. **[DECIDED]** The only spare power on the bus is the Rider's power bank (§8.12). | Batteries only go down (§5.5). |
| **Free Wi-Fi** | "MBT_FREE_WIFI" | Drops out between Old Town Hall and Central Station (11:29–11:33, the stone overpass), which matters for anyone streaming or uploading (§7). |
| Ceiling and walls | Stop cord, ad cards, route map above the rear door, leaflet holder with pocket route maps | |

**Seat map** (curb side = A, right; street side = B, left). In each pair, **the lower number is the window seat** (3A window, 4A aisle):
```
FRONT
[DRIVER: Tommy]         [FRONT DOOR]
P1 P2 P3 (B side)        P4 P5 P6 (A side; P5–P6 fold)
Row1:  1B  2B  | aisle |  1A  2A
Row2:  3B  4B  |       |  3A  4A
Row3:  5B  6B  |       |  5A  6A   (over wheel)
Row4:  7B  8B  |       |  7A  8A
                         [REAR DOOR, A side]
Row5:  9B 10B  |       |  ----     (door well)
Row6: 11B 12B  |       | 11A 12A
Row7: 13B 14B  |       | 13A 14A
Row8: 15B 16B  |       | 15A 16A
Row9: 17B 18B  |       | 17A 18A
[ R1  R2  R3  R4  R5 ]
REAR
(No charging ports anywhere.)
```

### 3.4 The Route: 12 Crosstown

Harbor Terminal → Hilltop. 16 stops, 43 minutes, 1:1 real time. **[See §20 Q3 on length.]**

| # | Stop | Arrive | Depart | Boards | Exits |
|---|---|---|---|---|---|
| 1 | Harbor Terminal | 11:14:00 | **11:15:00** | Walter, Ruth + Biscuit, then **the Rider** (the opening, §4.5). **Marcus is already aboard, asleep at R5** | — |
| 2 | Fishmarket | 11:17:30 | 11:18:00 | — | — |
| 3 | Library Square | 11:20:00 | 11:20:40 | Ama, Priya | — |
| — | *Hard brake* | 11:22:10 | — | — | — |
| 4 | Mill Street | 11:23:30 | 11:24:00 | Lena, Zoe | — |
| 5 | University | 11:26:00 | 11:26:50 | Kenji, Sam | — |
| 6 | Old Town Hall | 11:29:00 | 11:29:40 | Hugo & Inès | — |
| — | *Overpass (Wi-Fi drops, cobblestones)* | 11:29:50–11:33:00 | — | — | — |
| 7 | Central Station | 11:32:00 | 11:32:50 | Okafor | *(tourists should transfer here)* |
| 8 | Riverside Park | 11:35:00 | 11:35:30 | — | — |
| 9 | Molen Street | 11:37:30 | 11:38:00 | — | *(Walter, if he knows)* |
| 10 | Greenway Vets | 11:40:00 | 11:40:40 | — | Ruth + Biscuit |
| 11 | Arts District | 11:42:30 | 11:43:00 | — | Lena *(and Ama, if she knows about the change)* |
| 12 | Commerce Plaza | 11:45:00 | 11:45:30 | — | *(Ama, if she doesn't)* |
| 13 | **Fairgrounds** | **11:48:00** | **11:48:50** | — | Zoe, **(the Rider's stop)** |
| 14 | City Hall Annex | 11:51:00 | 11:51:30 | — | Kenji, Okafor |
| 15 | Hillcrest | 11:54:00 | 11:54:30 | — | Priya, Sam |
| 16 | Hilltop (terminus) | 11:58:00 | — | — | everyone left (**except Marcus**: Tommy wakes him after the next loop) |

---

## 4. Ride Structure

### 4.1 One Ride, Four Phases

The ride has a deliberate **escalation curve**: mundane, then mildly off, then urgent.

| Phase | Time | Feel | What happens |
|---|---|---|---|
| **1. Heads Down** | 11:13–11:22 | Quiet, ordinary, a little boring on purpose | Your phone dies at the stop (11:14); you board and pick a seat. Everyone's on their phone. Nothing's wrong. You learn to peek at screens, read glows, and move around. **Only Walter is looking up**, and he keeps trying to get someone's attention. |
| **2. Small Things** | 11:22–11:33 | Little things go slightly wrong | Notifications land unseen. Batteries drop. Hugo's phone dies. Wi-Fi cuts out. The dog gets loose. Mild annoyances, but the seeds of every problem are planted. |
| **3. Everything at Once** | 11:33–11:48 | Deadlines converge | Stops arrive. People need to know things *now*. Phones die at bad moments. Your own stop approaches. |
| **4. Last Stops** | 11:48–11:58 | Quiet resolution, or loose ends | Only if you stay on past your stop. |

### 4.2 Heads-Up Moments (shared events)

A few events make **everyone** look up from their phones at once for a few seconds. These are **windows of opportunity**: people are briefly approachable, and phones are left **face up and unattended** on laps.
- **11:22:10** Hard brake (a van cuts in). About 4 s.
- **11:26:00** A goose chases Sam onto the bus at University and tries to follow him up the step. Tommy: "Card, please. …Not you." About 5 s.
- **11:30:40** Biscuit escapes. About 15 s, plus laughter.
- **11:36:00** Sudden rain hammers the roof. About 3 s.
- **11:40:10** A rainbow over the river. Half the bus takes a photo, so it's heads up *with* phones up.
- **11:46:30** A fair parade float passes with a giant inflatable duck. About 6 s. Traffic stops 100 m short of Fairgrounds.

**Scheduled event, every ride (11:46:40):** stuck behind the parade, **Zoe walks to the front and asks Tommy to let her out early. He says no** ("Section eleven. Doors open at designated stops."). It shows the player that nobody gets off between stops. See the [Tommy profile](characters/01_tommy.md) §7.1.

### 4.3 Replays & Saving

- One ride, no rewind. Auto-save at every stop, for resuming only.
- **Ride Log** (meta, on the menu): **endings / achievements** (§10.1), postcards collected, **"Screens read"** (a % of all phone content ever seen), and **"Heads up"** records.

### 4.4 How the Ride Ends

The game ends when **you get off** (any stop, with confirmation) or at Hilltop. Where you got off and what happened choose the ending (§10).

### 4.5 The Opening (11:13–11:15) **[DECIDED]**

The game starts **at the Harbor Terminal bus stop**, the one short moment outside the bus. In first-person you're scrolling your phone, with the cake on the bench beside you. At 11:14:00 the phone dies as the Route 12 pulls in, and the black screen reflects the opening doors. The camera pulls out to isometric and the title appears. You board behind Walter and Ruth (watching where they sit; a man is already asleep on the rear bench), tap your card, and **choose your own seat**. The doors close at 11:15:00. See the [Rider profile](characters/00_the_rider.md) §6.

---

## 5. Phones: the Core Mechanic

### 5.1 Every NPC phone is a simulated phone

Each phone runs a **deterministic, authored phone timeline**: what app is open, what's on screen, scrolling, typing (including **messages typed and then deleted**), notifications arriving, calls, battery level, and lock state. It's a real little UI rendered onto the phone's screen in the world.

**Apps in the fiction** (all fictional brands) **[PROPOSAL]**:

| App | Glow color (isometric) | What you can learn |
|---|---|---|
| **Messages** | Blue | Conversations, drafts, who they're talking to, plans, arguments |
| **Mail** | White | Deadlines, changes, confirmations |
| **Maps** | Green | Where they're going, and whether they're going the right way |
| **Feed** (a local social app, "Bayline") | Orange | Posts, including the anonymous **"Overheard on the 12"** account (§7, S9) |
| **Video** | Purple | Mostly distraction. Some videos make people laugh, cry, or look up |
| **Games** | Pink | Sam's daily word game (*Lexi Tiles*) |
| **Glint** (photo sharing) | Magenta | Photos, likes, stories, and who has "Seen" them (Zoe) |
| **Spark** (dating) | Red | Matches, chats |
| **Translate** | Teal | What the tourists are trying to say, and you can use it to talk back (§7, S6) |
| **Notes / Docs** | Yellow | Kenji's speech, lists, drafts |
| **Photos / Camera** | Warm white | Old photos (Walter), clips Zoe shoots on the bus for her Glint story |
| **Laptop** | Cool white (larger and brighter than any phone) | Ruth only: code, terminals, notes |
| **Lock screen** | Dim | Wallpaper (who they love), time, battery, **notification banners** |

### 5.2 Glow & Attention (reading the room from above)

Each NPC has an **Attention state**:

| State | Isometric look | Meaning |
|---|---|---|
| **Absorbed** | Head down, strong glow | Doesn't notice you, doesn't hear quiet talk, won't start conversations. You need a strong reason or a shoulder tap to reach them. |
| **Glancing** | Head bobbing, flickering glow | Notices events; might answer a short question. |
| **Present** | Head up, no glow | Open to conversation. |
| **Asleep** | Head tilted, no glow | Can't be reached. Only Marcus (R5), who **never wakes** and whose phone is dead in his pocket. |

**What changes Attention:** Heads-Up Moments (§4.2), an important notification, **battery death** (the phone dies and they're forced to look up, often grumpy), the Rider saying something that connects to what's on their screen, and helping them (which often leaves them Present for the rest of the ride).

### 5.3 Peeking (reading screens)

In first-person, Focus on someone's phone to read it. **Readability** is calculated every frame:

| Factor | Effect |
|---|---|
| **Distance** | Small text needs ≤ 1.2 m. Big text, images, and colors can be read at ≤ 2.5 m. **Walter uses giant font** and can be read from 3 m. |
| **Angle** | Readable within about 50° of the screen's facing direction. **Behind the shoulder is best.** From the front, you see only the back of the phone and its case (cases are clues too). |
| **Privacy filter** | Okafor's phone has a privacy screen (her son fitted it after a scam call), readable only within about 15°, i.e. from **directly behind** her (the rear bench). |
| **Sun glare** | The sun's direction changes as the bus turns. Glare washes screens out at certain headings (authored per stretch of route). Waiting for the bus to turn is a real tactic. |
| **Brightness** | Screens dim after inactivity and then lock. Locked screens show only banners. |
| **Phone tilt / movement** | People tilt, lift, and lower their phones; the timeline animates this. Typing hands cover part of the keyboard area, not the message. |

**Reading takes time:** each **Screen Observation** (an authored chunk of screen content) needs a dwell time of 0.5–3 s while readable. Long threads need several peeks, and they **scroll as the owner scrolls**. You read what they read, when they read it.

**What gets recorded:** a "screenshot" of what you saw, as a sketch in your notebook (§6), with the readable text transcribed. Partly read screens are saved with gaps.

### 5.4 Getting Caught

Peeking is **socially risky**:
- **Black-screen reflection:** if the owner's screen goes dark (a lock, a black video frame, a loading screen) while you're peeking from behind, **they see you reflected in it**. That's +40 Awkwardness and a turned shoulder, or *"Uh. Can I help you?"* The phone timeline marks these dark moments, so experienced players learn them.
- **Neighbors notice:** other Present passengers nearby who see you leaning over someone get mildly awkward too.
- **Repeated peeking** at the same person stacks suspicion.
- **Caught twice:** they move seats, or angle their phone away for the rest of the ride.
- **The anonymous feed** (S9) may post about you: *"person in the navy coat reading everyone's phones on the 12. we see you 👀"*. Funny, and a nudge.

### 5.5 Batteries **[DECIDED: visible, always draining, no charging]**

Batteries are the game's clock-within-the-clock. **Every phone's battery is visible and only goes down.** The bus has no ports and no outlets.

**How battery is shown:**
- **Isometric:** a small **battery bar floats above every phone** (on by default; can be turned off in Options). It shows 5 segments, colored green → yellow (≤ 50%) → orange (≤ 20%) → **red and pulsing** (≤ 10%). The bar ticks down in real time, so you can see the whole bus's batteries draining at once.
- **First-person:** the battery % is on the status bar of any screen you can read, and also visible on lock screens.
- **Notebook:** once you've seen someone's %, the Timetable page shows a **forecast line**: "Ama: dies ≈ 11:38".

**Drain:** each app has a drain rate (per minute, at default brightness):

| Activity | Drain %/min |
|---|---|
| Idle / locked | 0.05 |
| Messages, Notes, Mail | 0.4 |
| Feed scrolling, Maps (with GPS) | 0.8 |
| Games | 1.1 |
| Video (earbuds) | 1.2 |
| Video **on speaker**, video calls, camera recording | 1.6 |
| Translate (voice mode) | 1.0 |

Character profiles define each phone's **authored battery curve** with exact times, so deaths are deterministic. The drain table is a guide for authors and a fallback for player-caused branches.

**Battery thresholds (behavior):**

| Level | What happens on the phone | What the owner does |
|---|---|---|
| 20% | "Low Battery" popup; **Low Power Mode** turns on: **the screen dims about 30%**, which makes it **harder to peek** (§5.3) | Glances at the battery icon more often, sighs |
| 10% | Second popup, red battery icon | Switches to cheaper apps (video → messages), lowers brightness further |
| 5% | Final warning | Types faster, sends "my phone's dying" texts (great clues!) |
| 0% | Phone dies: black screen, which is also a **dark-frame reflection risk** for peekers | Forced **Present**: looks up, annoyed, bored, and **now reachable** |

**Power sources:** there's only one: **the Rider's power bank** (3 charges, +25% each, about 30 s of being plugged in during which the owner must hold still). Who gets the charges is one of the game's main decisions.

**Battery warnings:** you can tell someone "your phone's about to die" (needs the %). Most people then switch to Low Power Mode, stop the video, or check the important thing *now*. It's a free, mundane, surprisingly powerful action.

### 5.6 Hearing (still matters)

- Spoken lines and **phone audio** (videos without earbuds, ringtones, voice notes, calls on speaker) are sound sources.
- Bus noise masks speech, so listening is easier at stops.
- Hearing ranges: Clear ≤ 1.8 m, Partial 1.8–4 m (gaps), Murmur 4–8 m, out of range beyond.

### 5.7 Awkwardness

- A hidden 0–100 meter per NPC, shown through body language.
- **Rises:** peeking while noticed, getting caught (+40), staring, a shoulder tap while Absorbed (+15), sitting right next to someone on an empty row (+10), revealing that you know something you could only have seen on their phone (see §5.8).
- **Falls:** over time, and sharply when you help.
- **70:** they move seats or angle their phone away. **100:** a polite brush-off; they won't accept help this ride.

### 5.8 "How do you know that?" (honesty)

When you bring up something you only learned from someone's screen, the conversation offers:
- **Be honest:** *"Sorry, I saw your screen when you got that email. I think your interview moved?"* A small Awkwardness bump, but most people are grateful. **This is usually right.**
- **Cover story:** *"I heard the Arts District studio is…"* It only works if there's a plausible public source (something overheard, a sign, the feed). If there isn't, it backfires (+30 Awkwardness: *"…Were you reading my phone?"*).
- Some characters respond differently. Zoe *loves* honesty and hates being lied to; Okafor prefers you never mention it.


### 5.9 Reputation (per person) **[DECIDED]**

The Rider has a **separate Reputation with every passenger** (−100 to +100; everyone starts at 0). It lasts the whole ride, unlike **Awkwardness** (§5.7), which is short-term discomfort that decays in seconds.

| Range | Label | Effect |
|---|---|---|
| +60 and up | **Ally** | Acts for you: vouches for you, moves seats when asked, helps someone you point them to |
| +30 to +59 | **Trusts you** | Accepts items, believes what they can't verify, shares private things |
| −29 to +29 | **Stranger** | Default |
| −30 to −59 | **Wary** | Angles their phone away, gives short answers, refuses items |
| −60 and below | **Done** | Won't engage for the rest of the ride |

- **Rises with:** helping (+20 to +40), honesty about what you saw (+10), small kindnesses (+10), good conversation (+5 to +10).
- **Falls with:** getting caught peeking (−20), a cover story that's caught (−30), camera pointed at them (−15), touching their things (−15), ignoring a direct request for help (−5).
- **Word of mouth:** Present passengers who witness something get 25% of that change. Ruth's posts about you move Reputation ±10 with everyone who reads the feed.
- **UI:** no numbers. A hand-drawn face on each notebook **People** page, plus NPC body language.
- **Ally is slow, on purpose. [DECIDED v0.4]** Nobody is capped, but Ally takes sustained time with one person: roughly **8–12 minutes** of the 33 before your stop, spent near them, listening and helping. **A story's full ending needs its owner (or both owners) at Ally.** By design, a ride has time for about one. A second Ally is possible only with near-perfect play, and that earns the rare **Heads Up** ending (§10).
- **Helper exception [DECIDED v0.4]:** when a passenger helps *another* passenger's story at your suggestion (Lena pinning Ama's blazer or walking her to Kiln Lane), that needs only **Trusts you**, not Ally. Otherwise a helper route would cost a second Ally.
- **Below Ally** you can still give **small helps** (a battery warning, the name of a stop, a returned cap). They earn partial postcards, not an ending.
- Each character profile has its own Reputation tuning.

---

## 6. The Notebook

The Rider's notebook (paper; their phone is dead). Open with `Tab` / `Select`. It pauses the ride by default.

- **People:** a page per passenger, with a sketch portrait (fills in once you've seen their face), their **phone** (case, wallpaper, apps you've seen them use), and their stop (once known).
- **Screens:** sketches of everything you've read on phones, by person and time. *This is the heart of the notebook.*
- **Overheard:** spoken lines, with gaps.
- **Outside:** signs, shops.
- **Connections:** link Observations to form **Problems** ("Ama's interview moved and she doesn't know") and **Ideas** ("Tell her before her phone dies", "Give her a charge"). Ideas unlock dialogue choices and actions.
- **Timetable:** stops, who gets off where, deadlines, and **battery forecasts** (e.g. "Ama 18% at 11:24, will die by about 11:38"), once you've seen a battery %.

---

## 7. The Stories

> The character profiles in [`characters/`](characters/README.md) take precedence over these summaries and add details: Ama's coffee spilling on her **blazer** (which Lena can fix), Tommy's **beef jerky** and **lost-property box**, Kenji's pen running out at 11:38, and Zoe's **clips** as replays.

Each story begins **mundane**, a screen that looks like nothing, and becomes something over time. Each lists **Starts as**, **Becomes**, **Tells**, **Solutions**, **Deadline**, and **Outcomes** (postcards).

**One story per ride [DECIDED v0.4].** Every story has two levels:
- **Small help** (any Reputation): a fact or a favor that nudges things. It earns a partial postcard.
- **Full ending** (owner at **Ally**): the person trusts you enough to change course, and you're there for it. It earns that story's **ending** (§10).

**Authoring budget:** a full ending should cost about **12–18 minutes** of the Rider's attention, and its key beats should overlap other stories' crunch windows (§9), so that finishing two takes near-perfect play. The profiles define each story's Small/Full split.

### S1. The Moved Interview (Ama, 26)
- **Starts as:** a young woman watching "10 interview tips that actually work" with earbuds in. Purple glow. Battery 23%.
- **Becomes:** at **11:24:20** a Mail banner arrives on her lock screen while she reaches for her water: *"Halberd & Finch: Change of plans! Interview now 11:50 at our Arts District studio, 14 Kiln Lane."* Her phone is on Do Not Disturb, so there's no sound. She swipes back to the video without reading it. Her battery dies at **11:38:10** (the video drains it).
- **Tells:** isometric: her glow goes white for 3 s at 11:24:20. First-person: the banner (readable from 4A beside her or 5A behind her, for about 6 s; the screen is already dimmed by Low Power). Battery % on her status bar.
- **Solutions:**
  - **Tell her** before her phone dies (she checks and confirms) **or after** (she believes you only if you're honest, or if you also show her the address some other way: Lena is going to the same street, see [Lena's profile](characters/08_lena_varga.md)).
  - **Give her a power-bank charge** and tell her to check her mail.
  - **Battery warning:** tell her her phone's about to die. She stops the video and checks her messages and mail, and finds the email herself at about 11:31. That's half credit: she knows, but she panics about the new address, and without someone to reassure her she nearly gets off at the wrong stop.
- **Deadline:** she must get off at **Arts District (11:42:30)**, not Commerce Plaza.
- **Outcomes:** *"She got the job. Her first design was the poster for next year's fair."* / *"She got there late, flustered, and they liked her anyway. Second round next week."* / *"She waited at the wrong address for twenty minutes. They rescheduled. She's still a bit mad about it."*

### S2. The Photo (Walter, 78)
- **Starts as:** the one person **not** absorbed. He holds a big-font phone at arm's length and keeps leaning toward others: *"Excuse me, do you know how to… no? No. Sorry."* Nobody looks up. It's mundane comedy, and the tutorial for how hard it is to get anyone's attention on this bus.
- **Becomes:** he's trying to send his granddaughter a photo: an old picture of his late wife June outside a bakery, for what would have been their 50th anniversary. **Help him** (a small mini-game: you operate *his* phone in first-person; Messages → attach → photo) and you see the photo: June, laughing, under a **windmill-shaped sign**, "MOL… BAK…" (cut off). He explains he's going there today to buy her favorite almond cake, but he's forgotten the name and the stop.
- **Tells:** he's readable from 3 m (giant font). His Photos app is open from 11:16. His granddaughter's texts: *"Grandpa did you find it?? 💕"*
- **Solutions:** link the photo to the **Molen Bakery** shopfront out the street-side window (11:36:50–11:37:30), or the **pocket route map** ("Molen Street: Molen Bakery, historic"), and tell him before Molen Street.
- **Bonus:** actually send the photo for him. Granddaughter's reply: *"GRANDPA YOU DID IT 😭 She looks so happy"*. He shows you, delighted.
- **Deadline:** Molen Street, 11:38:00.
- **Outcomes:** *"He bought two slices. Sent his granddaughter a photo of them. By himself."* / *(no help)* *"He rode to the end and back. He'll try again next year."*

### S4. The Closing Line (Kenji, 19)
- **Starts as:** a student hunched over his Notes app (yellow glow). Typing, deleting, typing.
- **Becomes:** you peek and it's a **speech** for the city council's open session at noon: saving the **Elm Street community garden** from being sold for parking. The whole speech is done **except the last line**. From 11:27 to 11:50 he types and deletes **14 different closing lines** (all authored; some funny, some great). He's also googling *"how to stop hands shaking public speaking"*.
- **Also on the bus:** **Diane Okafor**, 66, a retired nurse (boards at Central Station, 11:32) with **plot 14** at the garden, next to Kenji's late grandfather's. She's going to sit in the front row. Her tote says "ELM ST GROWERS 🌱 PLOT 14". From **directly behind her** (the rear bench; her phone has a **privacy filter**) you can read the garden group chat, and her Notes: she has secretly kept his grandfather's plot going since he died. Neither knows the other is on the bus.
- **Solutions:**
  - **Help with the line:** watch his drafts and tell him which one was good. (Draft #6 at 11:34:40, which he deletes, is the best: *"A garden is the only place in this city where you can watch something grow on purpose."* You need to have read it.)
  - **Introduce** Kenji and Okafor (*"I think you two are going to the same meeting"*). They talk for 2 stops. **Kenji's draft #4 asks "What would my grandfather say?" Diane knows:** *"You don't grow tomatoes for the tomatoes."*
- **Deadline:** City Hall Annex, 11:51. That's after your stop; to introduce them you must act **between 11:32 and 11:48** or stay on.
- **Outcomes:** *"The garden was saved. Draft #6 is painted on the gate."* / *"He gave the speech. The vote was postponed. There's still a chance."* / *"He ended with 'Um, so yeah.' It's parking now."*

### S5. The Match (Priya, 31, and Sam, 33)
- **Starts as:** two strangers, both on their phones, red glow (Spark), 9 seats apart. Mundane.
- **Becomes:** they're **chatting with each other on a dating app**, right now, without knowing the other is on the bus. Peek at both screens and the messages line up:
  - Sam (11:27): *"what are you up to today?"*
  - Priya (11:27): *"on a bus. a goose just chased a man onto it"* (the man was Sam)
  - Sam (11:28): *"no way, me too 😂"*
  - Priya (11:31): *"wait now there's a dog loose"*
  - Sam (11:31): *"…hold on"*. Then both are Absorbed and nervous, unsure. They drop it ("ha, small city"). **Neither looks up.**
  - **Battery twist:** Sam's phone is at 15% when he boards and **dies at 11:46:40, mid-sentence** (*"ok this is going to sound weird but are you on the"*, never sent). Priya sees "typing…" stop and assumes she's been ghosted. From then on she's Present, deflated, and reachable. Sam is Present, panicking, and phoneless.
- **Solutions:** **Introduce** them (you need both halves read), **or** say to one, loudly enough for the other: *"Hey, is that a dog on the bus, or a goose?"* (a callback to their own messages; they both look up at the same time).
- **Deadline:** Hillcrest, 11:54 (they both get off there, and don't know that either). To act before your stop, do it before 11:48.
- **Outcomes:** *"They tell everyone they met 'on a bus, technically.'"* / *(no help)* *"They had a nice first date the next week. Never figured out they'd been on the same bus."* *(Fine! But you know.)*

### S6. The Blue Dot (Hugo & Inès, about 30)
- **Starts as:** two tourists with big backpacks, heads together over one phone (green glow, Maps). Totally ordinary.
- **Becomes:** their map shows a **blue dot heading away from the ferry pier**. They're on the wrong bus. Their ferry to Gull Island leaves at **12:10**, and they should change to Route 30 at **Central Station (11:32)**. Wi-Fi drops 11:29–11:33 (the overpass), so their map **freezes**, and they think they're on track. Then **Hugo's phone (the one with the map) dies at 11:31:05**. Now they're both looking up, lost, with only Inès's Translate app left.
- **Tells:** Maps (readable from behind), ferry ticket in their Wallet app, **Translate** app open on Inès's phone (French ↔ English). Their spoken French is subtitled in a lighter "foreign" tint; the Rider only picks out words like *ferry*, *île*, *midi*.
- **Solutions:**
  - **Use their Translate app** (a unique interaction): ask to borrow it with the "Show" gesture, then pick an English sentence from your Ideas, and it speaks French. *"You're on the wrong bus. Change at the next stop."*
  - **Show** them the route map above the rear door, pointing at "Central Station → Route 30 → Ferry Pier".
  - **Late backup:** tell Tommy (the driver, an ex-cabbie) at a stop after 11:33; he radios the cab rank and has his friend Gus meet them at Riverside Park (11:35).
- **Deadline:** Central Station, 11:32:50 (best) or Riverside Park, 11:35:30 (backup).
- **Outcomes:** *"They made the ferry. Their favorite photo is the lighthouse."* / *"Taxi, sprint, ferry ramp, ninety seconds to spare."* / *"They saw a lot of Marlow Bay. Not the island."*

### S8. Seen (Zoe, 27)
- **Starts as:** a grad student in 12B with earbuds in and a paperback on her knee, scrolling Glint (magenta glow). Totally ordinary.
- **Becomes:**
  - She refreshes her own post (19 likes) and her friend Mina's engagement photo (3,212). She checks whether **Callum** has seen her story.
  - Her Notes hold **"a brief history of men I have never dated"**: five limerences, four crossed out, Callum last. He once lent her a pen.
  - She's going to the Spring Fair's **book tent**, her favorite day of the year, and also to see Callum's band. At **11:47:20**, standing by the rear door, she sees his story: him with his arm around someone else.
  - She shoots the bus for her Glint story, so **her clips capture things you missed**. If you get on her good side, she'll show you, which is a way to see events from another angle.
- **Solutions:** talk books in the Wi-Fi drop (11:29:50–11:33, when she's reading instead of scrolling); be honest about the list; be beside her at 11:47:20 and don't try to fix it. At Ally, remind her the book tent is still there.
- **Deadline:** Fairgrounds, 11:48.
- **Outcomes:** see the [Zoe profile](characters/09_zoe_park.md). Full ending: E7, The Book Tent.

### S9. "Overheard on the 12" (the gentle whodunit)
- **Starts as:** on the Feed app (orange), several passengers (Zoe, Priya, Sam) are reading and laughing at an anonymous local account, **"Overheard on the 12"**, which posts witty one-liners about Route 12. Mundane.
- **Becomes:** the posts are about **this** bus, **right now**: *"Tweed cap has asked 4 people for help with his phone. 0 have looked up. We are all monsters."* *"The dog is free. The dog is thriving."* If you were caught peeking: *"Person in the navy coat is reading everyone's screens 👀"*.
- **The mystery:** who's posting? It's someone on the bus. **Matching post times to people doesn't work:** the poster uses a script that publishes each post 1–3 minutes after it's typed. Experienced players use the feed as a **live tip line** about things happening elsewhere on the bus.
- **The answer [DECIDED]:** **Ruth Abernathy**, 34, a **software engineer** on the rear bench with a laptop and big headphones that **play nothing** (she listens to everyone). She posts through **q12bot**, her own posting script. Every post on the Feed is labeled **"via q12bot"**, and her laptop has a terminal window with the same name. Her private file **`bus_notes.md`** lists everyone's problems; she notices everything and helps no one.
- **Solution:** connect "via q12bot" (on anyone's Feed) to the q12bot terminal on her laptop (best seen when she leaves it face up to chase Biscuit at 11:30:40), or read her notes, or quote a post back to her.
- **Outcome:** keep her secret, push her to help someone, or tell her biggest fan, Zoe. Her last post is about you, and it changes with your ending. See the [Ruth profile](characters/03_ruth_abernathy.md).

### S10. Biscuit (a chaos event, not a full story)
- Ruth's elderly terrier gets out of his carrier at the cobblestones (11:30:40). It's a Heads-Up Moment for the whole bus.
- He heads for **Marcus's shopping bag** (half a sandwich, his food for tonight), then hides under the rear bench at Marcus's feet.
- **Lure:** **Tommy's beef jerky** or **Ruth's squeaky toy**. Biscuit must be back in his carrier by **Greenway Vets (11:40)**, or Ruth misses her stop (and her S9 reveal is harder because she's flustered and off her phone).

### Quiet thread: Marcus, asleep at R5 (not a story)
- **Starts as:** a still, dark shape in the warmest corner of the rear bench, already aboard when you board. Tommy: *"Let him sleep, yeah? He's alright."* He never wakes.
- **What you can do** (all small, all optional, and he never knows): return his cap and the shelter bed ticket that fall at the hard brake (11:22:10) · close the window above him before the rain (11:36) · protect his sandwich from Biscuit (11:31) · ask Zoe not to post her "deep" photo of him · give his dead phone a power-bank charge (23 unread, caring messages from his sister that he never opens) · leave him your cake.
- **Scoring:** none. It doesn't complete a story or choose an ending. It only shows up in his postcard and in Ruth's posts. See the [Marcus profile](characters/05_marcus_reyes.md).

---

## 8. Characters

**Every character has a dedicated profile in [`characters/`](characters/README.md).** The profiles are the source of truth: backstory, look, items, full **phone** spec and **phone timeline**, **battery curve**, body schedule, attention and awkwardness tuning, dialogue, observations, relationships, outcomes, and open questions. This table is a summary only.

| Profile | Character | Seat | Boards → Exits | Phone (glow) | Battery (start → end/death) |
|---|---|---|---|---|---|
| [00](characters/00_the_rider.md) | **The Rider** (you) | Player's choice | Harbor → your choice | Your feed | **1% → dies 11:14:00** (at the stop) |
| [01](characters/01_tommy.md) | **Tommy**, 35, driver (ex-cabbie, immigrant) | Driver | — | Off, in his bag | 100% (off) |
| [02](characters/02_walter_finch.md) | **Walter Finch**, 78 | P2 | Harbor → Molen St | Big-font photos | 88% → 84% |
| [03](characters/03_ruth_abernathy.md) | **Ruth Abernathy**, 34, programmer | R1 | Harbor → Greenway Vets | **Laptop** (white) + phone (Feed, orange) | Laptop 71% → 55%; phone 64% → 58% |
| [04](characters/04_biscuit.md) | **Biscuit**, terrier, 15 | Carrier at R1 | Harbor → Greenway Vets | — | — |
| [05](characters/05_marcus_reyes.md) | **Marcus Reyes**, 48, homeless, asleep | R5 | Already aboard → never (asleep all ride) | Dead, in his pocket (no glow) | **0%** (+25% if charged) |
| [07](characters/07_ama_boateng.md) | **Ama Boateng**, 26 | 3A | Library Sq → Arts District / Commerce Plaza | Video (purple) | **23% → dies 11:38:10** |
| [08](characters/08_lena_varga.md) | **Lena Varga**, 41 | 7A | Mill St → Arts District | Video call (purple) | 41% → 19% |
| [09](characters/09_zoe_park.md) | **Zoe Park**, 27, grad student | 12B | Mill St → Fairgrounds | Glint (magenta), Camera | 57% → 38% |
| [10](characters/10_kenji_mori.md) | **Kenji Mori**, 19 | 11A | University → City Hall Annex | Notes (yellow) | 72% → 58% |
| [11](characters/11_priya_shah.md) | **Priya Shah**, 31 | 4B | Library Sq → Hillcrest | Spark (red) | 48% → 36% |
| [12](characters/12_sam_okonkwo.md) | **Sam Okonkwo**, 33 | 16A | University → Hillcrest | Spark (red) | **15% → dies 11:46:40** |
| [13](characters/13_hugo_and_ines_moreau.md) | **Hugo & Inès Moreau**, ~30 | 9B / 10B | Old Town Hall → (should be Central Station) | Maps (green) / Translate (teal) | Hugo **9% → dies 11:31:05**; Inès 62% → 38% |
| [15](characters/15_diane_okafor.md) | **Diane Okafor**, 66, retired nurse | 17B | Central Station → City Hall Annex | Messages, privacy filter (blue) | 94% → 90% |

### 8.12 The Rider (you), see [full profile](characters/00_the_rider.md)
- **A blank slate. [DECIDED]** Unnamed, with no backstory and their face never shown. Their look is fixed: a **navy coat, a hat, and a bag**, with no customization.
- **The opening [DECIDED]:** at the Harbor Terminal shelter, in first-person, scrolling your phone. It dies at 11:14:00 as the bus pulls in, and its black screen reflects the bus's opening doors. Pull out to isometric; board behind Walter and Ruth; tap your card; **choose any seat**. The doors close at 11:15:00. (Full beat sheet in the profile.)
- **Your stop:** Fairgrounds (11:48), for a friend's birthday picnic.
- **You carry:** a **birthday cake** (both hands), a **power bank** (3 × +25%), tissues, a pen. The only **pocket route map** is in the leaflet holder.
- **Your own phone (if charged):** Feed (a live tip line), Camera (zoom), and texts from your friend. **Using it makes you Absorbed**, and the bus keeps going without you watching.
- **Reputation [DECIDED: per person]:** see §5.9.

---

## 9. Interlocks & Crunch Windows

```
Power bank (3 charges) ──► Ama (S1) | tourists' map (S6) | Sam (S5) | Marcus's dead phone | YOU (feed, camera)
Battery warnings ("your phone's about to die") ──► cheaper alternative to the power bank for Ama / Sam
Lena's address (Kiln Lane) ──► Ama believes you even after her phone dies (S1)
Zoe's clips ──► see events you missed
Tommy's jerky / Ruth's toy ──► Biscuit (S10) ──► protects Marcus's sandwich, lets Ruth be found (S9)
The University goose (11:26) ──► Priya's "goose" message ──► the S5 link
Diane's tote / Notes (read from directly behind) + Kenji's draft #4 ──► "You don't grow tomatoes for the tomatoes" ──► Kenji's best ending (S4)
Your cake ──► left for Marcus, costing your own party's cake
```

**Crunch windows:**
- **11:22–11:26:** hard brake; Ama's banner; Lena and Zoe board; the goose at University.
- **11:28–11:33:** Wi-Fi drops; Hugo's phone dies; Biscuit escapes (and goes for Marcus's bag); Kenji's drafts; Spark chat peaks; **the tourists' deadline**. The big one.
- **11:36–11:42:** rain; Molen Bakery window; Ama's phone dies; Biscuit's deadline; Ama's new stop.
- **11:45–11:48:** your stop; Zoe's crisis (11:47:20). Get off, or stay for Kenji, and Priya & Sam?

---

## 10. Endings **[DECIDED v0.4: by whose story you completed]**

The ending is chosen by **which story you completed** (a full ending, its owner at Ally: §7), then varied by **where you got off**.

| ID | Ending | Condition | What happens |
|---|---|---|---|
| E1 | **Heads Down** | No story completed | You step off. Through the window the bus glows blue, purple and green: everyone's still on their phones. You plug your phone into your friend's charger, and the picnic is nice. A small, honest ending, not a punishment. |
| E2 | **Kiln Lane** | S1 completed (Ama) | From the bus, or beside her at Arts District, you watch Ama run up Kiln Lane, two minutes early. |
| E3 | **Almond Cake** | S2 completed (Walter) | Walter steps off at Molen Street under the windmill sign. Got off with him: he buys you a slice, "the good one". Stayed on: he raises a hand from the bakery door as you pass. |
| E4 | **The Closing Line** | S4 completed (Kenji) | Kenji and Diane, talking. Stayed to City Hall Annex: you see him walk in with his last line ready, and her take a seat in the front row. Off at Fairgrounds: you see them through the window, both laughing. |
| E5 | **On a Bus, Technically** | S5 completed (Priya & Sam) | They meet. Stayed to Hillcrest: they get off together, arguing about the ending of the book. Off at Fairgrounds: they're already sitting together as the bus pulls away. |
| E6 | **Ferry Pier** | S6 completed (Hugo & Inès) | A ferry horn across the bay. Inès sends you (if your phone's charged) or shows you a grainy photo of the lighthouse. |
| E7 | **The Book Tent** | S8 completed (Zoe) | Zoe gets off at Fairgrounds with you. At the gate she looks toward the bandstand, then turns the other way, to the secondhand book tent. Stayed on: you see her through the window, already kneeling at a crate of books. |
| E8 | **Overheard** | S9 completed (Ruth) | Ruth's last post is about you, and you're the only one who knows who wrote it. |
| E9 | **Heads Up** *(rare)* | **Two or more** stories completed | The best ending. As you step off, the bus is **noisy with talking**: no glow at all. Tommy honks twice, and Ruth posts. The only dark seat is R5, where a man is still asleep. |

**Where you got off (variants of any ending above):**
- **Fairgrounds** (your stop): the default version.
- **Off Early** (before Fairgrounds): you walk the rest of the way. The bus passes you at a red light, and through its windows you see the glows, or the faces, still aboard. Got off with Walter at Molen: E3's cake variant.
- **The Long Way Round** (stayed to Hilltop): a coda after any ending. Tommy takes his layover, removes his cap, and shares his homemade lunch (a family recipe from a home he never names): *"Nine years in a cab, I never once looked at this view. Bus, you get a layover. You get a view."* He sets half of it beside Marcus. You text your friend you'll be late (if your phone's charged), or you just enjoy the view.

**Small helps** and Marcus's kindnesses never change the ending. They change the postcards, which play after every ending.

**Postcards:** about 30 to collect in the Ride Log (each story's outcomes, plus Tommy, the cake, and your phone).

### 10.1 Achievements: the endings **[DECIDED v0.4]**

The Ride Log's **Endings** page tracks every ending across all playthroughs. Each one is an achievement, mirrored to platform achievements (Steam) when available.

| Achievement | Unlocked by |
|---|---|
| E1–E9 (9) | Seeing that ending |
| **Off Early** | Getting off before Fairgrounds (any ending) |
| **The Long Way Round** | Riding to Hilltop (any ending) |
| **Every Stop** (meta) | All of the above |

- **Before you find it, every achievement shows as unknown:** a blank postcard-shaped card with **"???"**, no title, no condition and no hint. The page shows only the count ("3 / 11").
- **Once found:** the card flips to the ending's title, its postcard art, and the ride number it was found on. The condition stays hidden, as if you wrote it in your own notebook.
- **E9 Heads Up** is the only card with a small mark even while unknown (a faint star), so players know a rare ending exists.
- Stored in the **meta save** (with the Ride Log), never reset by starting a new ride. Options has "Reset Ride Log" with a confirmation.

---

## 11. Art Direction

- **Bright low-poly diorama.** Chunky silhouettes; faces with swappable expression textures (readable in first-person).
- **Palette:** cream bus interior, mustard poles, blue and orange MBT seat fabric; a sunny pastel city.
- **Phone screens:** a crisp, flat UI style (simple shapes, big type) that reads well at a distance and stays readable as low-res render textures. Every fictional app has a clear color and icon.
- **Phone glow:** colored light on faces and hands (a small point light or emissive face decal), the key readable signal in isometric.
- **Sun patches** sweep across the interior as the bus turns, and also drive **screen glare** (§5.3).
- **Rain** 11:36–11:39; **rainbow** at 11:40.
- **The city outside:** a modular kit streamed along the route; readable authored signs (Molen Bakery, the T-rex museum, the parade float).

## 12. Audio Direction

- **Bus:** engine (idle / cruise / climb), doors, kneeling beep, stop chime *ding*, indicators.
- **Phones:** a whole design language of **notification sounds**, keyboard taps, vibration buzzes on seats, game jingles (Lexi Tiles), video audio leaking from earbuds (tinny), Lena's call on speaker, the Translate voice. Phone sounds are spatial, so you can find a phone by its buzz.
- **The silence of DND:** Ama's notification has *no* sound. You have to *see* it.
- **Outside:** gulls, street music, rain on the roof, the parade.
- **Voices:** see §20 Q2.
- **Music:** diegetic (buskers, phone audio, the fair); a gentle score only in endings. **E9's** final mix is just a bus full of chatter.

---

## 13. Technical Architecture (Unity) **[PROPOSAL]**

### 13.1 Engine & Packages
Unity 6 LTS, URP; Cinemachine 3 (isometric orthographic plus first-person, custom blend); Input System; Splines; AI Navigation (bus-local navmesh); Addressables (city streaming); Localization; **UI Toolkit** (notebook, menus, **and phone UIs rendered to textures**); ink for conversations; Test Framework.

### 13.2 The Phone System (the main technical feature)

```
PhoneDefinition (SO)       – owner, case model, wallpaper, privacy filter, font scale, battery curve
PhoneTimeline (SO)         – ordered PhoneBeats on the RideClock
PhoneBeat (abstract)       – anchor (Time | Location), t
  ├ OpenApp(appId, screenId)
  ├ Scroll(toItem, duration)
  ├ Type(text, wpm, deleteAfter?)      – drafts typed and deleted
  ├ ReceiveNotification(app, title, body, silent?)
  ├ ReceiveMessage(thread, from, text)
  ├ Lock / Unlock / DarkFrame(duration) – drives the "caught in the reflection" risk
  ├ BatteryDie
  └ Tilt(poseId)                        – animation pose of the hands holding the phone
AppDefinition (SO)         – id, glow color, icon, UXML template
ScreenContent (SO)         – per app: threads, emails, map route, feed posts, notes text
ScreenObservation (SO)     – an authored region of a screen + dwell time + notebook text
```

- **Rendering:** each phone has a **world-space screen quad**. When nobody is looking closely, it shows a cheap **glow texture** (app color plus blurred blocks). When the Rider Focuses on it in first-person, a pooled **UI Toolkit panel renders that phone's current screen to a RenderTexture** at real resolution. Only 1–2 phones render at full quality at once.
- **Readability:** a `ScreenReadability` component computes distance, viewing angle versus the screen normal (and the privacy filter cone), the sun-glare term (sun direction × screen normal × authored glare zones), brightness/lock state, and occluders (hands, heads). It outputs a 0–1 score. A shader blurs the screen texture by (1 − score), so **players literally see text sharpen** as they find a better angle.
- **Peek detection:** `PeekRiskSystem` tracks dark frames, owner and neighbor attention, and repeated peeking → Awkwardness.
- **Battery:** simulated by app drain rates but **authored to hit fixed times** (e.g. Ama at 0% at 11:38:10) unless the player charges a phone. Then the timeline switches to an authored "charged" branch.
- **The Rider's phone:** the same system in "owned" mode; full-screen phone UI; time keeps running.

### 13.3 Time
- One `RideClock` (seconds since 11:13:00: the opening at the stop runs 11:13–11:15, and the ride runs 11:15:00 to 11:58:00). Pausable; debug-scrubbable.
- Beats can be **time-anchored** or **location-anchored**; delays from extra stops shift location beats. Anything seen out the window, or caused by bus motion, is location-anchored.

### 13.4 Runtime Systems
| System | Job |
|---|---|
| `RideClock`, `RouteFollower`, `FloatingOriginWorld`, `CityStreamer` | Time, route, the bus fixed at the origin with the city moving past, streaming |
| `ScheduleRunner` | NPC body schedules (seats, moves, animations, speech) |
| **`PhoneRunner`** | Runs every phone timeline; notifications; battery; branches when the player intervenes |
| **`ScreenReadability`**, **`PeekRiskSystem`** | Reading screens; getting caught |
| `AttentionSystem` | Absorbed / Glancing / Present / Asleep; Heads-Up Moments |
| `HearingSystem` | Speech and phone audio, noise masking, subtitles |
| `AwkwardnessSystem` | Social comfort |
| `ObservationSystem`, `Notebook` | Observations, Problems, Ideas, battery forecasts |
| `InventorySystem` | Cake, power bank charges, pockets |
| `InteractionSystem` | Talk / Give / Show / Introduce / Tap / Charge / Get off |
| `StorySystem`, `WorldState`, `RideDirector` | Story states, flags, endings, auto-save |
| `ViewModeController` | Isometric ↔ first-person ↔ own phone |
| `RideLog` | Cross-playthrough collection |

### 13.5 Folders & Scenes
```
Assets/_Project/
  Art/ Audio/ Data/(Route, Characters, Phones, Apps, Stories, Endings) Dialogue/ Prefabs/ Scenes/ Settings/
  Scripts/ Core/ Route/ Characters/ Phones/ Perception/ Notebook/ Interaction/ Stories/ Camera/ UI/ Debug/
  Tests/ EditMode/ PlayMode/
Scenes: Boot, Ride (the whole game), Ending_* (additive)
```

### 13.6 Performance
60 fps at 1080p mid-range PC; Steam Deck 40–60. About 14 NPCs, about 13 phones (glow textures only), at most 2 live phone RenderTextures.

---

## 14. Debug & Authoring Tools

- **Time scrubber** and **speed control** (×0.25 to ×16).
- **Phone inspector:** pick any NPC and see their phone screen live at full resolution, with the timeline lane.
- **Phone timeline editor:** a lane per phone (apps as colored blocks, notifications as pins, battery as a curve) next to body-schedule lanes and stops.
- **Readability visualizer:** draws each screen's readable cone (plus the privacy cone) and glare zones.
- **Story cheats**, the hearing and sightline visualizers, the determinism test (headless full ride, hashed state), and one PlayMode test per solution path.

---

## 15. UI / UX

- **HUD:** almost none. Time and next stop are on the bus's LED sign. **Battery bars float above every phone** in isometric (on by default; can be turned off). An optional **Attention overlay** adds heads-up/heads-down icons.
- **Peeking feedback:** the screen sharpens as readability improves. A soft pencil scratch sounds when a Screen Observation is captured. A **subtle heartbeat/vignette** plays when a dark frame is coming, but only after you've been caught once (learned danger).
- **Conversations:** speech bubbles in first-person, 2–4 choices; choices from phone knowledge show a small phone icon, and the honest/cover-story options are clearly labeled.
- **Notebook:** paper; tabs for People / Screens / Overheard / Outside / Connections / Timetable.

## 16. Accessibility & Options

Pause anytime (the notebook pauses by default); Assist mode (connection hints, deadline and battery warnings); **"Readable screens"** (relaxes the angle and glare requirements); subtitle options (partial-hearing gaps can be turned off); motion options; colorblind-safe app colors (each app also has a distinct **icon**, not only a color); text scaling; remappable controls; toggle Focus.

## 17. Controls (default)

| Action | Isometric (KB/M) | First-person (KB/M) | Gamepad |
|---|---|---|---|
| Move | Click | — | Left stick (isometric) |
| Look | — | Mouse | Right stick |
| Rotate camera | Q / E | — | LB / RB |
| Switch view | F | F / Esc | Y |
| Focus / peek | — | Hold RMB | Hold LT |
| Sit / stand | Click seat / C | C | A / B |
| Interact (talk, pick up, cord) | Click | E | X |
| Give / Show / Introduce / Tap | — | Hold E (radial) | Hold X |
| Use own phone | — | P | D-pad up |
| Notebook | Tab | Tab | View |
| Pause | Esc | Esc (from isometric) | Start |

---

## 18. Production Plan **[PROPOSAL]**

| Milestone | Goal | Contents |
|---|---|---|
| **M0 Graybox** | Prove "peek at a phone → say something" | Graybox bus; RideClock and route; isometric ↔ first-person; **phone system v0** (2 phones, render-to-texture, readability blur, a notification, a dark-frame catch); Attention states; **S1 (Ama)** fully playable; getting off ends the game. |
| **M1 Vertical slice** | Stops 1–6 at final quality | Walter (S2), Ama (S1), Zoe (S8), Marcus (the sleeper, with the hard-brake cap and ticket), Rider's phone death intro, power bank, battery bars, notebook v1, glow heat map. |
| **M2 Full ride (rough)** | All 43 minutes, all stories | All phone timelines, S4–S10, E1–E9 plus the two variants, the achievements page, phone timeline editor, determinism tests. |
| **M3 Content complete** | Final art, audio, postcards | |
| **M4 Polish & playtests** | Clarity: do players notice the first notification? | |
| **M5 Ship** | | |

**Content estimate:** 12 NPCs plus Tommy and a dog; **about 11 authored phone timelines** (Marcus's dead phone has none) (the biggest writing job: about 400 screen items such as messages, posts, emails, drafts, and notifications); 7 stories plus a chaos event and Marcus's quiet thread; about 70 Observations; about 30 Ideas; 5 endings; about 30 postcards; about 1,000 spoken lines.

---

## 19. Phone Content Writing Guide (for authors)

- **Mundane first.** Every phone's first 5 minutes should be totally boring: scrolling, liking, a meme, a weather check. The player should feel "nothing's going on." Then let the one important thing slip in **between** boring things, easy to miss.
- **Every important screen appears at least twice** (e.g. a banner and a later re-check), or has a second source (spoken, a sign, another phone), so a careful player is never locked out by one missed second.
- **Drafts are gold.** Typing-then-deleting reveals what people really think. Use it for Kenji, Zoe, Priya, and Okafor.
- **Real-feeling, not real.** No real brands, apps, or people. Fictional apps with simple names.
- **Kindness rule:** nobody's screen is used to humiliate them. Snooping in this game always leads toward *helping*, and the game gently nudges honesty (§5.8).

---

## 20. Open Questions

Each has a current default.

1. **Title:** *Heads Up*? Alternatives: *Crosstown*, *Low Battery*, *Next Stop*, *4%*.
2. **Voice:** murmur/gibberish voices plus text (default), short voiced reactions, or full voice?
3. **Ride length:** 43 real minutes, or shorten to about 25–30 by cutting stops?
4. **The Rider's phone:** dies at the start (default). Should the power bank be able to bring it back (current), or should it stay dead all game?
5. **Snooping comfort:** is phone-peeking as the core mechanic the right feel? Should there be a clearer moral angle (e.g. an ending that reacts to how much you snooped), or keep it gentle as written?
6. **Scope:** 7 stories plus the dog (after the v0.4 cuts). Cut to 5 for the first version? (Suggested core: S1 Ama, S2 Walter, S5 the Match, S8 Zoe, S9 Overheard.)
7. **Endings:** one per story (v0.4). Should a hint system for unknown achievements unlock after a few rides (e.g. one vague line per card), or should they stay fully hidden (current)?
8. **Platform:** PC and Deck only, or plan for tablet/mobile? A game about phones, on a phone, is either funny or a great idea.
9. **Anything else on the bus:** a grumpy commuter on a work call on speaker, a school group all on one shared game, a passenger with no phone at all, a phone left behind on a seat?

---

*End of spec v0.4.*

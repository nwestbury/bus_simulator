# The Rider: you

> **Design intent: a blank slate.** The Rider has almost no backstory on purpose, so the player projects themselves onto them. Everything we know about them is what they look like, what they're carrying, and where they're going.

## 1. At a Glance
| Field | Value |
|---|---|
| Name | **None.** NPCs call them "you", "boss" (Tommy), "young person" (Walter, regardless of age). Ruth's feed calls them **"navy coat"** |
| Age / pronouns | Unspecified adult. **They/them** in UI and docs; NPCs avoid gendered terms |
| Backstory | **None, deliberately.** No job, no history with the bus, no hints |
| Look | **Fixed: navy coat, a hat, a bag.** No customization. **[DECIDED]** |
| Boards / exits | **Boards at Harbor Terminal** (the opening, §6). Planned stop: **Fairgrounds 11:48:00**. Can get off anywhere |
| Seat | **Player's choice** when boarding. No fixed seat |
| Goal | Deliver a birthday cake to a friend's picnic at the Fairgrounds |
| Attention at start | **Absorbed** in their own phone, until it dies at 11:14:00 |
| Phone | Their own, at 1% |
| Battery | **1% → dies 11:14:00** (as the bus pulls in). Can be revived with the power bank |
| Voice | Silent protagonist. Dialogue choices shown as text |
| In one sentence | Anyone, on an ordinary Saturday, whose phone just died. |

## 2. Who They Are
- **Deliberately empty.** The game never states their job, history, relationships, or personality. Their personality comes entirely from the player's choices.
- **The only facts:**
  - They're going to a friend's birthday picnic at the Fairgrounds. The friend appears only as a name on the cake and in a few texts (**Jo**).
  - They're carrying a cake.
  - Their phone is about to die.
- **Inner voice:** kept **minimal and neutral**, with short observational thoughts that report the situation rather than reveal a personality (see §9).

## 3. Look (art notes) **[DECIDED]**
- **Navy coat:** a mid-length wool coat with a turned-up collar. It's the Rider's isometric read (a navy rectangle among colorful passengers).
- **Hat:** a plain charcoal beanie. It also keeps the face in shadow from the isometric angle.
- **Bag:** a simple canvas cross-body bag, the same charcoal as the hat.
- **Face never shown.** In isometric: hat brim shadow, no features. In first-person: only hands and navy sleeves are visible.
- **Hands:** neutral, with no visible jewelry or marks.
- **No customization screen.**

## 4. What They Carry
| Item | Where | Interactable? | Notes |
|---|---|---|---|
| **Birthday cake** (boxed, lemon, "HAPPY BIRTHDAY JO" in blue icing) | Hands / lap | Set down, pick up, give | Takes both hands. States: **Intact**, **Squished** (hard brake while not held), **Sniffed** (Biscuit), **Left for Marcus** (set down beside the sleeping man at R5 and left there) |
| **Phone** | Coat pocket | "Use own phone" (P) | Dead from 11:14:00 unless charged |
| **Power bank** (with a built-in cable that fits every phone in the game) | Bag | Give a charge | **3 charges, +25% each.** A charge takes **30 s of the owner holding still near you** |
| **Tissues** (half a pack) | Pocket | Give | |
| **Pen** | Pocket | Give / use | For Kenji (his pen dies at 11:38) and Biscuit's latch |
| **Transit card** | Pocket | Tap when boarding | Part of the opening |
| **Pocket route map** | Leaflet holder by the rear door (free, **only one**) | Take, show, give | For Walter (S2) or the tourists (S6) |

**Pocket slots:** 3 (tissues and pen take two). The cake uses both hands; set it down to carry anything large.

## 5. Phone
- **Device:** plain, unremarkable, a plain dark case. **Nothing personal is visible** (no wallpaper photo, just a default gradient), to keep the blank slate.
- **If revived with the power bank:**
  - **Feed (Bayline):** "Overheard on the 12" live (a tip line about the rest of the bus).
  - **Camera:** 2× zoom, to read screens up to 4 m away. Pointing it at a Glancing or Present person costs Awkwardness and **Reputation** (§8).
  - **Messages from Jo:** "don't forget the cake!!! 🎂" (already received) · 11:33 "you close?" · 11:44 "we're at the big oak by the ferris wheel" · 11:49 "…you ok?" (if you're still on the bus)
  - **Maps:** the route, with your blue dot.
- **Using your own phone makes you Absorbed:** the view fills with your screen and the bus keeps going without you watching.

| Time | % | Event |
|---|---|---|
| 11:13:00 | 1% | Game starts; red battery icon |
| 11:14:00 | 0% | **Dies** as the bus pulls in |
| (if charged) | +25% per charge | Drains at Feed 0.8 %/min, Camera 1.6 %/min |

## 6. The Opening (11:13:00 – 11:15:00) **[DECIDED]**

The game begins **at the bus stop**, the only moment that isn't inside the bus. It ends when the doors close behind you.

| Time | Beat | Camera / control |
|---|---|---|
| 11:13:00 | **First-person at the Harbor Terminal shelter.** You're looking down at your phone: a feed scrolling (a dog video, a recipe, an ad). Gulls, harbor sounds. The cake box rests on the bench beside you. | First-person, look only |
| 11:13:20 | Jo's text slides in: "don't forget the cake!!! 🎂". A prompt suggests looking at the cake beside you. | |
| 11:13:40 | "1% battery" popup. In the distance, an engine. The **Route 12** sign glows on the approaching bus (visible over the top of your phone). | |
| 11:14:00 | **The phone dies.** The black screen reflects **the bus pulling in behind it**, doors hissing open. | The hook shot |
| 11:14:03 | Camera pulls up and out into the **isometric** view: the shelter, the bus at the curb, and a short queue of **Walter** (fumbling his phone), **Ruth** (laptop bag, big headphones, dog carrier), and, through the bus windows, one passenger already aboard: **Marcus**, asleep on the rear bench. Title card: **HEADS UP**. | Isometric; player control begins |
| 11:14:05–11:14:40 | The queue boards ahead of you. **Watch where they sit** (Walter → P2, Ruth → R1). This is a natural first lesson in watching people. Walter, on the step, turns to you: "Pardon me, young person, do you know about—" and then Tommy calls him in. As you tap your card, Tommy nods toward the back: "Let him sleep, yeah? He's alright." | Player picks up the cake and walks to the door |
| (player) | **Board:** tap your card at the validator (first interaction). Tommy: "Morning, boss. Tap there. Hold that cake level, it's a bumpy one." | |
| (player) | **Choose a seat.** Any empty seat. A soft highlight suggests a few good ones but doesn't insist. Standing is allowed. | |
| 11:15:00 | **Doors close. The bus pulls out.** The ride begins. | |

- **If the player hasn't boarded by 11:15:00:** Tommy waits: "You getting on, boss?" The bus won't leave without you during the opening, but **all ride times are fixed from 11:15:00 regardless**. The bus leaves when you board, up to 11:15:30 at most, and Tommy makes up the time.
- **Seat choice matters a little:** sitting near Walter teaches talking; sitting at the back puts you near Ruth and Marcus. Taking a seat that a later passenger would have chosen makes them pick another (authored fallbacks in each profile).

## 7. Body Schedule
Fully player-controlled after 11:14:03.

## 8. Reputation **[DECIDED: per person]**

The Rider has a **separate Reputation with each passenger**: how much *that person* trusts you this ride. It's different from **Awkwardness**, which is a short-term discomfort meter that rises and decays within seconds. **Reputation lasts the whole ride.**

| Range | Label | Effect on that person |
|---|---|---|
| +60 to +100 | **Ally** | Will act on your behalf: vouch for you to others, move seats when asked, help someone else you point them to |
| +30 to +59 | **Trusts you** | Accepts items, believes things they can't verify, shares private info (Zoe's clips, Lena's kit, Ruth's secret) |
| −29 to +29 | **Stranger** | Default (everyone starts at 0) |
| −30 to −59 | **Wary** | Angles their phone away, gives short answers, won't take items |
| −60 to −100 | **Done** | Won't engage for the rest of the ride |

**Changes (defaults; each profile tunes them):**
| Event | Change |
|---|---|
| Helping them (solving part of their problem) | +20 to +40 |
| Being honest about something you saw on their phone | +10 |
| A good conversation (a topic they care about) | +5 to +10 |
| Small kindnesses (returning a dropped item, a battery warning) | +10 |
| Caught peeking at their screen | −20 |
| A cover story they catch | −30 |
| Pointing your camera at them (revived phone) | −15 |
| Ignoring a direct request for help (e.g. Walter asks and you walk away) | −5 |
| Touching their stuff without asking | −15 |

**Word of mouth:** when someone **Present** sees you help or snoop on another passenger, their Reputation with you shifts by **25%** of that change. Ruth's posts about you shift Reputation with everyone who reads the feed (Zoe, Priya, Sam) by ±10.

**Reputation in the UI:** never shown as numbers. Each **People** page in the notebook shows a small hand-drawn face that changes (frown, neutral, small smile, big smile), and NPC body language reflects it (eye contact, turning toward you).

**Reputation in endings:** a story's **full ending needs its owner at Ally** (spec §5.9, §10). Ally takes 8–12 minutes with one person, so a ride fits about one. That choice of who is the game's real decision.

## 9. Inner Voice (minimal, neutral)
Short italic lines that **observe** without characterizing:
- 11:14:00 (the phone dies): *"…Great."*
- On boarding: *"Fairgrounds. Eleven forty-eight."*
- First time switching to isometric after sitting: *"Everyone's on their phone."*
- First problem found: *"Should I say something?"*
- 11:47:00: *"Fairgrounds is next."*
- Past Fairgrounds: *"Missed it."*

## 10. Observations (self)
| ID | What | When |
|---|---|---|
| RDR-O01 | Your phone died. | 11:14:00 |
| RDR-O02 | The cake says HAPPY BIRTHDAY JO. | any |
| RDR-O03 | The power bank has 3 charges. | any |
| RDR-O04 | Your stop is Fairgrounds, 11:48. | on boarding |

## 11. Outcomes
- **The cake postcard:** Intact: *"Jo loved it."* · Squished: *"It was the thought that counts."* · Sniffed: *"Nobody needs to know."* · Left for Marcus: *"You arrived empty-handed. Jo understood when you told her why."*
- **The phone postcard:** never charged: *"You didn't check your phone until 3 PM. You didn't miss anything."* · Used a lot: *"You saw everything. Mostly through a screen."*

## 12. Relationships
- **Jo:** the friend at the picnic (offscreen, a name only).
- **Everyone on the bus:** strangers, with Reputation 0.

## 13. Animation & Audio
- **First-person hands:** hold the phone, hold the cake, tap the card, give, point (Show), tap a shoulder, hold the power bank, pick up from the floor, hold a pole.
- **Isometric:** walk (careful with the cake), hurry, sit, stand, stumble (cake wobble), lean to look.
- **Audio:** footsteps (shelter pavement, then the bus's rubber floor), coat rustle, cake box creak, power bank click, the card validator chirp.

## 14. Open Questions
1. Power bank: 3 fixed charges (current), or a ~75% pool to split freely?
2. Should the friend stay named (**Jo**, on the cake and in texts), or become fully anonymous ("HAPPY BIRTHDAY!")?

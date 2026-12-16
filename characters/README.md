# Characters: Index & Profile Template

Each character on Route 12 has a dedicated profile. **Profiles are the source of truth.** If a profile disagrees with `GAME_SPEC.md`, either fix the spec or flag it in the profile's Open Questions.

## Roster

| # | Profile | Seat | Boards | Exits | Phone | Battery |
|---|---|---|---|---|---|---|
| 00 | [The Rider](00_the_rider.md) (you) | Player's choice | Harbor Terminal (the opening, 11:14) | Your choice | Dead | 1% → **dies 11:14:00** |
| 01 | [Tommy](01_tommy.md), driver | Driver | — | — | Off, in his bag | 100% |
| 02 | [Walter Finch](02_walter_finch.md) | P2 | Harbor Terminal | Molen St 11:38 (if helped) | Big-font flip phone | 88% → 84% |
| 03 | [Ruth Abernathy](03_ruth_abernathy.md), programmer | R1 | Harbor Terminal | Greenway Vets 11:40 | Laptop + phone | Laptop 71% → 55%; phone 64% → 58% |
| 04 | [Biscuit](04_biscuit.md) (dog) | Carrier, R1 | Harbor Terminal | Greenway Vets 11:40 | — | — |
| 05 | [Marcus Reyes](05_marcus_reyes.md), asleep | R5 | Already aboard (asleep) | Never (Tommy wakes him after Hilltop) | Dead, in his pocket (no glow) | 0% (+25% if charged) |
| 07 | [Ama Boateng](07_ama_boateng.md) | 3A | Library Square 11:20 | Arts District 11:42:30 / Commerce Plaza 11:45 | Video | 23% → **dies 11:38:10** |
| 08 | [Lena Varga](08_lena_varga.md) | 7A | Mill Street 11:23:30 | Arts District 11:42:30 | Video call | 41% → 14% |
| 09 | [Zoe Park](09_zoe_park.md) | 12B | Mill Street 11:23:30 | Fairgrounds 11:48 | Video on speaker | 57% → 18% |
| 10 | [Kenji Mori](10_kenji_mori.md) | 11A | University 11:26 | City Hall Annex 11:51 | Notes | 72% → 58% |
| 11 | [Priya Shah](11_priya_shah.md) | 4B | Library Square 11:20 | Hillcrest 11:54 | Spark | 48% → 36% |
| 12 | [Sam Okonkwo](12_sam_okonkwo.md) | 16A | University 11:26 | Hillcrest 11:54 | Spark | 15% → **dies 11:46:40** |
| 13 | [Hugo & Inès Moreau](13_hugo_and_ines_moreau.md) | 9B / 10B | Old Town Hall 11:29 | Central Station 11:32 (if helped) | Maps / Translate | Hugo 9% → **dies 11:31:05**; Inès 62% → 38% |
| 15 | [Diane Okafor](15_diane_okafor.md) | 17B | Central Station 11:32 | City Hall Annex 11:51 | Messages, privacy filter | 94% → 90% |

## Battery overview (the whole bus)

```
Time        11:15  11:20  11:25  11:30  11:35  11:40  11:45  11:50  11:55
Rider     ✕ 11:14 (dies at the stop; dead unless charged)
Hugo                          [9%]─✕ 11:31:05
Ama               [23%]──────────────────✕ 11:38:10
Sam                     [15%]──────────────────────✕ 11:46:40
Marcus      ✕ dead all ride (0%) unless charged
Lena                [41%]────────────────────── 14% (exits)
Zoe                 [57%]──────────────────────────── 18% (exits)
Inès                          [62%]──────────────────────────── 38%
Priya             [48%]──────────────────────────────────── 36%
Kenji                   [72%]──────────────────────────── 58%
Ruth (lap)  [71%]────────────────────────── 55% (exits)
Walter      [88%]──────────────────── 84% (exits)
Okafor                           [94%]──────────────── 90%
```
Three phones die during the ride if nobody intervenes (Hugo, Ama, Sam), on top of the Rider's at the stop and Marcus's, which is already dead. Each death is a **Heads-Up moment for one person**: a chance and sometimes a crisis.

## Shared conventions

- **Times** are RideClock clock times (`HH:MM:SS`). The opening (at the stop) runs 11:13:00 → 11:15:00; the ride runs 11:15:00 → 11:58:00.
- **Reputation:** each passenger's trust in the Rider, −100 to +100 (spec §5.9). Each profile has a Reputation section with its own tuning.
- **Cut in v0.4:** Theo (06) and Dev (14), with stories S3 and S7. Their profiles, and the old dad version of Marcus, are kept in [`_cut/`](_cut/). Numbers and story IDs are **not** reused, so references stay stable.
- **Seats** follow the seat map in `GAME_SPEC.md` §3.3.
- **Observation IDs:** `<CHAR>-O##` (e.g. `AMA-O03`). **Phone screen observations:** `<CHAR>-S##`.
- **Attention states:** Absorbed / Glancing / Present / Asleep (spec §5.2).
- **Awkwardness:** 0–100. Thresholds at 40 (Guarded), 70 (Avoidant), 100 (Done) (spec §5.7).
- **Glow colors:** Messages blue · Mail white · Maps green · Feed orange · Video purple · Games pink · Spark red · Translate teal · Notes yellow · Photos/Camera warm white · **Laptop cool white (large)**.
- **No real brands.** All apps, shops, and companies are fictional.

---

## Profile Template

Copy this for a new character.

```markdown
# <NAME>, <one-line role>

## 1. At a Glance
| Field | Value |
|---|---|
| Full name / nickname | |
| Age / pronouns | |
| Occupation | |
| Seat(s) | |
| Boards / exits | |
| Story | |
| Attention at start | |
| Phone / glow | |
| Battery | start → end/death |
| Voice | |
| In one sentence | |

## 2. Who They Are
### Backstory
### Personality (5 adjectives + why)
### Values / Fears
### Quirks & habits
### Today: what they WANT vs what they NEED

## 3. Look (art notes)
- Silhouette (as read from isometric):
- Build / height:
- Hair / face:
- Clothing (with colors):
- Accessories:
- Expression set (8–12):
- Idle posture:

## 4. What They Carry
| Item | Where | Interactable? | Notes |

## 5. Phone
### 5.1 Device (model look, case, cracks, stickers, font size, brightness, DND, privacy filter)
### 5.2 Lock screen & home screen (wallpaper, widgets, app grid)
### 5.3 Apps & content (per app: what's in it)
### 5.4 Contacts & threads (who, nickname in phone, last messages)
### 5.5 Battery curve (table of time → %; thresholds; low-power behavior)

## 6. Phone Timeline (second by second)
| Time | Beat | Screen content | Readable from | Obs ID |

## 7. Body Schedule
| Time | Location / pose | Action / animation | Speech (loudness) |

## 8. Attention, Awkwardness & Reputation
- Start state, transitions, Heads-Up reactions
- Reputation: starting value, what raises/lowers it for this person (beyond the defaults), what unlocks at Trusts you (+30) and Ally (+60)
- Awkwardness gain multipliers, decay, special rules
- Peek tolerance, dark frames (times)

## 9. Conversation
- Voice & verbal tics
- Opening lines (by attention state)
- Topics unlocked by Ideas
- Honesty reaction
- Brush-off lines
- Sample lines (20+)

## 10. Observations
| ID | What | When | Where / view | Feeds Problem/Idea |

## 11. Story Role & Outcomes
- Problem / Becomes / Solutions / Deadline
- Small help (any Reputation) vs Full ending (needs Ally; which ending E#, and what makes it cost 12–18 min)
- Postcards (each variant)

## 12. Relationships (to every other passenger, even "none")

## 13. Secrets & Easter Eggs

## 14. Animation & Audio List

## 15. Open Questions
```

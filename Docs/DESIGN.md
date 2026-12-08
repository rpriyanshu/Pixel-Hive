# Design Notes

## 1. Reference game teardown


### 1. One-line pitch
Tap colored boxes of ants in the right order. Each ant carries away one matching pixel of a pixel-art picture.
Clear the whole picture without filling up your 5 waiting slots.

### 2. Screen layout (portrait), top to bottom
| Zone | Contents |
|---|---|
| HUD | Settings gear (top-left), "Level:N" tag, coin counter with "+" (top-right) |
| Picture | Square pixel-art board (~30×30 cells at L9/L10) inside a decorative frame (a white bunny/cat head) |
| Dirt area | **Ant hole** (anthill) in the center, where ants drop off the pixels |
| Extra slots | 2 locked tiles marked "Unlock" with a video icon (rewarded ad gives an extra slot) |
| Slot row | **5 waiting slots** |
| Box grid | **5 columns** of colored ant boxes. Each box shows an ant icon and a number (its ant count) |
| Booster bar | Add Slot · Speed · Free Pick · Shuffle (unlocks at L10) |

### 3. Core rules (verified)
1. **Only the front box** (top) of each column can be tapped. Tapping it moves it to the **first empty slot**.
   The column shifts up.
2. A box in a slot sends ants out **one at a time**, and its number counts down. Ants walk out the side nearest
   their slot (left slots go left, right slots go right), climb to the picture, each grabs **one pixel of the
   box's color**, and carries it down into the ant hole. A pixel is reserved/removed when it is picked.
3. **Exposure rule.** Ants enter from the **bottom edge** of the picture. A pixel can be taken only if it is
   4-adjacent to an already-eaten cell (the bottom row counts as adjacent to the outside).
   The picture erodes upward like a cave. Islands left inside the eaten area stay takeable.
   Outlines (black) wall off the colors inside them until the outline itself gets eaten.
4. **Blocking.** If a slotted box has no reachable pixel of its color, it **waits** with its leftover count
   (e.g. "1", "12", "25"). It keeps holding the slot until a later box exposes more of that color.
   Then it resumes automatically. Several boxes work **at the same time**.
5. The box disappears from its slot when its count reaches 0. **Slots do not compact:** each box stays at its slot index.
6. **Win:** every pixel has been eaten. The Victory screen gives coins (40 at L9).
7. **Lose:** all 5 slots are occupied and none can make progress, which shows a "Slots Full" bubble and then the Revive popup.
8. **Mystery box:** a purple box with "?" marks. It shows its real color/count only when it reaches the front of its column.
9. Levels are **hand-authored and deterministic**: Restart gives the identical layout. Total pixel count across a
   level's boxes = pixels in the picture, so each color's box counts add up to that color's pixel count.
10. Columns have **uneven depth** (3–6 boxes). A column can become empty.

### 4. Level data observed
- L9 (cake): about 9 colors. Box sizes 18–33. About 26 boxes.
- L10 (hamster with corn): about 14 colors (two oranges, peach, salmon, maroon, mauve, crimson, red, yellow,
  2 greens, teal, blue, purple, black, white). Box sizes **3–40**. About 35 boxes. This is a difficulty spike, because it is the
  first level where Shuffle is available.
- Difficulty levers: number of colors, enclosed regions (outlines), deep columns hiding needed colors,
  small "trap" boxes of colors that are buried, mystery boxes.

### 5. Boosters
| Booster | Effect | Supply observed |
|---|---|---|
| **Add Slot** | Adds a 6th slot | Rewarded video |
| **Speed** | Ants move much faster. It is a **real-time timer** (~5 min) that keeps counting across levels | Had 1, then video |
| **Free Pick** | Overlay "Tap to activate a box" **reveals the whole grid** (every column, arrows showing flow) and lets you take **any** box. Has a Cancel button | Had 1, then video |
| **Shuffle** | Randomly re-deals the remaining grid boxes across the columns | Unlocked after L9 ("Item Unlocked: Rearrange your ant lineup"), 1 free, then video |
| Unlock tiles (×2) | Extra slots via ad | Video |

### 6. Fail / revive flow
- "Slots Full" speech bubble (mascot: a chick with glasses).
- **Revive popup**: mini-snapshot of the board, "Revive & Add Slot (reshuffles into the best layout)",
  costs **900 coins** or a **video**. Has an X button and "Hold to view level" (peek at the board).
- Below it is an IAP upsell, "Continue Pack ₹599": 3500 coins plus Add Slot ×2, Free Pick ×2, Shuffle ×2.
- Closing the popup shows **Defeat** (crying chick), with Home and Restart.

### 7. Economy and meta
- Coins: 320 at L9, then +40 on the win. "Claim 2x" on Victory is a video.
- **Gallery**: every completed picture is collected ("Unlocked 9/2359"). Pictures for L1–9: watermelon, strawberry,
  black cat, corgi, husky, white cat, pharaoh, pig, cake. L1 is tiny (tutorial).
- **Collect**: 36 collectible ant characters shown as silhouettes ("Collected 0/36"). The unlock rule was not seen.
- **Skins**: the ant (in use) and a bee (locked, unlocked by 1 video). The skin changes the carrier creature.
- Achievements button (not opened). Avatar/profile icon top-left.
- **Settings** (pauses the game): Music / SFX / Haptics toggles, Restart, Resume, Home, **Skip Level** (video),
  Privacy policy, Feedback, User Agreement, Restore Purchases. Version tag "V1.8".

### 8. Feel / juice
- Ants are little 3D-style sprites that wobble as they walk in a conga line, holding the pixel cube above their head.
- The hole puffs (dust/sparkle in the color) on each delivery. A box tapped into a slot pops and lands there.
- The main menu is a 3D forest scene with a big ant holding an orange cube.

### 9. Design observations (for the interview discussion)
- The real skill is **exposure reading**: never slot a color you can't feed in bulk. The lose state is a slow
  clog, not a timer, so the game stays relaxing but punishing.
- Weak spots in the original:
  1. Exposure is hard to read on a 30×30 board. **Highlighting takeable pixels of the color of the box you are
     about to tap** (on press-and-hold) would cut frustration.
  2. Box counts in the front row don't tell you how many matching pixels are exposed. A small
     "exposed / needed" hint, or a warning tint when a box would block, could be the "logical" improvement.
  3. Free Pick's whole-grid view is valuable information that's locked behind a booster. A cheap "peek" is an option.
  4. L10 jumps from about 9 to about 14 colors at once. A solver could tune the curve.
- **Solver/validator** for authoring: simulate greedy and search-based play over the box order to verify a
  level can be won with 5 slots, and score it (dead-end ratio, minimum slots needed).
- **Level pipeline**: PNG to palette quantization to the board, then split each color's pixel count into boxes
  (sizes 3–40), then distribute them into 5 columns with ordering constraints that the solver checks.

## 2. Pixel Hive level report (generated)

Levels are ordered by measured difficulty, so every level is harder than the one before (target: ~15% fewer wins per level).

| # | Name | Size | Colors | Boxes | Mystery | Greedy win rate | Solver nodes |
|---|---|---|---|---|---|---|---|
| 1 | Heart | 9x9 | 4 | 9 | 0 | 1.00 (target 1.00) | 9 |
| 2 | Apple | 11x11 | 6 | 11 | 0 | 1.00 (target 1.00) | 11 |
| 3 | Mushroom | 24x24 | 6 | 42 | 0 | 0.94 (target 0.85) | 42 |
| 4 | Lucky Star | 30x28 | 4 | 36 | 3 | 0.92 (target 0.72) | 36 |
| 5 | Ice Cream | 26x28 | 8 | 41 | 0 | 0.79 (target 0.61) | 41 |
| 6 | Flower | 28x30 | 6 | 32 | 3 | 0.76 (target 0.52) | 32 |
| 7 | Cottage | 30x32 | 8 | 30 | 3 | 0.54 (target 0.44) | 31 |
| 8 | Goldfish | 30x24 | 7 | 33 | 2 | 0.45 (target 0.38) | 36 |
| 9 | Cherries | 30x30 | 6 | 35 | 4 | 0.35 (target 0.32) | 35 |
| 10 | Cupcake | 32x32 | 8 | 38 | 4 | 0.33 (target 0.27) | 43 |
| 11 | Busy Bee | 36x34 | 5 | 36 | 6 | 0.26 (target 0.23) | 36 |
| 12 | Watermelon | 36x30 | 7 | 30 | 6 | 0.24 (target 0.20) | 33 |
| 13 | Sunny Day | 32x32 | 5 | 35 | 5 | 0.24 (target 0.17) | 38 |
| 14 | Sailboat | 38x36 | 8 | 31 | 7 | 0.16 (target 0.14) | 33 |
| 15 | Castle | 44x40 | 7 | 33 | 11 | 0.12 (target 0.12) | 36 |
| 16 | Sushi | 40x42 | 9 | 35 | 10 | 0.12 (target 0.10) | 35 |
| 17 | Rocket | 34x36 | 8 | 35 | 5 | 0.11 (target 0.09) | 40 |
| 18 | Owl | 38x38 | 8 | 35 | 8 | 0.09 (target 0.07) | 39 |
| 19 | Butterfly | 44x36 | 7 | 33 | 11 | 0.08 (target 0.06) | 61 |
| 20 | Cactus | 38x38 | 6 | 30 | 7 | 0.07 (target 0.05) | 34 |
| 21 | Snowy Pine | 34x36 | 6 | 34 | 5 | 0.07 (target 0.05) | 67 |
| 22 | Donut | 40x36 | 8 | 32 | 8 | 0.07 (target 0.04) | 39 |
| 23 | Treasure | 44x40 | 6 | 33 | 12 | 0.07 (target 0.03) | 36 |
| 24 | Balloon | 38x38 | 8 | 33 | 8 | 0.05 (target 0.03) | 39 |
| 25 | Snowman | 40x42 | 6 | 35 | 10 | 0.04 (target 0.02) | 44 |
| 26 | Lighthouse | 40x42 | 10 | 37 | 9 | 0.04 (target 0.02) | 41 |
| 27 | The Hive | 48x44 | 6 | 41 | 13 | 0.04 (target 0.02) | 51 |
| 28 | Frog | 40x36 | 7 | 29 | 9 | 0.03 (target 0.02) | 33 |
| 29 | Parrot | 42x44 | 9 | 40 | 10 | 0.01 (target 0.02) | 95 |
| 30 | Big Heart | 48x48 | 5 | 43 | 12 | 0.00 (target 0.02) | 56 |

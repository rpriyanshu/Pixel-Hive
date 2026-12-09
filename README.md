# Pixel Hive

A small pixel-art puzzle game for Android, made in Unity 6 (6000.2).

Every level is a pixel picture. Tap a crate of bees and it goes into one of the waiting slots, then its bees fly out one by one, grab a pixel of their colour and carry it back to the hive. Clear the whole picture to win.

The catch is that bees can only reach pixels on the bottom edge or touching a spot that's already been eaten, so the picture gets eaten from the bottom up. If you put a crate in a slot before its colour is reachable, it just sits there sleeping. Fill all 5 slots with sleeping crates and the hive is full, you lose.

![Levels](Docs/levels_preview.png)

## How to play
- Only the front crate in each column can be tapped.
- Press and hold any crate to see which of its pixels the bees can reach right now.
- Crates with a "?" are mystery crates, their colour shows when they reach the front.
- You get 1 to 3 stars depending on how many boosters you used.
- Finished pictures go into the Gallery.

Boosters unlock as you go (you start with 2 of each and win more by finishing levels):
- Add Slot (level 3) - one extra slot for the level, also offered when you lose
- Speed (level 4) - bees fly faster for 60 seconds
- Free Pick (level 6) - take any crate, not just the front one
- Shuffle (level 8) - reshuffles the crates, never into a layout you can't win

There are 30 levels and they get harder as you go.

## Running it
Open the folder in Unity Hub (Unity 6000.2 with Android Build Support), open `Assets/Scenes/Main.unity` and press Play.

To build the APK use **Pixel Hive > Build Android APK**, it ends up in `Builds/PixelHive.apk`.

If you want to try later levels quickly, go to Settings on the main menu and turn on "Demo: unlock all", then pick any level from Levels.

Font is Lilita One (SIL Open Font License).

# Globle 0.2 devlog

<!--
Yayına hazır (2026-12-07). 0.1 = 2026-12-01 WebGL sürümü (şanslı beşgen ile). Dil İngilizce (itch oyuncuları için).
Yayından önce: WebGL build'inde paylaşım (pano) ve telefonda dokunma denenmeli.
-->

## Globle 0.2: the Daily Planet, the Star Tile, and a lot of polish

Hi everyone! Version 0.1 went out last week, and thank you to everyone who played and sent thoughts. Version 0.2 is a big one:
a new way to play every day, a new kind of tile, and many small things that make the planet nicer to build on.

### New: Daily Planet 🌍

Every day there is one Daily Planet, and **everyone gets the same deck**. Play it from the main menu once you've covered
Globle 1.

- Your best score of the day is kept, and the menu shows it.
- Play on consecutive days to build a **streak**.
- Daily games don't touch your normal high scores or unlocks, so you can play them as much as you like.
- A new day starts at midnight UTC.

### New: Share your planet 🟦🟨🟥🟩

At the end of a game, **Share result** copies a small card you can paste anywhere:

```
Globle daily Dec 3 · 4210
🟦🟦🟦🟦🟨🟨🟨🟨🟥🟥
🟥🟥🟩🟩🟩⬜⬜⬜⬜⬛
Planet 91/96 · Quests 7
Streak 3 days
```

The colored squares are your planet's colors, so every result looks a little different. The same squares now appear in the
game-over box.

### New: the Star Tile ⭐

The lucky pentagon from 0.1 is gone. In its place comes the **Star Tile**, which shows up about once every 20 tiles:

- It **fits anywhere**, next to any colors and any Line.
- Its empty sides **wait for a color**: whatever you place next to it later, the star takes that color.
- Colors run through it, so it can join two patches of the same color.
- It **never breaks a quest**. If a star closes a patch, the quest counts as done.
- When a star takes a new color it **sparkles**, with a little chime of its own.

### New: Planet Chain 🪐

An endless way to play. Start on Globle 1; when you cover a planet, **jump to the next, bigger one**, taking your leftover
tiles with you. Every new planet also brings its own deck, and your score keeps adding up. After Globle 4 the planets stay
big and the chain goes on until your tiles run out.

Each planet in the chain has **its own mood**: peach dawn, mint, rose dusk, sky and sand. The background, the planet and
even the menus change color as you travel. Your best chain total gets its own high score.

### All four planets are open

Globle 3 (216 cells) and Globle 4 (384 cells) are now part of the game. Cover a planet to unlock the next one.

### New: Achievements 🏆

Twelve small goals to chase, from **First steps** to **Giant** (cover all of Globle 4). Some ask for a great game, like eight
quests or fifteen perfect placements in one run; others for a habit, like playing the Daily Planet three days in a row.
New achievements pop up on the game-over screen, and **High scores → Achievements** shows the full list.

### Quality of life

- **Undo up to three moves** (Z or the Undo button), not just the last one.
- **Your tile stays in view.** When the pointer leaves the planet, the tile in your hand waits on its last spot instead of
  disappearing.
- **New shortcuts:** X skips a tile, M turns the sound off and on, F toggles fullscreen.
- **Controls card** in the pause menu lists every key and mouse button in one place.

### Play on your phone 📱

Globle now understands touch: **tap a spot** to try your tile there, **tap it again** to place it. Drag to turn the planet,
pinch to zoom, and use the new **Rotate** button. Buttons are easier to hit with a finger, too. Hold your phone **sideways**: the game is made for a wide screen.

### A clearer first game

The tutorial was a bit much, so the first game is calmer now:

- The very first lesson tells you the goal: **cover the whole planet before your tiles run out**.
- Lessons are short and written big, one idea at a time.
- While you learn, the screen shows only what you need; the skip button and the next tiles appear once you're done.
- No Star Tiles until you finish the lessons, and you get **5 bonus tiles** for finishing them.

### Easier to use

- **A "?" button** next to Undo opens the controls card in the middle of a game; Back takes you straight back to your planet.
- **Picking a planet is quicker.** The planet button in the menu has arrows on both sides: click the left or right half, or
  press the arrow keys. If the next planet is still locked, it tells you how to open it.
- **A warning when tiles run low:** "3 tiles left", then "Last tile!".
- **The Daily Planet tells you when the next one arrives**, both on the menu button and at the end of the game.
- **A calmer end-of-game box.** Your score and result stand out, the details are softer, and the main button (New game,
  Next planet, Try again) is big and dark, with the others in a smaller row below it.
- **Missed your first planet?** The button now says "Try again" and gives you a short tip.
- **Settings are simpler:** one "Motion" switch (Full, Reduced, Off) and clearer names for the other options.
- **Buttons feel more alive:** they press down when you click them, and menus slide in gently. (Off with Motion set to
  Reduced or Off.)
- **The Undo button counts down:** "Undo 3", "Undo 2"... so you always know how many steps you can take back.
- **Look at your planet when the game ends.** Press "View planet" (or V): the box steps aside, the planet turns slowly,
  and you can drag it around. "Back to results" brings the box back.
- **Lost your spot?** Press C and the camera flies back to the last tile you placed.
- **Rest the pointer on a placed tile** to see its biggest patch: "Square patch · 6 sides · 4 open".
- **A gentle nudge when you're stuck:** hold a tile for 20 seconds and a small arrow points at a good spot. Once per
  tile, and off when Hints are off.
- **New Stats page** (High scores > Stats): games played, planets covered, tiles placed, quests, perfect fits, your
  biggest patch, longest Line and best daily streak.
- **Game UI size: Large** in Settings makes the in-game HUD bigger for phones and small windows.
- **Play with the keyboard:** Tab and Shift+Tab move your tile through the free spots, Enter or Space places it.
- **The game pauses itself** when you switch tabs or windows, and the sound waits for you.

### Polish

- **See your points before you place.** A small "+12" label floats next to the tile in your hand.
- **A little recap at the end of each game:** your biggest color patch, longest Line and number of perfect placements.
- **Clearer tile borders.** Tiles in a color patch now have a thin white line between them, and white areas get a soft lilac
  line, so you can always see where one tile ends.
- **No more gaps.** Tiles meet edge to edge all around the planet; open edges glow softly instead of showing a crack.
- **Lines stay unbroken** where they cross from one tile to the next.
- The outline of the spot under your tile no longer doubles up with the tile's own edge lines.

### Sound

- **A rising chime when you close a patch.** The bigger the patch, the higher it sings.
- **New music: Komposition III**, a slow, calm loop that plays on the Daily Planet and in the Planet Chain.
- A new sparkle for the Star Tile.

### Balance

- Deck sizes were re-tuned for the Star Tile: **Globle 1: 20 tiles, Globle 2: 46, Globle 3: 94, Globle 4: 165**. Each planet is a
  little harder than the one before.
- The new decks keep the planets about as hard as before, but a bad start no longer ends a Globle 2 game as early.
- Because the rules changed, games saved in 0.1 can't be continued, and 0.2 starts a fresh high-score table. Your unlocked
  planets stay unlocked.

### Fixes

- Fixed a thin crack that could show through a Line where it crossed between two tiles.

Thanks for playing, and see you on today's Daily Planet!

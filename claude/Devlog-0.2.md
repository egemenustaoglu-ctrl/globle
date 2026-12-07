# Globle 0.2 devlog (taslak)

<!--
Taslak: her madde bittikçe güncellenir. "[ ]" işaretli bölümler henüz oyunda değil; yayından önce ya tamamlanır ya silinir.
0.1 = 2026-12-01 WebGL sürümü (şanslı beşgen ile). Dil İngilizce (itch oyuncuları için).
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

### [ ] New: Globle 4 and Endless mode

### [ ] New: Achievements

### [ ] Quality of life

<!-- Kısayollar ve kontrol kartı, el hep görünür, çok adımlı geri alma. -->

### Polish

- **Clearer tile borders.** Tiles in a color patch now have a thin white line between them, and white areas get a soft lilac
  line, so you can always see where one tile ends.
- **No more gaps.** Tiles meet edge to edge all around the planet; open edges glow softly instead of showing a crack.
- **Lines stay unbroken** where they cross from one tile to the next.
<!-- [ ] Yıldız karo anı, puan önizlemesi, oyun sonu özeti, mobil dokunma, ses ve müzik bittikçe buraya. -->

### Balance

- Deck sizes were re-tuned for the Star Tile: **Globle 1: 20 tiles, Globle 2: 46, Globle 3: 94**.
- The new decks keep the planets about as hard as before, but a bad start no longer ends a Globle 2 game as early.
- Because the rules changed, games saved in 0.1 can't be continued, and 0.2 starts a fresh high-score table. Your unlocked
  planets stay unlocked.

### Fixes

- Fixed a thin crack that could show through a Line where it crossed between two tiles.

Thanks for playing, and see you on today's Daily Planet!

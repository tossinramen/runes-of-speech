# Runes of Speech

A single-player, 16-bit style RPG for learning languages. Spanish first; Japanese and Korean planned.
You arrive in the village of Valdeluz knowing no Spanish. Someone stole the valley's words, and every
word you learn helps bring them back. You learn by playing: quests send you to mini-games that each
practise one lesson, and ten bosses in La Ciudadela del Sol test what you've learned.

Made in **Unity 2022.3** (2D, everything built from code). Open the project, open the main scene, press Play
(details in [Docs/04_UNITY_SETUP.md](Docs/04_UNITY_SETUP.md)).

## The docs

| File | What's in it |
|---|---|
| **[Docs/GAME_GUIDE.md](Docs/GAME_GUIDE.md)** | **Everything in the game right now**: controls, stats, skills, every activity, buildings, people, prices, weapons, XP tables, the dungeon, magic, quests |
| **[Docs/QUEST_LIST.md](Docs/QUEST_LIST.md)** | The learning path: the lessons in order (U00 alphabet → U24 subjunctive), every quest in play order with what it teaches, and how each skill goes up |
| **[Docs/PLANNER.md](Docs/PLANNER.md)** | The to-do list (finished tasks are struck through and moved to Done) |
| [Docs/EXPANSION_PLAN.md](Docs/EXPANSION_PLAN.md) | The plan for the current stage: curriculum, activities, zones, the 124 planned quests |
| [Docs/STORY.md](Docs/STORY.md) | The storyline |
| [Docs/02_GAME_DESIGN.md](Docs/02_GAME_DESIGN.md) | The original game design |
| [Docs/03_LANGUAGE_DATA.md](Docs/03_LANGUAGE_DATA.md) | Where the Spanish words and sentences come from |
| [Docs/04_UNITY_SETUP.md](Docs/04_UNITY_SETUP.md) | Opening the project in Unity |
| [Docs/01_NAME_IDEAS.md](Docs/01_NAME_IDEAS.md), [Docs/05_TODO.md](Docs/05_TODO.md) | Early notes (name ideas, the first to-do list) |

## What's in the game

- **Valdeluz**: a big village map (plaza, over 20 buildings you can walk into, farm, pond, river, forest,
  lake, wheat fields, hills) with 40+ people to talk to. Hold the left mouse button on anything to read its Spanish name.
- **34 activities**, each practising a lesson: the alphabet, archery, fishing, mining, bingo, pairs, ¿El o la?,
  ¿Ser o estar?, ¿Tú o usted?, the verb forge, the detective, the library, the word of the day, the kitchen, the
  apothecary, the tailor, the mural, haggling, the clock, the gym, liar's dice, rune cards, Simon says, hide and seek,
  the post round, the town crier and more. Every game shows its rules first and a "game over" card at the end.
- **Quests, WoW style**: ! and ? over people's heads, a tracker under the minimap, a dotted line on the maps to where
  you need to go, 74 story quests and 4 daily quests a day.
- **La Ciudadela del Sol**: ten boss floors, turn-based battles where every move is a Spanish question.
- **18 skills** (6 language, 12 life skills), character levels, gear, weapons, armour, magic (K), enchanting, farming,
  pets, potions and cooking.
- **Spanish**: 21,077 words and 48,640 sentences across 21 topics and 5 levels, with spoken audio
  (5,600 recorded clips, plus the Windows Spanish voice for everything else).
- All the pixel art is drawn by the Python scripts in `Tools/art/`, and the music by `Tools/audio/`.

## Controls

All keys can be changed in **Esc → Opciones (Options)**. The full list is in the
[guide](Docs/GAME_GUIDE.md#controls).

| Key | Action |
|---|---|
| WASD / arrows | Walk (Ctrl: run, Shift: crouch, Space: jump) |
| E | Talk, go through doors, shop, fish, sit, sleep |
| Hold left click | Read the Spanish name of anything |
| Right click | Attack, or chop a tree |
| B / U / L / M / K / J | Bag / Profile / Lessons / Map / Spellbook / Quest log |
| 1–6 | Cast the spell in that slot (the bar above the XP bar; the bag slots are on its left) |
| Enter | Chat |
| Globe button | Show the English on any window, sign or dialogue |
| Speaker button | Hear it aloud |
| Esc | Menu: Resume, Options, Exit Game |

## Saves and testing

- Progress saves every 30 seconds, on Exit Game and when the game closes. It lives in
  `%USERPROFILE%\AppData\LocalLow\DefaultCompany\llg\save.json`. Your character (name and look) is in `profile.json`.
- **To start over**, stop the game and put an empty file called `reset.flag` in that folder. On the next Play the
  save is backed up (as `save_backup_reset.json`) and you start fresh, with the same character.
- **Test mode**: set `GiveTestMoney = true` in `Assets/Scripts/Core/GameConfig.cs` to start every load at level 500
  with 1m gold and 1m Lexa (it's off by default).

## Rebuilding generated files

| Command | Rebuilds |
|---|---|
| `python Tools/art/generate_village.py` | The village map, buildings and rooms |
| `python Tools/art/generate_characters.py` | The character sprites (all directions and walk frames) |
| `python Tools/art/preview_character.py out.png` | A picture of the default character from every side |
| `python Tools/list_quests.py` | `Docs/QUEST_LIST.md` from the quests in the code |
| `python Tools/data/build_spanish_pack.py` | The Spanish word pack, after editing the word lists |
| `python Tools/data/import_deck.py deck.apkg` | Adds an Anki deck or spreadsheet of words |

## Credits

Fonts: "Jersey 10" and "Jersey 20" (Sarah Cadigan-Fried), used for all text, under the SIL Open Font
License (see `Assets/Resources/Fonts/Jersey-OFL.txt`). "Jacquard 12" (Sarah Cadigan-Fried) and "DotGothic16"
(Fontworks) are also in the project, under the same licence. Keep these credits if you release the game.

Music: "lofi_village" is original, composed by `Tools/audio/generate_music.py` for this project,
so there are no licence restrictions. Replace `Assets/Resources/Audio/lofi_village.wav` with any
track (same name) to change it.

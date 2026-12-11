# Runes of Speech — Game Guide (what exists right now)

A reference of everything currently in the game. Updated: 12 Nov 2026.
For ideas and the to-do list, see [PLANNER.md](PLANNER.md).

Contents: [Basics](#basics) · [Controls](#controls) · [Stats & XP](#stats--xp) · [Skills](#skills) ·
[Lessons & language](#lessons--language) · [Activities](#activities) · [World & places](#world--places) ·
[Buildings](#buildings) · [People](#people-npcs) · [Animals & monsters](#animals--monsters) ·
[Items](#items) · [Weapons](#weapons) · [Armour & gear](#armour--gear) · [Not built yet](#not-built-yet)

---

## Basics

| | |
|---|---|
| Name | **Runes of Speech** |
| Money | **Oro (gold)** buys everything (start 80); **Lexa** is for spells and enchantments (start 20). Shown short: 1.5k, 1m. *Testing switch: `GameConfig.GiveTestMoney = true` tops both up to 1m and puts you at level 500 on every load (currently **off**).* |
| Languages | Spanish (playable); Japanese and Korean shown as "coming soon" |
| Town | **Valdeluz**, a Spanish village |
| Style | 16-bit pixel art with fake depth: buildings have side walls and shadows, and you walk behind things |
| Translation | Everything is in Spanish; a **globe button** on each window, sign and dialogue shows the English |
| Sound | Original lofi music; **speaker buttons** read lines aloud (English recorded; Spanish needs a voice — see planner) |
| Saving | On Exit Game, on closing the game, and every 30 seconds (stats, items, skills, position) |

## Controls

All keys can be changed in **Esc → Opciones**.

**The bar above the XP bar:** on the left, **Mochila**: the first six bag slots (click one to eat, drink or put it on);
on the right, **Hechizos (1-6)**: your six spell slots (press 1-6 or click).

| Key | Does |
|---|---|
| WASD / arrows | Walk |
| Ctrl (hold) | Run (hunger drops twice as fast) |
| Shift (hold) | Crouch (slow) |
| Space | Jump |
| E | Use: talk, go through doors, fish, shop, sleep, sit on a bench (E or any move key to get up) |
| Enter | Chat: type a message, Enter again to say it; it floats above your head in a white speech bubble (Esc cancels) |
| B | Bag (20 slots) |
| U | Profile: equipment and three tabs of skills: **Idioma** (language), **Oficios** (trades), **Combate** (combat, with your fighting numbers) |
| L | Lessons: choose topic and level |
| M | Big map (or click the minimap) |
| K | Spellbook: learn and upgrade spells, and choose each spell's slot on the bar |
| **1 2 3 4 5 6** | **Cast the spell in that slot** of the spell bar (the six squares above the XP bar). You can also click a slot |
| Hold left click (a quarter of a second) | Read the Spanish name of anything (a quick click closes the sign); a shop's menu board opens the shop |
| Right click | Attack animals / chop trees (cursor becomes a fist); on a door: go in |
| Mouse wheel | Zoom in / out |
| Esc | Menu: Resume, Options (keys, music volume), Exit Game |
| 1–4 | Shoot targets in archery |

## Stats & XP

| Stat | Details |
|---|---|
| **HP** | Starts at 20; **+2 max HP per character level**. Lost to bites, boss attacks and fishing mistakes. After a bite you can't be hurt again for 0.5 s (so a pack can't bite all at once). The screen edges flash red when you're hit and pulse red below 25% HP. At 0 you faint, wake in the plaza and lose 10% of your gold. Bed, level-ups, Curación and food restore it; sitting on a bench gives 1 HP. |
| **Mana** | 10 **+1 per character level** + intelligence + jewellery bonuses. Spent on hints (2 each) and spells (3–12). Refills 1 every 20 s, fully at the rune fountain, in bed and on level-up. |
| **Hunger** | 0–100; drops 1 every 8 s (twice as fast when running). At 0 you walk slowly. Eat food from the bag. |
| **Intelligence** | +1 per book read: +1 max mana and +5% XP. |
| **Attack** | The damage of your weapon (fists = 1). |
| **Defence** | Sum of your armour; each 2 points blocks 1 damage per bite (minimum 1 damage). |
| **Oro (gold)** | Everyday money. Earned from activities, selling things, defeating animals and bosses. Spent in every shop (pets too). Lose 10% when you faint. |
| **Lexa** | Magical money (a grey rune stone). A little from every language activity (a third of the gold prize), a lot from bosses; Suerte runes add 10% per rank. Spent on learning and levelling up spells (K) and on enchantments at La Torre Rúnica. |

**Character level:** uncapped. **"Nv"** is short for **nivel** (level), e.g. "Nv 3" on your name plate = level 3.
XP needed for the next level = 80 × level^1.4. The XP bar near the bottom shows your level in the round badge, and
"Nivel 3 · 120 / 761 XP" inside the bar. The full table for levels 1–100 is in [XP for every level](#xp-for-every-level-1100).

**Per level you gain:** +2 max HP, +1 max mana, a full heal and full mana. Level also unlocks weapons, armour, spells and dungeon floors, and adds level ÷ 2 to your battle attacks.

| Level | Max HP | Max mana (no books or jewellery) |
|---|---|---|
| 1 | 20 | 10 |
| 10 | 38 | 19 |
| 25 | 68 | 34 |
| 50 | 118 | 59 |
| 100 | 218 | 109 |
| 500 | 1,018 | 509 |
Every XP gain goes to a **skill** and to your **character level**.

**Lesson multiplier:** Principiante ×1, Básico ×1.5, Intermedio ×2, Avanzado ×3, Experto ×4 (marked "× lesson" below).
**Intelligence:** every point adds +5% to all XP.

| Source | XP |
|---|---|
| Reading a word for the first time (left click) | 2 Reading |
| Archery hit | 5 Archery + 5 Vocabulary (× lesson) |
| Fishing catch | 6 + 6 × rarity Fishing (junk 6 … legendary 36) + 2 per word Grammar (× lesson) |
| El intruso correct answer | 4 Vocabulary (× lesson) |
| Music: each verse played | 8 Music + 4 Grammar (× lesson) |
| Planting a seed | 2 Farming |
| Watering (right answer) | 3 Farming (× lesson) |
| Harvesting | 4 + seed price ÷ 3 Farming (wheat 5 … olive 24) |
| Buying something | 2 Trading |
| Tree felled | 6 Woodcutting |
| Breaking a rock in the mine | 5 + 6 × rock (stone 5, ore vein 11, crystal 17) Mining, +15 for a relic; 1 Spelling per letter (× lesson) |
| Wild dog / wolf killed | 20 / 30 Combat |
| Battle: right answer on Atacar | 3 Vocabulary |
| Battle: casting a spell | 6 Magic |
| Boss beaten | 40 × floor Combat (floor 1: 40 … floor 10: 400) |
| Casting a spell outside battle | 5 Magic |
| Learning or upgrading a spell | 20 Magic |
| Enchanting an item | 10 Magic |

## Skills

18 skills, all uncapped. XP for next skill level = 40 × level^1.6. Shown in the profile (U).

**Every activity raises at least one skill**, and some skills also go up without a mini-game. The full table of
which activity raises which skill is in [QUEST_LIST.md](QUEST_LIST.md#3-how-each-skill-goes-up). Without a mini-game:

| Skill | How to raise it outside the activities |
|---|---|
| Lectura (Reading) | click and hold on things: each new word you read |
| Leñador (Woodcutting) | chopping trees |
| Agricultura (Farming) | planting, watering and harvesting your patch |
| Combate (Combat) | fighting animals and monsters |
| Exploración (Exploration) | finding a new place (well, windmill, pond, lake, hills...) or going into a building for the first time: +15 XP each |
| Comercio (Trading) | buying and selling in shops |
| Magia (Magic) | casting spells and enchanting |

## Lessons & language

**How much Spanish is in the game:** **21,077 words and 48,640 sentences** in 21 topics, across 5 levels,
with no repeats (repeats are spotted ignoring capitals and punctuation, also between decks).

| Level | Words | Sentences |
|---|---|---|
| 1 Principiante | 1,172 | 5,850 |
| 2 Básico | 2,407 | 8,766 |
| 3 Intermedio | 3,647 | 11,677 |
| 4 Avanzado | 5,954 | 11,662 |
| 5 Experto | 7,897 | 10,685 |

**How the levels are decided (one rule for everything):**
- **Words** by how common they are: the 10000 Spanish Vocabulary deck is in frequency order, so its order is
  each word's rank; words not in it are ranked by how often they appear across all 48k sentences. Ranks 1–500
  = level 1, to 1,500 = 2, to 3,500 = 3, to 7,000 = 4, the rest = 5. A phrase is as hard as its hardest word.
- **Sentences** by their hardest word (names ignored), a little harder when long; then the easiest 12% are
  level 1, the next 18% level 2, 24% level 3, 24% level 4, 22% level 5. A short sentence of easy words is level 1
  whichever deck it came from.
- The hand-written lists (`build_spanish_pack.py`, `words_extra.txt`) keep the levels they were given.

Where they come from (all as plain text in `Tools/data/`; the Anki files themselves are not kept):

| File | From | Levels |
|---|---|---|
| `build_spanish_pack.py`, `words_extra.txt` | written for the game (~590 words, ~170 sentences) | by hand |
| `imported/10000_Spanish_Vocabulary.txt` | 10000 Spanish Vocabulary (parts 1–3): words + an example sentence each | by frequency rank |
| `imported/9000_Spanish_Sentences.txt` | 9000 Spanish sentences, difficulty sorted | easiest fifth = 1 … hardest = 5 |
| `imported/Spanish_7000_Sentences.txt` | Spanish 7000 Intermediate/Advanced sentences | 3–5 |
| `imported/550_Phrasal_Verbs.txt` | 550 Phrasal Verbs (parts 1–2) | 4–5 |
| `imported/575_Advanced_Verbs.txt` | 575 Advanced Spanish Verbs (+ usage sentences) | 4–5 |
| `imported/1001_High_Intermediate.txt` | 1001 High Intermediate Words & Sentences | 3–4 |
| `imported/Advanced_Spanish.txt` | Advanced Spanish (words and phrases) | 4–5 |
| `imported/Advanced_Spanish_Examples.txt` | Advanced Spanish Examples (10,500 sentences) | by how common the root word is |
| `imported/Advanced_Spanish_Phrases.txt` | Advanced Spanish Phrases and Vocabulary | 4 |
| `imported/Advanced_Spanish_Sentences.txt` | Advanced Spanish Sentences | 4 |
| `imported/Advanced_Spanish_Vocabulary.txt` | Advanced Spanish Vocabulary | 4 |
| `imported/Advanced_Spanish_Vocab_Phrases.txt` | Advanced Spanish Vocabulary and Phrases | 4 |
| `imported/Assimil_Using_Spanish.txt` | Assimil Using Spanish (main + exercises) | 4–5 |
| `imported/Beginner_to_Advanced.txt` | Beginner to Advanced Spanish (ranked words + examples) | by frequency rank |

Cleaning: Anki formatting, sounds, bullets, notes in brackets and trailing dashes removed; only the first English
meaning kept; sentences of 2–14 words; cards the wrong way round flipped (decided per card type over the whole
deck, then checked card by card); cards whose "English" was really Spanish skipped; missing ¿ and ¡ added;
decks that wrote the English twice cut to one translation. Left out: the **FSI Basic Course** (its English doesn't
match), the **C1/C2 Idioms** deck (explanations in Spanish only), and the conjugation drills in Beginner to
Advanced (they could become a verb-forms activity later). Words whose English meaning matches a topic go into it;
the rest are in **Más palabras** (a second pass also looks at the last word of the English, e.g. "cold tap"
→ home). `Tools/data/convert_decks.py` re-does all of this if the decks are put back in
the project folder; run `python Tools/data/build_spanish_pack.py` after editing any list.

**Adding more words: import a flashcard deck** (Anki or a spreadsheet):

1. Get a deck: in Anki use *File → Export → Anki Deck Package (.apkg)*, or download a shared deck from
   ankiweb.net (search "Spanish"), or make a spreadsheet with Spanish in one column and English in another.
2. Run `python Tools/data/import_deck.py "path/to/deck.apkg"` (or `.txt` / `.csv`). It finds the Spanish
   and English columns itself, strips Anki's formatting and sounds, sorts short cards into words and long ones
   into sentences, spreads them over the 5 levels by their order in the deck, and uses the deck's tags as topics
   when they match (otherwise they go in "Más palabras"). Options: `--category food`, `--level 2`,
   `--spanish 1 --english 2`, `--limit 1000`.
3. Open Unity: the new words are in every lesson, the mine, fishing sentences, El intruso and the battles.
   Delete the file in `Tools/data/imported/` to take a deck out again.

If a deck uses Anki's newest format the script will say so: export it as *Notes in Plain Text (.txt)* instead.

**Good free sources** (fine to use; check the licence before publishing the game):

| Source | What it gives | Licence |
|---|---|---|
| **Tatoeba** (tatoeba.org → Downloads) | tens of thousands of Spanish–English sentence pairs | CC BY 2.0 |
| **Frequency lists** (e.g. hermitdave/FrequencyWords on GitHub) | the most common Spanish words, in order, for the levels | CC BY-SA 4.0 |
| **Wiktionary data** (kaikki.org, Spanish) | meanings, genders and full verb conjugations | CC BY-SA |
| **Anki shared decks** (ankiweb.net) | ready-made decks (e.g. "Spanish Top 5000") | varies: fine for your own copy, often not for publishing |

Spoken audio for new words is made by `Tools/audio/generate_speech.py` (needs the Windows Spanish voice).

- **Word pack:** 152 words, 33 sentences (`Tools/data/build_spanish_pack.py` → `pack.json`).
- **12 topics:** La comida (Food), Los animales, Los colores, Los números, La casa (Home), El pueblo (Town), La ropa (Clothes), El cuerpo (Body), La familia, La naturaleza, Los verbos, Las herramientas (Tools & weapons). Plus "Todos".
- **5 levels:** 1 Principiante · 2 Básico · 3 Intermedio · 4 Avanzado · 5 Experto.
- Chosen at the **lesson board** in the plaza or with **L**. If a topic has too few words at a level, easier words fill in.
- **Spanish capitalisation rule followed:** signs capitalise only the first word ("La fuente rúnica"); English uses Title Case.

## Activities

**Every mini-game starts with a rules card** ("Cómo se juega · How to play": the rules in Spanish, the English under
them). The game waits until you press **¡A jugar!** (or Enter); Esc or x leaves. Mining and fishing show it the first
time each session. **When a round ends** (won or lost) a **"¡Fin de la partida!"** card comes up after a moment with
**Otra vez** (play again) and **Salir** (leave), so a game never just stops.

**Every window keeps a clear border** (14 px) inside its edge: if anything would touch or cross the edge, the window
grows (the title bar moves with it), and if it would then not fit on the screen it shrinks a little.

| Activity | Where | How it works | Rewards |
|---|---|---|---|
| **El abecedario** (The alphabet), the first lesson | Abuela Rosa (choose it when you talk to her), or the lessons window (L) | Part 1: hear a letter's name ("jota") and click it on the 27-letter board (with ñ); each answer shows an example word. Part 2: hear a word and pick its spelling (perro / pero, gente / guente...) or answer a sound rule (silent h, b = v, the tilde...); each answer explains the rule. 16 questions. | 2 gold per right answer (+⅓ in Lexa), Spelling + Listening XP |
| **Tiro con arco** (Archery) | Archery range (north-east), Don Felipe | English word shown; shoot the target with the Spanish word (an arrow flies to it). 8 rounds, 3 arrows, timer. Hint (2 mana) removes a wrong target. A bow equipped gives more time. | 4 gold per hit (+⅓ in Lexa), XP |
| **La pesca** (Fishing) | Pond (south) or river; needs a rod from the fishing shop | Wait, strike when the bobber dips, then reel the fish in word by word. See [Fishing](#fishing). | 17 kinds of fish, gold + Lexa, XP |
| **El intruso** (Odd one out) | Tomás the woodcutter, or the lessons window | Four words: three from a topic, one not. Click the intruder. 6 rounds. | 3 gold per correct (+⅓ in Lexa), XP |
| **Reading** | Anywhere | Hold the left mouse button on anything to see its Spanish name; globe for English; speaker to hear it. | Reading XP |
| **Tree chopping** | Any tree | Right-click: cracks appear, tree shakes, breaks after 6 damage (fist 1, hatchet 2, axe/battle axe 3 per hit). Regrows in 3 s. Orange trees sometimes drop oranges. | Wood (sell 4), XP |
| **Combat** | Forest (wolves), olive grove (wild dogs) | Right-click an animal to hit it; bows shoot arrows. They fight back once hit. | Gold, wolf pelts, XP |
| **Shopping** | 6 shops (inside) | Buy tab and Sell tab. | Trading XP |
| **La música** (Music) | Music school (Isabel or the piano); needs an instrument except at the piano | A verse in Spanish is shown in English; click its words in order. Each right word plays a note on your instrument; finish and the melody plays. 3 verses. Better instruments = more time. | 5 gold per verse (+⅓ in Lexa), Music + Grammar XP |
| **El huerto** (vegetable patch) | 18 plots next to your house | E on a plot: plant (uses seeds from your bag), water (pick the Spanish word — right = grows twice as fast for 45 s), harvest when ripe (2 crops). | Crops to sell, Farming XP |
| **Egg collecting** | Chicken coop at the farm | E at the coop; one egg per minute. | Egg (food) |
| **Sleeping** | Bed in your house | Restores HP and mana, saves. | — |
| **Rune fountain** | Plaza | Refills mana. | — |

## Activities and the lessons they use

Your **lesson choice** (L key: a topic and a level, Principiante → Experto) decides what most activities ask.
"Todos los temas" = every topic. Harder levels give more XP (×1 … ×4).

**Each kind of Spanish has its own place to train:**

| Lesson | Where to train it | Activity |
|---|---|---|
| **Verb tenses** (present / past / future) | Bruno's anvil in the **Herrería** | La forja de verbos |
| **Ser vs estar** | Sera y Estela in **La Academia** | ¿Ser o estar? |
| **Tú vs usted** (informal / formal) | Don Cortés in **La Academia** | ¿Tú o usted? |
| **El / la / los / las** (gender and number) | The **fruit stalls** in the plaza | ¿El o la? |
| **Numbers** | Doña Lola in **La Taberna** | El bingo |
| **Vocabulary by topic** | The **scarecrow** in the wheat fields; Luna; the archery range; Tomás | La cosecha de palabras; Las parejas; Tiro con arco; El intruso |
| **Building sentences** | Pond, river, lake; the music school | La pesca; La música |
| **Conversation** (answering people) | Six specialists around the world | Reply tiles |
| **Spelling** | The mine and the hills; the spellbook; the town hall desk | La mina; Hechizos; La palabra del día |
| **Telling the time**, routine, reflexive verbs (me levanto) | Maese Segundo at the **clock tower**; **Luna's house** | El reloj de la plaza; El día de Luna |
| **Commands** (¡salta!, corta, ¡agáchate!) | Luna in the plaza; Carmen's **kitchen**; the **gym** | Simón dice; La cocina; El gimnasio |
| **The body**, "me duele", tener / estar + state | Don Remedio in **La Botica** | La botica |
| **Where things are** (prepositions of place) | Luna; the **mural wall**; the **carpenter** | El escondite; El mural; Mi casa |
| **Colours, clothes, adjective agreement** (roja, rojos) | Doña Aguja in **La Modista**; the mural | La modista; El mural |
| **Agreement and verb forms** in play (el lobo ataca / los lobos atacan) | Don Naipe in the **tavern** | Baraja de runas |
| **Question words and the past** (pretérito vs imperfecto) | Inspectora Pista in the **town hall** | El detective |
| **Reading stories**, past tenses, connectors | Doña Flora in **La Biblioteca** | La biblioteca |
| **Big numbers** (to 9,999) and prices | The pedlar in the plaza; Paquita in the tavern | El regateo; Los dados mentirosos |
| **Listening** (the Spanish voice) | Don Pregón in the plaza | El pregonero |
| **Directions and addresses** | Doña Carta at **Correos** | El cartero |
| **Writing letters**, tú vs usted, gustar | Doña Carta / the mailbox at **Correos** | La carta |
| **Everything, as a test** | La Ciudadela del Sol | The ten bosses |

**Every activity:**

| Activity | Where | What you do | Lessons it uses | Rewards |
|---|---|---|---|---|
| **La forja de verbos** | Herrería: press E at the anvil | Forge a blade in 5 strikes. Each strike: pick the right verb form for the person and the time ("ayer · yo · cantar" → canté), then stop the hammer in the middle of the bar. A wrong form cools the metal (3 = scrap) | 30 regular verbs (levels 1–2), plus 22 irregular ones from level 3 (ser, ir, tener, hacer...), in present, past and future | 5 gold per quality point (max 75); Grammar + Crafting XP |
| **¿Ser o estar?** | Academy: Sera y Estela | 60-second rush: a sentence with a gap; left = the SER form, right = the ESTAR form (A / D or ← / →). It tells you why each time (profession, place, mood...). A mistake costs 4 s | 36 ser/estar sentences written for the game | 3 gold per right answer + 2 per best streak; Grammar XP |
| **¿Tú o usted?** | Academy: Don Cortés | Ten visitors arrive (a friend, the mayor, a child, a stranger...). Pick the phrase in the right form. 3 lives | 14 kinds of visitor × 12 phrase pairs | 4 gold per right answer; Conversation + Grammar XP |
| **¿El o la?** | The fruit stalls in the plaza (E) | 45-second rush: a noun appears; pick el, la, los or las (keys 1–4) | **Every noun** of your topic and level | 2 gold per right answer + streak; Vocabulary + Grammar XP |
| **El bingo** | Tavern: Doña Lola | She calls numbers in words ("treinta y cinco"); click them on your 4×4 card. Four in a row wins. A number she hasn't called costs a life | Numbers 1–30 (levels 1–2), 1–60 (level 3), 1–99 (levels 4–5) | 30+ gold for a line; Vocabulary + Listening XP |
| **Las parejas** | Luna, by the candy shop | Memory: 16 cards, 8 Spanish words and their 8 meanings | **Words** of your topic and level | Up to 44 gold (fewer turns = more); Vocabulary + Reading XP |
| **La cosecha de palabras** | The scarecrow in the wheat fields (south) | Words fall; move the basket (mouse or A / D) and catch only the words of the topic shown. 45 s, 3 lives | **Words of every topic** up to your level | 3 gold per word; Vocabulary + Farming XP |
| **Conversación** | Simón (lake), Rosa (wheat fields), Benito (north-east meadow), Pepe (hills), Inés (forest path), Tomé (south bridge) | They say something; you build a fitting reply from word tiles (two tiles don't belong) | 24 exchanges written for the game | Gold, Conversation XP, and a gift if you made 2 mistakes or fewer |
| **Tiro con arco** (archery) | Archery range, Don Felipe | English word shown → shoot the target with the Spanish | **Words** of your topic and level | Gold, Archery + Vocabulary XP |
| **La pesca** (fishing) | Pond, river or lake | Strike, then build the Spanish sentence word by word | **Sentences** of your topic and level (rarer fish = longer ones) | Fish, gold, Fishing + Grammar XP |
| **El intruso** (odd one out) | Tomás the woodcutter | Four words, one from a different topic | **Words** by topic, up to your level | Gold, Vocabulary XP |
| **La música** | Music school | Click a verse's words in order | Half songs written for the game, half **sentences** of your topic and level | Gold, Music + Grammar XP |
| **Regar** (watering) | Your vegetable patch | "¿Cómo se dice...?" per plot | **Words** of your topic and level | Faster crops, Farming XP |
| **La mina** (mining) | The mine, the hills | Spell / article / fill the gap / pick the word | **Words** and **sentences** of your topic and level | Ores, gems, relics; Mining + Spelling XP |
| **Jefes** (boss fights) | Inside La Ciudadela del Sol | A unit test: 8–17 right answers to win | Half the floor's own topic; half **all your words and sentences at the floor's level** | Gold, Lexa, Combat XP, a grade |
| **Leer** (reading) | Hold left click on anything | See the Spanish name | Names of things in the world | Reading XP |
| **Hechizos** (spells) | Keys 1–6 | Spell the spell's word letter by letter | The 7 spell words | Magic XP |
| **Simón dice** | Luna (choose it after talking to her) | Played in the world, with your own controls: a banner shows a command ("Simón dice: ¡Salta!") and you do it: jump (Space), crouch (Shift), look a way, walk, run, keep still, go to the fountain. If Simón didn't say it, don't! 12 rounds, 3 lives | Commands (tú; usted forms from level 3, negative commands from level 4) | 3 gold per point; Listening + Grammar XP |
| **El escondite** (hide and seek) | Luna | She hides in the village and says where ("Estoy detrás del pozo"). Walk to her within 60 s. 3 rounds | Prepositions of place | Gold; Exploration + Vocabulary XP |
| **El cartero** (the postman) | Doña Carta at Correos | 5 letters in 150 s; each address is written in Spanish ("la casa que está al lado de la panadería"). Walk to the right door | Places, prepositions, directions | Gold per letter; Exploration + Reading XP |
| **El pregonero** (the town crier) | Don Pregón in the plaza | He speaks the news aloud (the Spanish voice); the text shows for 8 s (5 s from level 4). Then 4 questions about what he said | Listening; days, places, prices | Gold; Listening XP |
| **El reloj de la plaza** | Maese Segundo, or the clock tower (E) | He says a time ("Son las tres menos cuarto"); drag the clock's hands and ring the bell. 8 times | Telling the time: en punto / y media (levels 1–2), y / menos cuarto (3), every 5 minutes (4–5) | 5 gold per right time; Listening + Vocabulary XP |
| **La cocina de Carmen** | Carmen (choose "Cocinar conmigo"), or the bakery oven (E) | A recipe written as commands ("Corta dos tomates"). Click the ingredient, then the tool, as many times as it says. 3 mistakes burn it. 7 recipes by level | Commands, food, numbers | **The dish** (salad, fried eggs, fish soup, bread, tortilla, apple tart, gazpacho: better food than shops sell); Cooking + Grammar XP |
| **La botica** (the apothecary) | Don Remedio, Calle Nueva | A patient says what's wrong ("Me duelen los pies", "Estoy mareado"). Click that part of the body, then the two herbs the prescription names. 6 patients | The body; me duele / me duelen; tengo + noun; estoy + state | Gold; a health potion at 4/6, a mana potion at 6/6; Vocabulary + Crafting XP |
| **La modista** (the dressmaker) | Doña Aguja, Calle Nueva (or the mannequin) | A customer orders ("Quiero una falda roja y unos guantes negros"). Pick each garment, then the dye pot whose label agrees with it (rojo / roja / rojos / rojas). 3 customers | Clothes, colours, adjective agreement | Gold; Vocabulary + Crafting XP |
| **El mural** | Maestro Pincel, at the wall by Correos | 12 instructions ("Pinta de verde el árbol que está a la izquierda de la casa"). Pick a colour, click the part of the picture | Colours, prepositions of place | Gold; Reading + Crafting XP |
| **El regateo** (haggling) | Tío Trapos, the pedlar in the plaza | He sells one rare item and names his price **in words** ("ochocientos cincuenta"). Set your offer with the buttons; his reply tells you how close you are. 5 patience; insults cost 2 | Numbers to 9,999 | The item at your price; Trading + Listening XP |
| **El gimnasio** (the gym) | Sargento Músculo or the punching bag, Calle Nueva | He shouts the next move: "¡Izquierda!" (A / ←), "¡Derecha!" (D / →), "¡Agáchate!" (S / ↓), "¡Golpea!" (Space). Trick calls like "¡No te agaches!" mean do nothing. 20 calls, getting faster | Commands, quick reading | **15+ right = +1 Fuerza** (Strength: +3% attack each); Combat XP |
| **El detective** | Inspectora Pista, in the town hall | Ask each suspect ¿Dónde estabas? ¿Cuándo? ¿Con quién? ¿Qué viste?. Answers go in your notebook; click the **two notes that can't both be true**. 3 cases (the third turns on estaba / estuve) | Question words, past tenses | 60 gold + 5 Lexa per new case; the **detective's hat** (case 2); Reading + Grammar XP |
| **La biblioteca** (library) | Doña Flora, Calle Nueva | Read a tale of the valley, then click its sentences in order, then answer one question. 6 tales | Reading, imperfecto and pretérito, connectors | Gold; **+1 Intelligence for every 3 tales**; Reading XP |
| **La palabra del día** (word of the day) | The desk in the town hall or library, or Doña Flora | Guess the 5-letter word in 6 tries (type or click). Green = right place, yellow = elsewhere, grey = not in it. One reward a day (real days); after that, practice words | Spelling, words up to your level | Lexa growing with your **streak** of days; Spelling XP |
| **El día de Luna** | Luna's mother, or the calendar, in Luna's house | Luna's mother describes her day with times ("Luna se levanta a las siete y media..."). Put each card ("Me levanto", "Desayuno", "Me acuesto") on its hour | Routine, reflexive verbs, the time | Gold, sweets for a perfect day; Grammar + Reading XP |
| **La carta** (the letter) | Doña Carta, or the mailbox at Correos | A pen pal writes; build your reply from parts: greeting, answers, goodbye. Friends need tú ("Querida Ana"), grown-ups usted ("Estimado señor") | Tú / usted, gustar, letter phrases | Gold, Lexa; Conversation + Spelling XP |
| **Mi casa** (furnishing) | Don Serrucho or the workbench, in the carpentry | He reads where each piece goes ("La silla va a la izquierda de la mesa"). Click the square on the room plan (window at the top, door at the bottom). New layout every time | Furniture words, prepositions (a la izquierda / derecha de, delante de, detrás de, en el centro, en la esquina) | Gold; Crafting + Vocabulary XP |
| **Los dados mentirosos** (liar's dice) | Paquita at the games table in the tavern | You and two regulars roll 5 hidden dice. Raise the bid ("Hay tres cincos": at least three fives on the whole table) or say "¡No te creo!". Whoever was wrong loses a die. Last with dice wins | Numbers, plurals (cincos, seises), hay | 40 gold for a win; Listening + Conversation XP |
| **Baraja de runas** (rune cards) | Don Naipe at the games table in the tavern | A card duel made of words: nouns are creatures (attack ⚔ / health ♥), adjectives boost them **only in the agreeing form**, verbs act **only in the matching form** (ataca / atacan). A wrong form fizzles. Bring the rival's 20 rune stones to 0. 4 rivals, each harder | Gender and number agreement, present-tense verb forms | 30–75 gold per win; Grammar XP |

## Fishing

Buy a rod at **La tienda de pesca** (Marina, on the road down to the pond), then press E at the pond or the river.

1. **Wait** — the bobber floats. Bread crumbs and the fishing hat make fish bite sooner.
2. **Strike** — when the bobber dips and "¡Pica!" shows, click **¡TIRA!** or press **Space** within 1.4 s (1.7 s with the hat). Too slow and it steals the bait.
3. **Reel** — the fish's shadow is out in the water. Build the Spanish sentence **one word at a time**: each right word pulls it closer. A wrong word strains the line (**Sedal ●●●**); three wrong and it snaps. The timer ends the fight too. Hint (2 mana) places the next word. Rarer fish bring **longer sentences**.
4. **Catch** — the fish goes to your bag, with its rarity and value shown. New kinds are counted (**Peces: x/17**).

**Your gear**

| Gear | Effect |
|---|---|
| Rod | Its **tier** is the rarest fish it can land: caña de pescar = common, bambú = uncommon, carbono = rare, mágica = epic, dorada = legendary. Better rods also add seconds to reel. Your best rod is used automatically. |
| Bait | Choose it with the **Cebo** button (it starts on your best bait). One is used each time you hook a fish. Migas de pan: bites sooner, more common fish · Lombriz: more uncommon, less junk · Gamba: ×2 rare · Calamar: ×2.5 epic, ×3 legendary. |
| La red de pesca (net) | Own it: 25% chance to catch a second fish of the same kind. |
| El sombrero de pescador (fishing hat) | Wear it: fish bite 40% sooner, longer strike window, +30% rare/epic/legendary. |
| Fishing skill | +2% rare+ chance per level. |

**The fish** (where they live, and how often they bite before bait and gear)

| Rarity | Chance | Fish (water) |
|---|---|---|
| Junk | ~6% | la bota vieja (any) |
| Common | ~55% | la sardina (any), el boquerón (pond), la carpa (pond), la trucha (river) |
| Uncommon | ~25% | la perca (pond), la lubina (any), el salmón (river), la dorada (pond) |
| Rare | ~10% | el cangrejo (river), el bacalao (any), el atún (pond) |
| Epic | ~3.5% | la anguila (river), el pulpo (pond), el pez espada (any) |
| Legendary | ~0.8% | la carpa koi (pond), el pez rúnico (river, +25 Lexa) |

Each catch also pays 2 + (words in the sentence) gold and 1 + 2 × rarity Lexa. Sell fish in any shop (values in [Every price](#every-price)), or eat them.

## Mining (La mina)

Buy a pickaxe from **Don Ernesto** outside the mine (north meadow, up the road from the bakery), go inside
and press **E** in front of a rock.

**How it works:** every swing of the pickaxe is a small Spanish task. The first one on each rock is always
spelling; after that they're mixed at random:

| Task | What you do |
|---|---|
| **Deletrea** (spell) | An English word appears: click the letters of the Spanish word **in order** (3 decoy letters). Each right letter is a hit. |
| **¿El, la, los o las?** (article) | Choose the right article for the noun: practises gender. |
| **Completa la frase** (gap) | A Spanish sentence with one word missing (English shown): pick the missing word. |
| **Elige la palabra** (pick) | Pick the Spanish for an English word from four. |

Finish all of a rock's tasks to break it. A wrong answer blunts the pickaxe (**Pico ●●●**); three and the rock
holds. Each task has a timer. Hint (2 mana) places the next letter or removes a wrong option. **No mistakes at
all = a perfect strike** ("¡Golpe perfecto!"): double find, +2 Lexa, +5 XP. Broken rocks turn to rubble and come
back after 45 seconds.

| Rock | Words to break | Pickaxe needed | Can give |
|---|---|---|---|
| La roca (grey) | 2 tasks (short words) | el pico | stone, coal, copper (iron with an iron pickaxe) |
| La veta de mineral (orange specks) | 3 tasks | el pico de hierro | copper, iron, silver (gold nuggets with steel) |
| La roca de cristal (gems) | 4 tasks (long words) | el pico de acero | silver, emerald, ruby (sapphire and diamond with diamond) |

**Archaeology:** any rock can hide a **relic** (6%, doubled by the miner's helmet, +0.2% per Mining level):
la punta de flecha (flint arrowhead), el fósil, la moneda romana, el ánfora antigua. They're worth a lot and are
counted in **Reliquias x/4**. Mining and archaeology are one skill here, **Minería**; relics are its rare finds.

**Gear:** better pickaxes break harder rocks and give more seconds per word. **El casco de minero** (miner's helmet,
hat slot): its lamp shows the first letter of each rock and doubles the relic chance. Every Mining level gives a 1%
chance of a double find. Each rock also pays 2 + 2 per word in gold and 1 + rock level in Lexa.

## World & places

The world is **176 × 104 tiles** (it was 112 × 72). Besides the village and the forest:

| Place | Where | What's there |
|---|---|---|
| **El lago** (the lake) | East, past the forest (road east from the forest path) | A big lake you can fish in (pond fish), meadows and groves |
| **Los campos** (wheat fields) | South of the village, by the long south road | Golden wheat, olive groves, wild dogs |
| **Las colinas** (the hills) | South-east | Rocks and ore veins you can mine in the open (needs a pickaxe), wild dogs |
| **El puente del sur** (south bridge) | Where the south road crosses the river | Joins the village side to the east lands |
| Roads | A loop: forest path south → south road west → the village; and east to the lake and down the east side | |


The world is 112 × 72 tiles, plus 7 interiors.

| Area | What's there |
|---|---|
| **La plaza** (town square) | Rune fountain, lesson board, two fruit stalls, benches, street lamps |
| North street | Neighbour's house, Panadería, Iglesia (church), Ayuntamiento (town hall), Dulcería |
| West street | Your house, neighbour's house, Tienda, well |
| East street | Armería, Herrería, crates, barrels |
| South street | Mascotas, Taberna (tavern), a house |
| **Farm** (by your house) | Wheat, cabbage and tomato fields, scarecrow, barn, haystacks, chicken yard and coop |
| North-west hill | Windmill (sails turn) |
| North-east | Archery range |
| South | Pond with a dock, vineyard (south-east), olive grove (south-west) |
| East | River with a wooden bridge; signpost warning about wolves |
| **El bosque** (forest) | Dense stone-pine and cypress forest with 5 clearings where wolves live |

## Buildings

| Building | Inside? | Notes |
|---|---|---|
| La plaza | — | The town square: a **raised stone terrace** with the rune fountain on top, on open grass; stairs go up at its west and east ends. Two park benches you can sit on (E). |
| Panadería (bakery) | Yes | Carmen; oven; 11 baked goods |
| Dulcería (candy shop) | Yes | Paco; 11 sweets |
| Tienda (general store) | Yes | Doña Elena; rods, book, clothes, jewellery, basic food |
| Armería (weapon shop) | Yes | Rodrigo; 15 weapons |
| Herrería (blacksmith) | Yes | Bruno; forge and anvil; 8 armour pieces |
| Tienda de mascotas (pet shop) | Yes | Lucía; animals in a pen; 6 pets |
| Semillería (seed shop) | Yes | Don Ramón; 7 kinds of seeds; buys your crops (west street, next to your house) |
| Tienda de música (music shop) | Yes | Marta; 6 instruments (north street, next to the bakery) |
| La mina (the mine) | Yes (a cave) | North meadow, up the road from the bakery. Don Ernesto outside sells pickaxes and the miner's helmet; inside are 7 rocks to mine and a cart |
| Tienda de pesca (fishing shop) | Yes | Marina; rods, bait, the net, the fishing hat and fresh fish (by the road down to the pond) |
| Escuela de música (music school) | Yes | Profesora Isabel and a piano: the music game (north street, east end) |
| La Torre Rúnica (Rune Tower) | Yes | Round stone tower with glowing rune windows and a "Runas" sign, in its own clearing deep in the forest (take the forest path south from the bridge, then the little path east). Doña Runa and **el altar rúnico**: enchant your weapons and armour |
| Tu casa (your house) | Yes | Bed (sleep), fireplace, table, shelf, rug |
| Iglesia (church) | No | "Closed today" |
| Ayuntamiento (town hall) | Yes | North street, by the plaza. The mayor Doña Clara, Inspectora Pista (the detective), **el tablón** (the quest board with 4 daily quests), the word-of-the-day desk |
| Taberna (tavern) | Yes | Doña Lola's bingo (numbers); **the games table** with Paquita (liar's dice) and Don Naipe (rune cards) |
| Correos (post office) | Yes | North-east street, by the music shop. Doña Carta: El cartero and La carta; the **mailbox** |
| La carpintería (carpentry) | Yes | Beside Correos. Don Serrucho: furnishing (Mi casa) and tools (sticks, axes, wooden shield); the workbench |
| La biblioteca (library) | Yes | **Calle Nueva** (the new street south of the plaza), west end. Doña Flora: tales and the word of the day |
| La botica (apothecary) | Yes | Calle Nueva. Don Remedio: patients and potions |
| La modista (dressmaker) | Yes | Calle Nueva. Doña Aguja and her mannequins |
| El gimnasio (gym) | Yes | Calle Nueva, east end. Sargento Músculo and the punching bags |
| La torre del reloj (clock tower) | No | On the plaza terrace. Maese Segundo stands beside it |
| El muro del mural (mural wall) | No | By Correos. Maestro Pincel paints here |
| La casa de Luna (Luna's house) | Yes | North-west, the neighbour's house. Luna's mother and the calendar |
| La Academia (academy) | Yes | South street, east end (where the Rune Tower used to be). Sera y Estela (ser/estar) and Don Cortés (tú/usted); a lesson board |
| La Ciudadela del Sol | Yes (10 halls) | The dungeon: walk in, floor by floor |
| Neighbours' house | No | "Nobody is home" |
| Granero (barn), Molino (windmill), Gallinero (chicken coop) | No | Farm buildings |

## People (NPCs)

| Name | Role | Where | What they do |
|---|---|---|---|
| Abuela Rosa | la abuela (grandmother) | North street, near the bakery | Welcomes you, tips about shops and food |
| Mateo | el pescador (fisherman) | Pond dock | Tells you to buy a fishing rod |
| Luna | la niña (girl) | Near the candy shop | Loves sweets and the village cats |
| Don Felipe | el arquero (archer) | Archery range | Starts archery |
| Sabia | la sabia (wise woman) | Plaza, by the fountain | Explains runes, Lexa and the lesson board |
| Tomás | el leñador (woodcutter) | By the bridge | Warns about wolves, starts El intruso |
| Juana | la granjera (farmer) | By the farm | Talks about crops and eggs |
| Carmen | la panadera (baker) | Inside the bakery | Bakery shop |
| Paco | el dulcero (sweet seller) | Inside the candy shop | Candy shop |
| Doña Elena | la tendera (shopkeeper) | Inside the store | General store |
| Rodrigo | el armero (weaponsmith) | Inside the Armería | Weapon shop |
| Bruno | el herrero (blacksmith) | Inside the Herrería | Armour shop |
| Lucía | la cuidadora (animal keeper) | Inside the pet shop | Pet shop |
| Don Ramón | el semillero (seed seller) | Inside the Semillería | Seed shop; farming tips |
| Marta | la vendedora de música (music seller) | Inside the music shop | Music shop |
| Profesora Isabel | la profesora de música (music teacher) | Inside the music school | Starts the music game |
| Sera y Estela | las gemelas (the twins) | Inside the Academy | ¿Ser o estar? |
| Don Cortés | el maestro de cortesía (master of manners) | Inside the Academy | ¿Tú o usted? |
| Doña Lola | la tabernera (tavern keeper) | Inside the Tavern | Bingo |
| Simón | el pescador del lago (lake fisherman) | South shore of the lake | Conversation; gives worms |
| Rosa | la segadora (reaper) | By the wheat fields | Conversation; gives bread |
| Benito | el apicultor (beekeeper) | North-east meadow | Conversation; gives sweets |
| Pepe | el buscador de oro (prospector) | The hills | Conversation; gives coal |
| Inés | la cazadora (huntress) | Forest path, south | Conversation; gives apples |
| Tomé | el peregrino (pilgrim) | By the south bridge | Conversation (uses usted) |
| Don Ernesto | el minero (miner) | Outside the mine | Sells pickaxes and the miner's helmet; explains mining |
| Marina | la pescadera (fishmonger) | Inside the fishing shop | Fishing shop; tips about rods and bait |
| Doña Runa | la encantadora (enchantress) | Inside La Torre Rúnica | Opens the enchanting altar |
| Maese Segundo | el relojero (clockmaker) | Plaza terrace, by the clock tower | El reloj de la plaza |
| Don Pregón | el pregonero (town crier) | The plaza | El pregonero |
| Tío Trapos | el buhonero (pedlar) | The plaza | El regateo |
| Maestro Pincel | el pintor (painter) | By the mural wall near Correos | El mural |
| Doña Carta | la cartera (postmistress) | Inside Correos | El cartero; La carta |
| Don Serrucho | el carpintero (carpenter) | Inside the carpentry | Mi casa; sells tools |
| Doña Flora | la bibliotecaria (librarian) | Inside the library | La biblioteca; La palabra del día |
| Don Remedio | el boticario (apothecary) | Inside La Botica | La botica; sells potions |
| Doña Aguja | la modista (dressmaker) | Inside La Modista | La modista |
| Sargento Músculo | el entrenador (trainer) | Inside the gym | El gimnasio |
| Inspectora Pista | la detective | Inside the town hall | El detective |
| Doña Clara | la alcaldesa (mayor) | Inside the town hall | The quest board (daily quests) |
| Doña Sol | la madre de Luna (Luna's mother) | Inside Luna's house | El día de Luna |
| Paquita | la jugadora de dados (dice player) | The tavern's games table | Los dados mentirosos |
| Don Naipe | el jugador de cartas (card player) | The tavern's games table | Baraja de runas |

**People with more than one activity** show a small menu after they talk: Luna (pairs, Simón dice, hide and seek),
Carmen (buy bread, or cook), Doña Carta (deliver letters, or answer one), Don Remedio (patients, or buy potions),
Doña Flora (a tale, or the word of the day), Don Serrucho (furnish, or buy tools).

People cannot be attacked.

## Combat: levels, damage, XP and gold

Everything in a fight depends on **your level against the monster's level**. Click a monster (left click) to see
its level. All of this is in `Assets/Scripts/Core/Combat.cs`.

| What | Formula | In words |
|---|---|---|
| **Level gap** | × (1 + 5% per level of difference), between ×0.3 and ×2.5 | You hit harder and take less from monsters below you; the reverse for monsters above you |
| **Your attack** | weapon damage (fists 1) + rune bonus, +4% per character level, +1% per Combat level (melee) or Archery level (bows, guns) | Then × the level gap, ± 10% luck |
| **Critical hit** | 5% + 3% per Suerte rune rank + 0.2% per Combat level (max 40%) | Double damage ("¡Golpe crítico!") |
| **Spell damage** | the spell's power, +3% per character level, × the level gap | |
| **A monster's health** | its base health, +30% per monster level | A level 15 wolf has 73 HP (base 14) |
| **A monster's bite** | its base bite, +12% per monster level, × the level gap | |
| **Your armour** | blocks defence ÷ (defence + 20 + 4 × monster level), at most 75% | The same armour blocks less against stronger monsters |
| **XP for a kill** | base XP, +15% per monster level; full within 2 levels below you, −15% per level under that (never below 10%); +10% per level above you (up to +50%) | Monsters far below you are worth almost nothing; ones above you are worth more |
| **Gold for a kill** | the monster's base drop, +20% per monster level | |
| **Safety** | after any bite nothing can hurt you for 0.5 s | |

**Example at level 10 with a short sword (6 damage) and 6 defence, against a level 13 wolf:**
your hit = 6 × 1.36 × 0.85 ≈ 7 (the wolf has 14 × 4.6 = 64 HP); its bite = 3 × 2.44 × 1.15 ≈ 8.4, armour blocks
6 ÷ (6 + 20 + 52) = 8%, so about 8 damage a bite. Come back at level 16 and you hit for 11 and take 6.

**Bosses are different:** they are unit tests (see [The dungeon](#the-dungeon-la-ciudadela-del-sol)); only right answers hurt them.

## Animals & monsters

Only **two kinds of animal fight**: wolves and wild dogs, but they come at **different levels** depending on where
they live. The numbers below are for level 1 of each; see the table above for how levels change them.

| Creature | Base HP | Base bite | Bites | Speed | Behaviour | Base drops |
|---|---|---|---|---|---|---|
| **El lobo** (wolf) | 14 | 3 | 1 every 1.2 s | 3.3 (you walk 4.5, run 7.5) | Neutral until you hit one; the pack within 6 tiles joins in; gives up past 14 tiles from you or 18 from home | 6–12 gold, 60% wolf pelt, 30 Combat XP |
| **El perro salvaje** (wild dog) | 9 | 2 | 1 every 1.2 s | 3.5 | Same, its own pack | 3–8 gold, 20 Combat XP |

**Where they are, and their levels** (a good order to fight them in):

| Area | Monsters | Levels |
|---|---|---|
| Olive grove (south-west of the village) | 3 wild dogs | 2, 3, 4 |
| Forest clearings (across the bridge) | 5 wolves | 6–10 |
| Wheat fields and the south road | 3 wild dogs | 8, 9, 10 |
| Deep forest (north and east clearings, near the Rune Tower) | 4 wolves | 12–16 |
| North-east meadow and the hills | 3 wild dogs | 13, 14, 16 |
| East lands (around the lake and the far roads) | 4 wolves | 18–22 |

| Harmless | Where |
|---|---|
| Village cats and dogs | Streets |
| Chickens | Chicken yard |
| Shop animals | Pet shop |

Killed animals return after 30 seconds. **Pets** you buy follow you (choose one in the bag).

## Every price

All prices are in **gold** (pets too). "Sells for" is what any shop pays you. Items with a level are locked
(greyed out, with a padlock) until your character reaches it. *This list is generated from the game's item
data, so it always matches what's in the shops.*

**Panadería (bakery) — Carmen**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el pan | bread | 8 | 4 | — | +20 hunger |
| la barra de pan | baguette | 10 | 5 | — | +25 hunger |
| el cruasán | croissant | 12 | 6 | — | +30 hunger |
| la magdalena | muffin | 9 | 4 | — | +18 hunger |
| los churros | churros | 7 | 3 | — | +15 hunger |
| la ensaimada | ensaimada (sweet spiral bun) | 14 | 7 | — | +28 hunger |
| la empanada | empanada (filled pastry) | 15 | 7 | — | +35 hunger |
| la tarta de manzana | apple tart | 18 | 9 | — | +40 hunger |
| la rosquilla | doughnut | 8 | 4 | — | +16 hunger |
| el bizcocho | sponge cake | 16 | 8 | — | +32 hunger |
| el pastel | cake | 20 | 10 | — | +50 hunger |

**Dulcería (candy shop) — Paco**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el caramelo | sweet | 3 | 1 | — | +5 hunger |
| la piruleta | lollipop | 5 | 2 | — | +8 hunger |
| el chocolate | chocolate | 10 | 5 | — | +18 hunger |
| la galleta | cookie | 6 | 3 | — | +12 hunger |
| el chicle | chewing gum | 2 | 1 | — | +2 hunger |
| las gominolas | gummy sweets | 4 | 2 | — | +6 hunger |
| el turrón | turrón (nougat) | 12 | 6 | — | +20 hunger |
| el algodón de azúcar | candy floss | 6 | 3 | — | +8 hunger |
| el helado | ice cream | 9 | 4 | — | +14 hunger |
| la nube | marshmallow | 4 | 2 | — | +6 hunger |
| el regaliz | liquorice | 3 | 1 | — | +5 hunger |

**Tienda (general store) — Doña Elena**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el libro | book | 60 | 30 | — | +1 intelligence (+1 mana, +5% XP) |
| el sombrero | hat | 45 | 22 | — | +1 defence |
| el collar | necklace | 90 | 45 | — | +3 mana |
| la capa | cloak | 70 | 35 | — | +1 defence |
| el chaleco | vest | 60 | 30 | — | +2 defence |
| los pantalones | trousers | 50 | 25 | — | +1 defence |
| la pulsera | bracelet | 55 | 27 | — | +2 mana |
| la manzana | apple | 5 | 2 | — | +10 hunger |
| el queso | cheese | 9 | 4 | — | +15 hunger |
| el huevo | egg | 6 | 3 | — | +12 hunger |

**Armería (weapons) — Rodrigo: Blades**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el palo | stick | 25 | 12 | 5 | 2 damage |
| el cuchillo de cocina | kitchen knife | 60 | 30 | 10 | 3 damage |
| la daga | dagger | 150 | 75 | 15 | 4 damage |
| la espada corta | short sword | 300 | 150 | 20 | 6 damage |
| la espada | sword | 550 | 275 | 25 | 8 damage |
| el sable | sabre | 900 | 450 | 30 | 10 damage |
| el estoque | rapier | 1400 | 700 | 35 | 12 damage |
| la espada toledana | Toledo sword | 2200 | 1100 | 40 | 15 damage |
| el mandoble | greatsword | 3200 | 1600 | 45 | 18 damage |
| la Tizona | Tizona (El Cid's sword) | 5000 | 2500 | 50 | 22 damage |
| la Colada | Colada (El Cid's second sword) | 8000 | 4000 | 60 | 27 damage |

**Armería (weapons) — Rodrigo: Axes**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el hacha de mano | hatchet | 120 | 60 | 10 | 4 damage, chops ×2 |
| el hacha | axe | 450 | 225 | 20 | 7 damage, chops ×3 |
| el hacha de guerra | battle axe | 1300 | 650 | 35 | 12 damage, chops ×3 |
| el hacha doble | double axe | 4000 | 2000 | 50 | 20 damage, chops ×5 |

**Armería (weapons) — Rodrigo: Ranged**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| la honda | sling | 50 | 25 | 5 | 2 damage, ranged |
| el arco corto | short bow | 160 | 80 | 10 | 3 damage, ranged |
| el arco | bow | 300 | 150 | 15 | 5 damage, ranged |
| el arco largo | longbow | 700 | 350 | 25 | 8 damage, ranged |
| la ballesta | crossbow | 1100 | 550 | 30 | 11 damage, ranged |
| la ballesta pesada | heavy crossbow | 2000 | 1000 | 40 | 14 damage, ranged |
| el arcabuz | arquebus | 3500 | 1750 | 50 | 18 damage, ranged |
| la pistola de chispa | flintlock pistol | 5500 | 2750 | 60 | 22 damage, ranged |
| el mosquete | musket | 8000 | 4000 | 70 | 27 damage, ranged |
| el revólver | revolver | 12000 | 6000 | 80 | 32 damage, ranged |
| el rifle | rifle | 18000 | 9000 | 90 | 40 damage, ranged |

**Herrería (armour) — Bruno: Cloth**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| la capucha de tela | Cloth helmet | 20 | 10 | 1 | +1 defence |
| la túnica de tela | Cloth chest armour | 40 | 20 | 1 | +2 defence |
| los pantalones de tela | Cloth leg armour | 30 | 15 | 1 | +2 defence |
| las muñequeras de tela | Cloth bracers | 16 | 8 | 1 | +1 defence |
| el escudo de madera | Cloth shield | 30 | 15 | 1 | +2 defence |

**Herrería (armour) — Bruno: Leather**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el gorro de cuero | Leather helmet | 60 | 30 | 5 | +2 defence |
| el chaleco de cuero | Leather chest armour | 120 | 60 | 5 | +4 defence |
| los pantalones de cuero | Leather leg armour | 90 | 45 | 5 | +3 defence |
| los brazales de cuero | Leather bracers | 48 | 24 | 5 | +1 defence |
| el escudo de cuero | Leather shield | 90 | 45 | 5 | +3 defence |

**Herrería (armour) — Bruno: Chainmail**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| la capucha de malla | Chainmail helmet | 180 | 90 | 15 | +3 defence |
| la cota de malla | Chainmail chest armour | 360 | 180 | 15 | +6 defence |
| las calzas de malla | Chainmail leg armour | 270 | 135 | 15 | +4 defence |
| los brazales de malla | Chainmail bracers | 144 | 72 | 15 | +2 defence |
| el escudo reforzado | Chainmail shield | 270 | 135 | 15 | +4 defence |

**Herrería (armour) — Bruno: Iron**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el casco de hierro | Iron helmet | 450 | 225 | 25 | +5 defence |
| la coraza de hierro | Iron chest armour | 900 | 450 | 25 | +10 defence |
| las grebas de hierro | Iron leg armour | 675 | 337 | 25 | +8 defence |
| los brazales de hierro | Iron bracers | 360 | 180 | 25 | +3 defence |
| el escudo de hierro | Iron shield | 675 | 337 | 25 | +8 defence |

**Herrería (armour) — Bruno: Toledo steel**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el yelmo de Toledo | Toledo steel helmet | 1200 | 600 | 40 | +8 defence |
| la coraza de Toledo | Toledo steel chest armour | 2400 | 1200 | 40 | +16 defence |
| las grebas de Toledo | Toledo steel leg armour | 1800 | 900 | 40 | +12 defence |
| los brazales de Toledo | Toledo steel bracers | 960 | 480 | 40 | +5 defence |
| el escudo de Toledo | Toledo steel shield | 1800 | 900 | 40 | +12 defence |

**Herrería (armour) — Bruno: Rune**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el yelmo rúnico | Rune helmet | 3500 | 1750 | 60 | +12 defence |
| la coraza rúnica | Rune chest armour | 7000 | 3500 | 60 | +24 defence |
| las grebas rúnicas | Rune leg armour | 5250 | 2625 | 60 | +18 defence |
| los brazales rúnicos | Rune bracers | 2800 | 1400 | 60 | +7 defence |
| el escudo rúnico | Rune shield | 5250 | 2625 | 60 | +18 defence |

**Tienda de mascotas (pets) — Lucía**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el perro | dog | 150 | 75 | — | follows you |
| el gato | cat | 150 | 75 | — | follows you |
| el conejo | rabbit | 120 | 60 | — | follows you |
| el loro | parrot | 250 | 125 | — | follows you |
| la tortuga | turtle | 140 | 70 | — | follows you |
| el hámster | hamster | 90 | 45 | — | follows you |

**Semillería (seeds) — Don Ramón**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| las semillas de trigo | wheat seeds | 5 | 2 | — | grows in 40 s into wheat (sells 9) |
| las semillas de lechuga | lettuce seeds | 8 | 4 | — | grows in 50 s into lettuce (sells 15) |
| las semillas de tomate | tomato seeds | 12 | 6 | — | grows in 90 s into tomato (sells 24) |
| las semillas de zanahoria | carrot seeds | 15 | 7 | — | grows in 100 s into carrot (sells 30) |
| las semillas de fresa | strawberry seeds | 25 | 12 | — | grows in 180 s into strawberry (sells 55) |
| las semillas de uva | grape seeds | 40 | 20 | — | grows in 200 s into grape (sells 90) |
| las semillas de aceituna | olive seeds | 60 | 30 | — | grows in 300 s into olive (sells 140) |

**Tienda de música (instruments) — Marta**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| la pandereta | tambourine | 80 | 40 | — | +2 s in the music game |
| la flauta | flute | 120 | 60 | — | +3 s in the music game |
| la guitarra | guitar | 200 | 100 | — | +4 s in the music game |
| el clarinete | clarinet | 300 | 150 | — | +5 s in the music game |
| la trompeta | trumpet | 380 | 190 | — | +6 s in the music game |
| el violín | violin | 450 | 225 | — | +7 s in the music game |

**Tienda de pesca (fishing) — Marina: Rods**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| la caña de pescar | fishing rod | 30 | 15 | — | lands up to common fish |
| la caña de bambú | bamboo rod | 90 | 45 | 3 | lands up to uncommon fish, +3 s to reel |
| la caña de carbono | carbon rod | 260 | 130 | 12 | lands up to rare fish, +6 s to reel |
| la caña mágica | magic rod | 600 | 300 | 25 | lands up to epic fish, +10 s to reel |
| la caña dorada | golden rod | 1500 | 750 | 40 | lands up to legendary fish, +14 s to reel |

**Tienda de pesca (fishing) — Marina: Bait & gear**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| las migas de pan | bread crumbs | 2 | 1 | — | fish bite sooner; more common fish |
| la lombriz | worm | 4 | 2 | — | more uncommon fish, less junk |
| la gamba | shrimp | 9 | 4 | 10 | ×2 rare fish |
| el calamar | squid | 20 | 10 | 20 | ×2.5 epic, ×3 legendary fish |
| la red de pesca | fishing net | 180 | 90 | 8 | 25% chance of a second fish |
| el sombrero de pescador | fishing hat | 120 | 60 | 5 | +1 defence; fish bite 40% sooner, more rare fish |

**Tienda de pesca (fishing) — Marina: Fish**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| la sardina | sardine | 10 | 5 | — | common; eat: +15 hunger |
| el boquerón | anchovy | 10 | 5 | — | common, pond; eat: +12 hunger |
| la carpa | carp | 16 | 8 | — | common, pond; eat: +22 hunger |
| la trucha | trout | 20 | 10 | — | common, river; eat: +25 hunger |
| la lubina | sea bass | 32 | 16 | — | uncommon; eat: +30 hunger |
| el salmón | salmon | 40 | 20 | — | uncommon, river; eat: +35 hunger |

**La mina (mining) — Don Ernesto, outside the mine**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| el pico | pickaxe | 40 | 20 | — | breaks stone |
| el pico de hierro | iron pickaxe | 220 | 110 | 8 | breaks ore veins, +3 s per word |
| el pico de acero | steel pickaxe | 700 | 350 | 20 | breaks crystal rocks, +6 s per word |
| el pico de diamante | diamond pickaxe | 2500 | 1250 | 40 | breaks everything, finds sapphires and diamonds, +10 s per word |
| el casco de minero | miner's helmet | 150 | 75 | 5 | +2 defence; lamp shows the first letter of each rock, ×2 relics |

**Found, caught or grown (sell them in any shop; fish marked with a price are also sold by Marina)**

| Item | English | Price | Sells for | Level | What it does |
|---|---|---|---|---|---|
| la bota vieja | old boot | — | 1 | — | junk |
| la sardina | sardine | 10 | 5 | — | common; eat: +15 hunger |
| el boquerón | anchovy | 10 | 5 | — | common, pond; eat: +12 hunger |
| la carpa | carp | 16 | 8 | — | common, pond; eat: +22 hunger |
| la trucha | trout | 20 | 10 | — | common, river; eat: +25 hunger |
| la perca | perch | 28 | 14 | — | uncommon, pond; eat: +28 hunger |
| la lubina | sea bass | 32 | 16 | — | uncommon; eat: +30 hunger |
| el salmón | salmon | 40 | 20 | — | uncommon, river; eat: +35 hunger |
| la dorada | gilt-head bream | 36 | 18 | — | uncommon, pond; eat: +32 hunger |
| el cangrejo | crab | 60 | 30 | — | rare, river; eat: +30 hunger |
| el bacalao | cod | 64 | 32 | — | rare; eat: +40 hunger |
| el atún | tuna | 90 | 45 | — | rare, pond; eat: +50 hunger |
| la anguila | eel | 140 | 70 | — | epic, river; eat: +45 hunger |
| el pulpo | octopus | 160 | 80 | — | epic, pond; eat: +55 hunger |
| el pez espada | swordfish | 180 | 90 | — | epic; eat: +60 hunger |
| la carpa koi | koi carp | 400 | 200 | — | legendary, pond; eat: +40 hunger |
| el pez rúnico | rune fish | 600 | 300 | — | legendary, river; eat: +80 hunger |
| la piedra | stone | — | 1 | — | sell it |
| el carbón | coal | — | 4 | — | sell it |
| el cobre | copper ore | — | 8 | — | sell it |
| el hierro | iron ore | — | 15 | — | sell it |
| la plata | silver | — | 30 | — | sell it |
| la pepita de oro | gold nugget | — | 60 | — | sell it |
| la esmeralda | emerald | — | 90 | — | sell it |
| el rubí | ruby | — | 120 | — | sell it |
| el zafiro | sapphire | — | 150 | — | sell it |
| el diamante | diamond | — | 300 | — | sell it |
| la punta de flecha | flint arrowhead (relic) | — | 60 | — | sell it |
| el fósil | fossil (relic) | — | 80 | — | sell it |
| la moneda romana | Roman coin (relic) | — | 120 | — | sell it |
| el ánfora antigua | ancient amphora (relic) | — | 200 | — | sell it |
| el pez | fish | — | 6 | — | +30 hunger |
| la naranja | orange | — | 2 | — | +10 hunger |
| la madera | wood | — | 4 | — | sell it |
| la piel de lobo | wolf pelt | — | 15 | — | sell it |
| el trigo | wheat | — | 9 | — | +5 hunger |
| la lechuga | lettuce | — | 15 | — | +5 hunger |
| el tomate | tomato | — | 24 | — | +6 hunger |
| la zanahoria | carrot | — | 30 | — | +7 hunger |
| la fresa | strawberry | — | 55 | — | +9 hunger |
| la uva | grape | — | 90 | — | +12 hunger |
| la aceituna | olive | — | 140 | — | +16 hunger |

## Weapons

All sold in the **Armería** (east street, next to the Herrería — go inside, talk to Rodrigo or click the
menu board). The shop has three tabs: **Espadas**, **Hachas**, **A distancia**. Each weapon needs a
**character level**; locked ones are greyed out with a padlock and show the level needed.
Damage = attack; chop = tree damage per hit (fists 1).

**Espadas (blades)**

| Lv | Weapon | Price | Damage |
|---|---|---|---|
| 1 | Puños (fists) | — | 1 |
| 5 | el palo (stick) | 25 | 2 |
| 10 | el cuchillo de cocina (kitchen knife) | 60 | 3 |
| 15 | la daga (dagger) | 150 | 4 |
| 20 | la espada corta (short sword) | 300 | 6 |
| 25 | la espada (sword) | 550 | 8 |
| 30 | el sable (sabre) | 900 | 10 |
| 35 | el estoque (rapier) | 1,400 | 12 |
| 40 | la espada toledana (Toledo sword) | 2,200 | 15 |
| 45 | el mandoble (greatsword) | 3,200 | 18 |
| 50 | la Tizona (El Cid's sword) | 5,000 | 22 |
| 60 | la Colada (El Cid's second sword) | 8,000 | 27 |

**Hachas (axes — also chop trees)**

| Lv | Weapon | Price | Damage | Chop |
|---|---|---|---|---|
| 10 | el hacha de mano (hatchet) | 120 | 4 | 2 |
| 20 | el hacha (axe) | 450 | 7 | 3 |
| 35 | el hacha de guerra (battle axe) | 1,300 | 12 | 3 |
| 50 | el hacha doble (double axe) | 4,000 | 20 | 5 |

**A distancia (ranged — 8-tile reach; bows/crossbows shoot arrows, the sling stones, guns bullets)**

| Lv | Weapon | Price | Damage |
|---|---|---|---|
| 5 | la honda (sling) | 50 | 2 |
| 10 | el arco corto (short bow) | 160 | 3 |
| 15 | el arco (bow) | 300 | 5 |
| 25 | el arco largo (longbow) | 700 | 8 |
| 30 | la ballesta (crossbow) | 1,100 | 11 |
| 40 | la ballesta pesada (heavy crossbow) | 2,000 | 14 |
| 50 | el arcabuz (arquebus) | 3,500 | 18 |
| 60 | la pistola de chispa (flintlock pistol) | 5,500 | 22 |
| 70 | el mosquete (musket) | 8,000 | 27 |
| 80 | el revólver (revolver) | 12,000 | 32 |
| 90 | el rifle | 18,000 | 40 |

There is **no durability or upgrading yet** (in the planner). Enchanting is at La Torre Rúnica.

## Armour & gear

Equip from the bag; take off by clicking the slot in the profile. Hat/helmet and cloak show on your character.

| Slot | Item | Shop | Price | Bonus |
|---|---|---|---|---|
| Cabeza (head) | el sombrero | Tienda | 45 | DEF 1 |
| | el casco (helmet) | Herrería | 90 | DEF 2 |
| Cuello (neck) | el collar | Tienda | 90 | +3 mana |
| Espalda (back) | la capa | Tienda | 70 | DEF 1 |
| Pecho (chest) | el chaleco | Tienda | 60 | DEF 2 |
| | la cota de malla (chainmail) | Herrería | 150 | DEF 3 |
| | el peto (breastplate) | Herrería | 260 | DEF 5 |
| Piernas (legs) | los pantalones | Tienda | 50 | DEF 1 |
| | las grebas (greaves) | Herrería | 110 | DEF 2 |
| Muñecas (wrists) | la pulsera | Tienda | 55 | +2 mana |
| | los brazales (bracers) | Herrería | 70 | DEF 1 |
| Mano secundaria (off hand) | el escudo de madera | Herrería | 60 | DEF 2 |
| | el escudo | Herrería | 120 | DEF 3 |
| | el escudo de hierro | Herrería | 220 | DEF 5 |
| Mano principal (main hand) | any weapon | Armería | | |

**Armour tiers (Herrería).** Six tiers, each with 5 pieces (head, chest, legs, wrists, shield), locked by level. The Herrería has one tab per tier.

| Tier | Level | Head | Chest | Legs | Wrists | Shield | Pieces |
|---|---|---|---|---|---|---|---|
| Tela (cloth) | 1 | DEF 1 · 20 | DEF 2 · 40 | DEF 2 · 30 | DEF 1 · 16 | DEF 2 · 30 | capucha, túnica, pantalones, muñequeras, escudo de madera |
| Cuero (leather) | 5 | 2 · 60 | 4 · 120 | 3 · 90 | 1 · 48 | 3 · 90 | gorro, chaleco, pantalones, brazales, escudo |
| Malla (chainmail) | 15 | 3 · 180 | 6 · 360 | 4 · 270 | 2 · 144 | 4 · 270 | capucha, cota de malla, calzas, brazales, escudo reforzado |
| Hierro (iron) | 25 | 5 · 450 | 10 · 900 | 8 · 675 | 3 · 360 | 8 · 675 | casco, coraza, grebas, brazales, escudo |
| Toledo (Toledo steel) | 40 | 8 · 1,200 | 16 · 2,400 | 12 · 1,800 | 5 · 960 | 12 · 1,800 | yelmo, coraza, grebas, brazales, escudo |
| Rúnico (rune) | 60 | 12 · 3,500 | 24 · 7,000 | 18 · 5,250 | 7 · 2,800 | 18 · 5,250 | yelmo, coraza, grebas, brazales, escudo |

(Numbers are defence · price.) Upgrades, durability and repairs are not built yet.

## XP for every level (1–100)

Levels keep going after 100 (the formula is 80 × level^1.4).

| Level | XP needed | Total XP to reach the start of this level |
|---|---|---|
| 1 → 2 | 80 | 0 |
| 2 → 3 | 211 | 80 |
| 3 → 4 | 372 | 291 |
| 4 → 5 | 557 | 663 |
| 5 → 6 | 761 | 1,220 |
| 6 → 7 | 983 | 1,981 |
| 7 → 8 | 1,220 | 2,964 |
| 8 → 9 | 1,470 | 4,184 |
| 9 → 10 | 1,734 | 5,654 |
| 10 → 11 | 2,010 | 7,388 |
| 11 → 12 | 2,296 | 9,398 |
| 12 → 13 | 2,594 | 11,694 |
| 13 → 14 | 2,901 | 14,288 |
| 14 → 15 | 3,219 | 17,189 |
| 15 → 16 | 3,545 | 20,408 |
| 16 → 17 | 3,880 | 23,953 |
| 17 → 18 | 4,224 | 27,833 |
| 18 → 19 | 4,576 | 32,057 |
| 19 → 20 | 4,936 | 36,633 |
| 20 → 21 | 5,303 | 41,569 |
| 21 → 22 | 5,678 | 46,872 |
| 22 → 23 | 6,060 | 52,550 |
| 23 → 24 | 6,449 | 58,610 |
| 24 → 25 | 6,845 | 65,059 |
| 25 → 26 | 7,248 | 71,904 |
| 26 → 27 | 7,657 | 79,152 |
| 27 → 28 | 8,072 | 86,809 |
| 28 → 29 | 8,494 | 94,881 |
| 29 → 30 | 8,922 | 103,375 |
| 30 → 31 | 9,355 | 112,297 |
| 31 → 32 | 9,795 | 121,652 |
| 32 → 33 | 10,240 | 131,447 |
| 33 → 34 | 10,691 | 141,687 |
| 34 → 35 | 11,147 | 152,378 |
| 35 → 36 | 11,609 | 163,525 |
| 36 → 37 | 12,076 | 175,134 |
| 37 → 38 | 12,548 | 187,210 |
| 38 → 39 | 13,025 | 199,758 |
| 39 → 40 | 13,508 | 212,783 |
| 40 → 41 | 13,995 | 226,291 |
| 41 → 42 | 14,487 | 240,286 |
| 42 → 43 | 14,984 | 254,773 |
| 43 → 44 | 15,486 | 269,757 |
| 44 → 45 | 15,993 | 285,243 |
| 45 → 46 | 16,504 | 301,236 |
| 46 → 47 | 17,020 | 317,740 |
| 47 → 48 | 17,540 | 334,760 |
| 48 → 49 | 18,065 | 352,300 |
| 49 → 50 | 18,594 | 370,365 |
| 50 → 51 | 19,127 | 388,959 |
| 51 → 52 | 19,665 | 408,086 |
| 52 → 53 | 20,207 | 427,751 |
| 53 → 54 | 20,753 | 447,958 |
| 54 → 55 | 21,303 | 468,711 |
| 55 → 56 | 21,857 | 490,014 |
| 56 → 57 | 22,416 | 511,871 |
| 57 → 58 | 22,978 | 534,287 |
| 58 → 59 | 23,544 | 557,265 |
| 59 → 60 | 24,115 | 580,809 |
| 60 → 61 | 24,689 | 604,924 |
| 61 → 62 | 25,267 | 629,613 |
| 62 → 63 | 25,849 | 654,880 |
| 63 → 64 | 26,434 | 680,729 |
| 64 → 65 | 27,024 | 707,163 |
| 65 → 66 | 27,617 | 734,187 |
| 66 → 67 | 28,213 | 761,804 |
| 67 → 68 | 28,813 | 790,017 |
| 68 → 69 | 29,417 | 818,830 |
| 69 → 70 | 30,025 | 848,247 |
| 70 → 71 | 30,636 | 878,272 |
| 71 → 72 | 31,250 | 908,908 |
| 72 → 73 | 31,868 | 940,158 |
| 73 → 74 | 32,489 | 972,026 |
| 74 → 75 | 33,114 | 1,004,515 |
| 75 → 76 | 33,742 | 1,037,629 |
| 76 → 77 | 34,374 | 1,071,371 |
| 77 → 78 | 35,009 | 1,105,745 |
| 78 → 79 | 35,647 | 1,140,754 |
| 79 → 80 | 36,288 | 1,176,401 |
| 80 → 81 | 36,933 | 1,212,689 |
| 81 → 82 | 37,581 | 1,249,622 |
| 82 → 83 | 38,232 | 1,287,203 |
| 83 → 84 | 38,887 | 1,325,435 |
| 84 → 85 | 39,544 | 1,364,322 |
| 85 → 86 | 40,205 | 1,403,866 |
| 86 → 87 | 40,868 | 1,444,071 |
| 87 → 88 | 41,535 | 1,484,939 |
| 88 → 89 | 42,205 | 1,526,474 |
| 89 → 90 | 42,878 | 1,568,679 |
| 90 → 91 | 43,554 | 1,611,557 |
| 91 → 92 | 44,233 | 1,655,111 |
| 92 → 93 | 44,915 | 1,699,344 |
| 93 → 94 | 45,600 | 1,744,259 |
| 94 → 95 | 46,288 | 1,789,859 |
| 95 → 96 | 46,979 | 1,836,147 |
| 96 → 97 | 47,673 | 1,883,126 |
| 97 → 98 | 48,369 | 1,930,799 |
| 98 → 99 | 49,069 | 1,979,168 |
| 99 → 100 | 49,771 | 2,028,237 |
| 100 → 101 | 50,477 | 2,078,008 |

## The dungeon: La Ciudadela del Sol

A Machu Picchu-style stone citadel at the end of the forest path (east, across the bridge).
**You walk through it.** Press E at the doorway to enter the first hall. Each hall has its **boss standing at the
back** (a different look for every floor: a mossy golem, a spider queen, a troll king, a hooded sorcerer, an ice
king, a feathered serpent, a lava giant, a mirror witch, a black knight, a demon king) and a **staircase** in the
top-right corner. Walk up to the boss and press E to fight. The stairs to the next floor open once that floor's
boss is beaten; the doormat at the bottom takes you back down (or outside from floor 1). **Beaten bosses stay
in their halls and can be fought again** for practice (a rematch pays 40%). Each boss needs a character level
(5, 10, 15 ... 50). **A boss fight is a unit test on that floor's topic:** the boss falls after a set number of right
answers (floor 1: 8, then one more each floor, floor 10: 17), whatever your level or weapon, so it can't be
one-shot. Pick a move, then answer the Spanish question within 12 seconds (keys 1–4 work). **No translations
or hints.** The boss only strikes back when you get one wrong or run out of time: each hit takes 12% + 1% per
floor of your max HP (13%–22%; armour softens it by up to 40%), so about 5–8 mistakes and you're out. Lose =
10% of your gold and you leave with half HP. Under the boss: "Faltan 5 · 3/4 bien" = right answers still needed,
and your score so far.

**Your grade at the end:** Sobresaliente (90%+ right), Notable (75%+), Bien (60%+), Aprobado. Better grades pay
more: rewards × (0.6 + 0.6 × your accuracy).

| Move | Effect |
|---|---|
| Atacar | A right answer = one bar off the boss. A strong or enchanted weapon gives a chance (up to 25%) of a critical: two bars. Vampiro heals, Hielo may freeze the boss |
| Hechizo | Choose one of the spells on your bar, then spell its word letter by letter before the timer ends. A wrong letter fizzles |
| Defender | A right answer heals 8% of your HP and halves the next hit |
| Comer | Eat your best food (no question): heals half its value |
| Huir | Leave the battle |

| Floor | Level | Boss | HP | Hits for | Tests | Reward |
|---|---|---|---|---|---|---|
| 1 | 5 | El Guardián de Piedra | 58 | 4 | Basic words | 40 gold + 60 Lexa |
| 2 | 10 | La Reina Araña | 86 | 6 | Food and animals | 120 |
| 3 | 15 | El Rey Trol | 114 | 8 | Ser or estar | 180 |
| 4 | 20 | El Brujo de la Niebla | 142 | 10 | Questions and replies | 240 |
| 5 | 25 | El Rey de Hielo | 170 | 12 | Past tense | 300 |
| 6 | 30 | La Serpiente Emplumada | 198 | 14 | Future tense | 360 |
| 7 | 35 | El Gigante de Lava | 226 | 16 | Which sentence is in the right order | 420 |
| 8 | 40 | La Bruja del Espejo | 254 | 18 | English sentence → Spanish | 480 |
| 9 | 45 | El Caballero Sin Nombre | 282 | 20 | Everything | 540 |
| 10 | 50 | El Rey Demonio | 310 | 22 | Everything (final) | 600 |

Bosses also give Combat XP (40 × floor).

## Magic (K)

Press **K** for the spellbook. Spells unlock by character level and are learned and levelled up (ranks I–V)
with **Lexa**. Learning costs level × 20 Lexa; each rank after that costs more. **How to cast:** learned spells go onto the
**spell bar**, the six squares above the XP bar. Press **1, 2, 3, 4, 5 or 6** (or click the square) to cast
the spell in that slot at the nearest animal. In the spellbook, the number button on each spell shows its slot;
click it to move the spell to the next slot. A slot turns blue when you lack the mana and grey with a countdown
while the spell recharges. **▶** in the spellbook also casts it now. To cast, click the letters of the
spell's word **in order**; one wrong letter and it fizzles ("¡Fsss!").

| Lv | Spell | Word | Mana | Effect (rank I → V) |
|---|---|---|---|---|
| 25 | Chispa (spark) | chispa | 3 | 16 → 40 fire damage |
| 30 | Escudo de luz (light shield) | escudo | 4 | Blocks the next hit |
| 35 | Rayo (lightning) | rayo | 6 | 35 → 75 damage to one enemy |
| 40 | Hielo (ice) | hielo | 5 | Freezes the enemy (3–7 s; one boss turn) |
| 45 | Curación (heal) | curar | 5 | Heals 18 → 50 HP |
| 55 | Terremoto (earthquake) | terremoto | 8 | 28 → 60 damage to every enemy nearby |
| 70 | Meteoro (meteor) | meteoro | 12 | 70 → 150 damage; 60 s cooldown (4 turns in battle) |

## Enchanting: La Torre Rúnica

Talk to **Doña Runa** or use **el altar rúnico**. Pick something you are wearing, then an enchantment.
One enchantment per item (a different one replaces it); ranks I–III cost **100 / 400 / 1k Lexa**.

| Encantamiento | On | Effect per rank |
|---|---|---|
| Afilado (sharpness) | Weapons | +2 damage |
| Fuego (fire) | Weapons | +1 damage (burns) |
| Hielo (ice) | Weapons | Hits slow animals for 1.5 s; 15% chance to freeze a boss for a turn |
| Protección | Armour | +1 defence |
| Vampiro | Weapons | Heal 1 HP per hit (2 in battle) |
| Suerte (luck) | Weapons or armour | +10% Lexa from everything |

## Quests (J)

WoW-style quests. People with a **yellow !** over their head have a quest for you; a **grey !** means they will
have one at a higher level; a **?** means you can hand one in. Talk to them (E), read the quest (English, with the
key Spanish in purple) and press **Aceptar**. Objectives fill in by themselves as you play; the tracker under the
minimap shows your next steps, **? name** (who to hand each quest in to; yellow when it's ready) and up to two
**! quest · name** lines (quests you can pick up, and from whom). **Click any tracker entry** to open it in the quest
log; the globe button there switches the title and objectives to English. **J** opens the quest log (Activas /
Hechas, Seguir = pin to the tracker, Abandonar).

**The dotted line:** your newest quest that has somewhere to go draws a **yellow dotted line** along the streets on
the minimap and the big map (M), from you to the target, with a **?** marker at the end. The target is the hand-in
person once the quest is done; otherwise the person, object or building of the next objective (a building's door if
they're inside). If no active quest has somewhere to go, the line leads to the **nearest person with a new quest (!)**.
Objectives with no fixed place ("Read 5 things") have no line of their own.

**Markers on the maps:** every **!** (new quest) and **?** (quest to hand in) shows on the minimap; people farther
away are **pinned to the minimap's rim** in their direction (like WoW), and so is the yellow dot of your quest target.
On the big map the ! and ? are drawn **in front of** the name plates.

**Counting:** "Read N things" counts each *different* thing you read after accepting the quest (each step shows
"2/5"); "Talk to N people" counts each person once. Rewards: XP (a share of the level: S 10%, M 20%, L 35%, XL 60%), gold, sometimes Lexa and an item.

- The first quest starts by itself when you arrive (go and talk to Abuela Rosa). Her next one is **El abecedario**,
  the first lesson. The early quests each send you to **practise** something (a lesson in an activity) or show you how
  to raise a skill **without** an activity (reading, chopping, farming, exploring, fighting).
- **74 story quests** so far (the early ones were redone: no more bag, house or pet errands), from "Un extraño en Valdeluz" to "Otros valles". **Every quest in order, with what it
  teaches, and the order of the lessons: [QUEST_LIST.md](QUEST_LIST.md)** (made by `python Tools/list_quests.py`).
  The full plan of 124 is in [EXPANSION_PLAN.md](EXPANSION_PLAN.md) section 6.
- Each boss has a **"La preparación"** quest and will only fight once you've played that floor's training
  activities (Sabia tells you which are missing).
- **Daily quests:** the board in the town hall (el tablón, or the mayor) offers **4 dailies a day** from a pool of 10
  (word of the day, cook, catch fish, fell trees, deliver letters, defeat monsters, cure patients, the news, read a
  tale, win at dice). They reset each real day; unfinished ones expire.

## Spanish audio

Every Spanish line can be heard (the speaker buttons, the crier, and anything else that speaks).
- **Recorded clips** (about 1,450) for the level-1 words, dialogue, items, villagers and places: they play instantly.
- **Everything else is spoken live** by the Windows Spanish voice (Settings → Time & language → Speech → add Spanish),
  then saved, so each sentence is only generated once.
- **The new activities talk:** Simón's commands, Luna's hiding places, the postman's addresses, the clock times, Carmen's
  recipe steps, the patients, the customers, the painter, the pedlar, the gym calls, the suspects, Luna's mother, the
  carpenter, the dice players' bids and the word of the day at the end are all spoken. The library tale, the pen-pal
  letters, the clock and the patients also have a 🔊 button to hear them again.

## Potions, dishes and strength

| Item | How to get it | Effect |
|---|---|---|
| La poción de salud (health potion) | Don Remedio's shop (40 gold) or curing 4+ patients | +15 HP |
| La poción de maná (mana potion) | Don Remedio's shop (40 gold) or curing all 6 | +8 mana |
| El elixir | Don Remedio's shop (140 gold, level 15) | +40 HP, +20 mana |
| La ensalada, los huevos fritos, la sopa de pescado, la tortilla de patatas, el gazpacho | Cooked in Carmen's kitchen | +30 to +70 hunger (better than shop food) |

Click a potion in the bag to drink it. **Fuerza** (Strength) is a stat raised at the gym (+1 for 15 of 20): each
point adds 3% to your attack with fists and weapons. It shows in your profile.

## Not built yet

The five new zones (the harbour, the mountains, the ruins, the fair and the island) and their activities, the rest
of the planned quests, collections, story scenes, gear upgrades (+1…+10), durability, repairs and music in battle.
These are all in [PLANNER.md](PLANNER.md) and [EXPANSION_PLAN.md](EXPANSION_PLAN.md).

# Runes of Speech — Expansion Plan

A build plan for the next stage of the game: a lesson curriculum, about 30 new activities that each play
differently, new buildings and zones, a quest system, and 124 quests in order.
**Nothing in this file is built yet** unless it is marked *(exists)*. What exists today is in
[GAME_GUIDE.md](GAME_GUIDE.md); the storyline the quests follow is in [STORY.md](STORY.md).

Contents: [1 Design rules](#1-design-rules) · [2 Lesson curriculum](#2-lesson-curriculum) ·
[3 New activities](#3-new-activities) · [4 New places](#4-new-places) · [5 Quest system](#5-quest-system) ·
[6 The quests](#6-the-quests) · [7 Build order](#7-build-order) · [8 Notes for whoever builds it](#8-notes-for-whoever-builds-it) · [9 Card game opponent and audio](#9-two-things-that-sound-expensive-but-arent)

---

## 1. Design rules

1. **Bosses are tests, never lessons.** A boss may only ask what the player has already been able to practise
   in an activity. Every lesson unit below lists its training activities and the floor that tests it. If a
   boss question type has no training activity, build the activity first or drop the question type.
2. **Every lesson has at least two training activities, and they must not share a mechanic.** One should be
   calm (no timer), one can be fast.
3. **No two activities share a core mechanic.** The game already has these seven; new activities must not be
   another version of them:

   | Mechanic already used | Where |
   |---|---|
   | Pick 1 of 4 answers | archery, watering, bosses, parts of mining |
   | Put word tiles in order | fishing, music, conversation replies |
   | Spell letter by letter | spells, mining |
   | Timed left/right or 1–4 sorting | ¿Ser o estar?, ¿El o la?, ¿Tú o usted? |
   | Memory flip | Las parejas |
   | Catch falling things | La cosecha de palabras |
   | Stop a moving marker | the verb forge's hammer |

   Each new activity in section 3 names its mechanic. If two would end up feeling alike, merge them.
4. **The Spanish must be the way you play, not a quiz stapled on.** Good: the recipe is written as commands, so
   reading the commands *is* cooking. Bad: answer a question, then a minigame unrelated to it.
5. **Use the world.** Prefer activities that happen in the village itself (deliveries, hide and seek, herding)
   over another window. Aim for at least a third of new activities to be played outside a window.
6. **Use the word bank.** Activities take their words and sentences from the player's lesson choice
   (`Lessons.Words()`, `Lessons.Sentences()`), or from a generator (`Conjugator`), so they never run dry.
   Hand-written content is for dialogue and puzzles only.
7. **Short rounds.** One round is 45–120 seconds. Longer things (detective cases, the card game) save between steps.
8. **Every activity trains a named skill** on the profile's Idioma or Oficios tab, and several of the unused
   skills should finally get a use: Comprensión (Listening), Cocina (Cooking), Artesanía (Crafting), Exploración.

---

## 2. Lesson curriculum

Twenty-four units, in the order a learner should meet them. "Trained in" lists every activity that teaches
the unit: *(exists)* ones first, then new ones by their code from section 3. "Tested on" is the citadel floor
whose boss may ask it.

| Unit | Lesson | Level band | Trained in | Tested on |
|---|---|---|---|---|
| U01 | Names of everyday things (village, home) | 1–5 | Leer, Las parejas, Tiro con arco *(exist)*; N25 El naturalista | Floor 1 |
| U02 | El / la / los / las; plurals | 1–5 | ¿El o la?, La mina *(exist)*; N13 El pastor | Floor 1 |
| U03 | Greetings and basic phrases | 1–5 | Conversación *(exists)*; N29 La carta | Floor 1 |
| U04 | Numbers 1–100, prices | 3–10 | El bingo *(exists)*; N06 El regateo, N07 Los dados | Floor 2 |
| U05 | Food and animals | 3–10 | La cosecha, El intruso *(exist)*; N05 La cocina, N13 El pastor | Floor 2 |
| U06 | Colours, clothes, adjective agreement (rojo / roja / rojos) | 5–10 | N11 La modista, N12 El mural, N08 Baraja de runas | Floor 2 |
| U07 | Ser vs estar | 10–15 | ¿Ser o estar? *(exists)*; N25 El naturalista (descriptions), N10 La botica (estar + state) | Floor 3 |
| U08 | The body, "me duele", tener + feelings | 10–15 | N10 La botica, N02 Simón dice | Floor 3 |
| U09 | Where things are: prepositions of place | 10–15 | N04 El escondite, N26 Mi casa, N12 El mural | Floor 3 |
| U10 | Question words (qué, quién, dónde, cuándo, por qué, cómo, cuánto) | 15–20 | N09 El detective, N17 El laberinto | Floor 4 |
| U11 | Tú vs usted | 15–20 | ¿Tú o usted? *(exists)*; N29 La carta (formal and informal letters) | Floor 4 |
| U12 | Replying in conversation | 15–20 | Conversación *(exists)*; N09 El detective, N07 Los dados | Floor 4 |
| U13 | Telling the time, days, routine; reflexive verbs (me levanto) | 15–20 | N01 El reloj, N32 El día de Luna | Floor 4 |
| U14 | Present tense, regular and irregular | 20–25 | La forja de verbos *(exists)*; N08 Baraja de runas | Floor 5 |
| U15 | Past: pretérito | 20–25 | La forja *(exists)*; N09 El detective | Floor 5 |
| U16 | Past: imperfecto, and pretérito vs imperfecto | 22–27 | N09 El detective, N22 La biblioteca (stories) | Floor 5 |
| U17 | Future, and "ir a" + verb | 25–30 | La forja *(exists)*; N18 El adivino, N19 El pronóstico | Floor 6 |
| U18 | Commands (imperative, tú and usted) | 25–30 | N02 Simón dice, N05 La cocina, N15 El timonel, N27 El adiestrador | Floor 6 |
| U19 | Directions and getting around | 28–33 | N03 El cartero, N15 El timonel, N16 La excavación | Floor 7 |
| U20 | Long sentences, word order, connectors (porque, pero, cuando) | 30–35 | La pesca, La música *(exist)*; N22 La biblioteca | Floor 7 |
| U21 | Por vs para; a / de / en / con | 30–35 | N17 El laberinto, N03 El cartero | Floor 7 |
| U22 | Comparing: más que, menos que, tan como, el más | 33–38 | N33 Las carreras de caracoles, N06 El regateo | Floor 8 |
| U23 | Gustar and verbs like it; object pronouns (lo, la, le) | 35–40 | N29 La carta, N05 La cocina (orders), N08 Baraja de runas | Floor 8 |
| U24 | Conditional and present subjunctive (quiero que..., ojalá) | 40–50 | N18 El adivino (advanced mode), N09 El detective (late cases), forge (new tenses) | Floors 9–10 |

**Listening** runs through everything once Spanish audio exists: N28 El pregonero, N21 El trovador, bingo with
the call spoken and not shown.

**Changes to the bosses to fit rule 1.** Keep ten floors and the unit-test format. Change what each asks so it
matches the units above, and have every boss draw its questions from the *same generators its training
activities use* (so nothing appears for the first time in a boss fight):

| Floor | Level | Boss | Tests units |
|---|---|---|---|
| 1 | 5 | El Guardián de Piedra | U01–U03 |
| 2 | 10 | La Reina Araña | U04–U06 |
| 3 | 15 | El Rey Trol | U07–U09 |
| 4 | 20 | El Brujo de la Niebla | U10–U13 |
| 5 | 25 | El Rey de Hielo | U14–U16 |
| 6 | 30 | La Serpiente Emplumada | U17–U18 |
| 7 | 35 | El Gigante de Lava | U19–U21 |
| 8 | 40 | La Bruja del Espejo | U22–U23 and translation both ways |
| 9 | 45 | El Caballero Sin Nombre | U01–U23 mixed |
| 10 | 50 | El Rey Demonio | Everything, including U24 |

Add a **"Preparación" board** outside each boss hall (or in the hall, beside the door) listing the units it
tests and which activities train them, with a tick for each activity the player has completed at least once.
A boss refuses to fight until every listed activity has been played once ("Aún no estás preparado.").

---

## 3. New activities

Thirty-one new activities, each with its own mechanic, plus five smaller additions to existing ones. Format: where it is, what it teaches, how it plays, what data it
needs, and what it gives. "World" means it is played outside a window, in the village itself.

### Played in the world

**N01 · El reloj de la plaza (The Plaza Clock)** — telling the time (U13)
- *Where:* a new clock tower on the plaza terrace, with Maese Segundo the clockmaker.
- *Mechanic: drag the clock's hands.* He says a time ("Son las tres y cuarto", "Es la una menos diez"); the
  player drags the hour and minute hands on a big clock face to match, then rings the bell.
- *Rounds:* 8 times, each more awkward (y media, menos cuarto, de la mañana / de la tarde on a 24-hour ring).
- *Data:* a time-to-Spanish generator (hour + y/menos + minutes, cuarto, media, en punto).
- *Rewards:* gold per correct time, bonus for a perfect set. Skills: Comprensión, Vocabulario.

**N02 · Simón dice (Simon Says)** — commands and the body (U08, U18)
- *Where:* the plaza, led by Luna (levels 1–15) and later the drill sergeant at the gym.
- *Mechanic: obey with your own controls.* "¡Salta!" (Space), "¡Agáchate!" (Shift), "¡Corre a la fuente!",
  "¡Gira a la izquierda!", "¡Tócate la cabeza!" (click your character's head), "¡No te muevas!". If the line
  does not start with "Simón dice", doing it loses a life.
- *Rounds:* 12 commands, speeding up. Later sets add negative commands ("No saltes") and usted forms.
- *Data:* about 40 hand-written commands tied to things the player can already do, plus a body-part click map.
- *Rewards:* gold per streak. Skills: Comprensión, Gramática.

**N03 · El cartero (The Postman)** — places, prepositions, directions (U19, U21)
- *Where:* a new post office (La oficina de correos) with Doña Carta.
- *Mechanic: deliver letters around the real village on a timer.* Each letter has an address written as
  directions, not a name: "La casa que está al lado de la panadería", "Sal del correo, gira a la derecha y es
  la segunda puerta", "Para el pescador que vive cerca del estanque". Walk there and press E on the right door
  or person. Wrong door: the resident complains and time is lost.
- *Rounds:* 5 letters per run. Higher lesson levels give longer directions and letters for the east lands.
- *Data:* a table of every door and villager with the phrases that describe where it is (generated from the
  map: neighbours, street, side). Templates for direction sentences.
- *Rewards:* gold per letter, a tip for speed; unlocks the fast-travel carriage after 20 deliveries.
  Skills: Exploración, Lectura.

**N04 · El escondite (Hide and Seek)** — where things are (U09)
- *Where:* anywhere in the village, with Luna (and later the twins).
- *Mechanic: find the hider from a clue.* Luna hides (her sprite is hidden behind or inside an object) and a
  note reads "Estoy detrás del pozo", "Estoy entre la iglesia y el ayuntamiento", "Estoy debajo del puente".
  Go there and press E. Three rounds; each wrong search costs time.
- *Data:* a list of hiding spots, each with one or more preposition phrases built from nearby named objects.
- *Rewards:* sweets from Luna, gold. Skills: Exploración, Vocabulario.

**N13 · El pastor (The Shepherd)** — animals, numbers, plurals, "hay" (U02, U05)
- *Where:* new sheep pastures in La Sierra (zone B), with Paco the shepherd and his dog.
- *Mechanic: herd animals into pens.* Sheep, goats and chickens wander a field; they run away from the
  player. The order reads "Tres ovejas en el corral rojo y dos cabras en el corral azul". Walk around them to
  push them through the right gates. The gate signs and a counter ("Hay dos ovejas") are in Spanish.
- *Data:* order templates with numbers 1–10, animal plurals and colours.
- *Rewards:* wool and cheese to sell, gold. Skills: Agricultura, Vocabulario.

**N15 · El timonel (The Helmsman)** — commands and directions (U18, U19)
- *Where:* the harbour (zone A); Capitán Bravo's boat.
- *Mechanic: steer a boat.* The player is the helmsman on a small sea map with rocks and buoys. The captain
  shouts orders: "¡A babor!", "¡Todo recto!", "¡Gira al norte!", "¡Para!", "¡Más despacio!". Follow them to
  reach the island or a fishing ground without hitting rocks; an order ignored for 3 seconds costs hull.
- *Data:* about 30 orders with the steering each expects; three sea maps.
- *Rewards:* opens sea fishing and the island; gold per trip. Skills: Exploración, Comprensión.

**N25 · El naturalista (The Naturalist)** — descriptions, ser/estar (U01, U07)
- *Where:* given by Doña Flora at the new library; played all over the world.
- *Mechanic: find and sketch the thing described.* The notebook gives a description, not a name: "Es pequeño
  y naranja. Tiene cuatro patas. Está cerca de la fuente." Find it and press a "sketch" key while facing it.
  Entries cover animals, trees, rocks, buildings and people.
- *Data:* for each sketchable thing, a few descriptive sentences (colour, size, where it is). 60 entries.
- *Rewards:* a filled notebook page (a collection), gold, and rare entries give Lexa. Skills: Exploración, Lectura.

**N27 · El adiestrador (The Trainer)** — tú commands (U18)
- *Where:* the pet shop yard, with Lucía. Needs a pet.
- *Mechanic: teach your own pet tricks.* Say a command by choosing it from a wheel ("¡Siéntate!", "¡Ven
  aquí!", "¡Salta!", "¡Dame la pata!", "¡Busca la pelota!") at the moment the pet is ready (it looks at you).
  The pet does the trick in the world. Tricks learned stay learned; a trained pet can fetch dropped items.
- *Data:* 12 tricks with their commands and a simple pet animation each.
- *Rewards:* pet bond levels (the pet gains small perks: finds coins, carries wood). Skill: Conversación.

**N26 · Mi casa (My House)** — home words, prepositions, este / ese / aquel (U09)
- *Where:* your house, with a new carpenter (see La carpintería).
- *Mechanic: furnish a room by instruction, then freely.* The carpenter's list reads "Pon la mesa en el
  centro", "La lámpara va encima de la mesa", "Esa silla, a la izquierda de la ventana". Drag furniture to
  match. Once a list is done the furniture is yours to place however you like.
- *Data:* furniture items (new items in the carpenter's shop), instruction templates.
- *Rewards:* a house that gives rest bonuses (more HP and mana from sleeping). Skill: Artesanía.

### Played at a table or counter (each with its own mechanic)

**N05 · La cocina de Carmen (Carmen's Kitchen)** — commands, food, amounts (U05, U18, U23)
- *Where:* a kitchen added behind the bakery.
- *Mechanic: cook by following written steps.* A kitchen scene with ingredients, a knife, a pan, a pot and
  an oven. The recipe is a list of commands: "Corta dos tomates", "Añade una pizca de sal", "Mezcla la
  harina con el agua", "Hornéalo diez minutos". Do each step by dragging the right thing to the right tool
  the right number of times. Wrong ingredient or amount spoils the dish.
- *Later:* customers order instead ("Me gustaría una tortilla sin cebolla") and you choose the recipe.
- *Data:* 20 recipes as command lists; ingredient and tool sprites.
- *Rewards:* the cooked food (better than shop food), gold from orders. Skill: Cocina (finally used).

**N06 · El regateo (Haggling)** — numbers, prices, comparing (U04, U22)
- *Where:* a travelling merchant's stall in the plaza (he sells rare items only by haggling).
- *Mechanic: a bargaining duel on a price bar.* He names a price in words ("¡Ochenta y cinco monedas!").
  Type or dial your offer; he answers with a phrase that tells you how close you are ("¡Demasiado barato!",
  "Un poco más", "¡Casi!", "Trato hecho"). He has hidden patience; insulting offers end the deal.
- *Data:* number-to-words (exists in bingo), about 20 reaction phrases mapped to how far apart you are.
- *Rewards:* the item at the price you won. Skills: Comercio, Comprensión.

**N07 · Los dados mentirosos (Liar's Dice)** — numbers, "hay", "creo que / no creo" (U04, U12)
- *Where:* a table in the tavern, against two regulars.
- *Mechanic: a bluffing game.* Everyone rolls hidden dice. On your turn, raise the bid ("Hay tres cincos")
  or call the bluff ("¡No te creo!"). Bids are made by building the phrase: number + face. Opponents speak
  their bids in Spanish and have personalities (one always bluffs on sixes).
- *Data:* dice logic, bid phrases, two AI opponents.
- *Rewards:* gold wagers. Skills: Comprensión, Conversación.

**N08 · Baraja de runas (Rune Cards)** — agreement and verb forms, as a card game (U06, U14, U23)
- *Where:* the tavern's back room; cards are won from quests, bosses and booster packs.
- *Mechanic: a collectible card battler.* Cards are words: nouns (creatures with health), adjectives
  (boosts), verbs (actions). An adjective only sticks to a noun it agrees with ("gata" + "negra", not
  "negro"); a verb card must be played in the form that matches the noun ("los lobos" + "atacan"). A wrong
  match fizzles and wastes the turn. First to empty the other's rune stones wins.
- *Data:* about 120 cards built from the word bank (gender, number and verb forms come from `Conjugator`
  and the articles); 8 opponents with themed decks.
- *Rewards:* cards, a ranking ladder, gold. Skills: Gramática, a new card collection page.

**N09 · El detective (The Detective)** — past tenses, question words (U10, U12, U15, U16)
- *Where:* the town hall (reopened), with Inspectora Pista.
- *Mechanic: question suspects and catch the contradiction.* A small mystery ("¿Quién robó el queso?").
  Choose question words to ask each suspect; they answer in the past ("Yo estaba en la taberna cuando
  ocurrió", "Fui al mercado a las tres"). Statements go into a notebook. Drag two statements together that
  cannot both be true to accuse. Later cases turn on pretérito vs imperfecto ("estaba" vs "estuve").
- *Data:* 10 hand-written cases, each with 3–4 suspects, 10–14 statements and one contradiction.
- *Rewards:* gold and reputation per case; a detective's hat. Skills: Lectura, Gramática.

**N10 · La botica (The Apothecary)** — the body, "me duele", estar + state (U07, U08)
- *Where:* a new apothecary shop, with Don Remedio.
- *Mechanic: click the body, then mix the cure.* A patient says what is wrong ("Me duele la rodilla",
  "Tengo fiebre", "Estoy mareado"). Click the right place on a body diagram, then make the remedy by
  combining the herbs the prescription card names in Spanish.
- *Data:* 30 complaints mapped to body parts and remedies; herb items (some grown on your farm).
- *Rewards:* potions you keep (healing, mana), gold. Skills: Vocabulario, Artesanía.

**N11 · La modista (The Dressmaker)** — clothes, colours, agreement (U06)
- *Where:* a new tailor's shop, with Doña Aguja.
- *Mechanic: dress a mannequin to order.* A customer asks for "una falda roja, unas botas negras y un
  sombrero pequeño". Pick each garment and dye it from a rack. The trap is agreement: the labels on the dye
  pots read rojo / roja / rojos / rojas and only the right one fits the garment.
- *Data:* garment sprites in layers (the character layers already support this), order templates.
- *Rewards:* clothes you can wear (cosmetic), gold. Skills: Vocabulario, Artesanía.

**N12 · El mural (The Mural)** — colours, shapes, prepositions (U06, U09)
- *Where:* a blank wall by the academy, with the painter Maestro Pincel.
- *Mechanic: paint a picture by instruction.* A line drawing of a village scene and a list: "Pinta el tejado
  de rojo", "El árbol que está a la derecha de la casa es verde", "Pinta de azul lo que está encima de la
  montaña". Choose a colour and click a region. Finished murals stay on the wall in the world.
- *Data:* 6 line drawings split into regions, each region tagged with what it is and where it sits.
- *Rewards:* gold; the village wall changes for good. Skills: Lectura, Artesanía.

**N14 · La lonja (The Fish Auction)** — big numbers, fast (U04)
- *Where:* the harbour's auction hall (zone A).
- *Mechanic: a falling-price auction.* The auctioneer counts *down* in spoken-style text ("Trescientos...
  doscientos noventa... doscientos ochenta..."). Press "¡Mío!" when the price reaches what you want to pay;
  wait too long and a rival buys it. Selling works the other way round with your own catch.
- *Data:* number-to-words up to 9,999.
- *Rewards:* cheap rare fish and bait, or better prices for your catch. Skills: Comercio, Comprensión.

**N16 · La excavación (The Dig)** — positions, numbers, ordinals (U19)
- *Where:* the Roman ruins (zone C), with the archaeologist Doña Ánfora.
- *Mechanic: a logic puzzle on a grid.* A 6 × 6 dig site. Each square you clear shows a clue in Spanish
  about where the relic is: "El tesoro está dos casillas al norte", "No está en la tercera fila", "Está
  junto a una piedra". Limited digs. Deduce the square.
- *Data:* a clue generator from the relic's position; clue templates.
- *Rewards:* relics for the museum collection, gold. Skills: Minería, Lectura.

**N17 · El laberinto (The Maze)** — por / para, small words, question words (U10, U21)
- *Where:* a hedge maze in the fairground (zone D).
- *Mechanic: a walkable maze with word gates.* At each fork a gate shows a sentence with a gap and each path
  is labelled with an option ("Este regalo es ___ ti": por / para). The right path leads on; a wrong one
  loops back to an earlier fork. The maze is rebuilt each visit.
- *Data:* about 60 gap sentences for por/para and a/de/en/con, tagged with the reason.
- *Rewards:* a chest at the centre. Skills: Gramática, Exploración.

**N18 · El adivino (The Fortune Teller)** — future tense; later, wishes and the subjunctive (U17, U24)
- *Where:* a tent in the fairground (zone D), with Madame Mañana.
- *Mechanic: read the cards and write the prophecy.* Three picture cards are turned over (a ring, a road, a
  storm). Build a prediction for the customer by choosing the verb and putting it in the future ("Mañana
  encontrarás un anillo"). The customer comes back later in the day and says whether it came true (it does
  if the grammar was right). Advanced mode: wishes ("Ojalá que llueva", "Quiero que vengas").
- *Data:* picture cards mapped to verbs and nouns; future forms from `Conjugator`; subjunctive forms to add.
- *Rewards:* gold; correct prophecies give small next-day buffs. Skill: Gramática.

**N19 · El pronóstico (The Forecast)** — weather and the future (U17)
- *Where:* an observatory in La Sierra (zone B).
- *Mechanic: set tomorrow's weather board.* Read the astronomer's report ("Mañana lloverá en el norte y hará
  sol en la costa. Por la noche nevará en la sierra.") and place the right symbols on a map of the valley.
  The next in-game day really has that weather in those zones.
- *Data:* report templates; weather states per zone (a small weather system to add).
- *Rewards:* gold; knowing the weather matters for fishing and farming. Skill: Lectura.

**N20 · El gimnasio (The Gym)** — quick reactions to commands (U18); the Strength stat
- *Where:* a new gym building, with Sargento Músculo.
- *Mechanic: a boxing reaction game.* A sparring partner calls what is coming a beat before it lands:
  "¡Izquierda!", "¡Derecha!", "¡Agáchate!", "¡Golpea ahora!". Dodge or hit with the matching key. Later
  rounds mix in trick calls ("¡No te agaches!").
- *Rewards:* **Fuerza** (Strength), a new stat that adds fist and melee damage. Skill: Combate.

**N21 · El trovador (The Troubadour)** — where the stress falls; accents (pronunciation)
- *Where:* the tavern stage or the plaza, with the troubadour Lope.
- *Mechanic: a rhythm game on syllables.* Words scroll past split into syllables (pa-na-de-rí-a). Tap the
  beat on the *stressed* syllable. Notes with a written accent glow. A song is 20–30 words from the lesson.
- *Data:* a syllable splitter and stress rules for Spanish (regular rules plus the written accent).
- *Rewards:* gold from the crowd. Skills: Música, Comprensión.

**N22 · La biblioteca (The Library)** — reading stories; imperfecto; long sentences (U16, U20)
- *Where:* a new library, with Doña Flora.
- *Mechanic: read a short tale, then put its events back in order.* Each tale is 6–10 sentences from the
  sentence bank or hand-written. Afterwards, picture cards of the events must be laid on a timeline, and a
  few "who / where / why" slots filled by dragging names from the text. Tales tell the valley's history
  (see STORY.md), so the library is also where the lore lives.
- *Data:* 30 tales by level.
- *Rewards:* each finished tale adds a book to your shelf (+1 Intelligence for some). Skill: Lectura.

**N23 · La palabra del día (Word of the Day)** — spelling
- *Where:* the notice board in the plaza. Once per in-game day.
- *Mechanic: a five-letter guessing puzzle.* Six tries; letters turn green, yellow or grey. The word comes
  from your lesson level. A streak counter for consecutive days.
- *Rewards:* Lexa, growing with the streak. Skill: Ortografía.

**N24 · El crucigrama (The Crossword)** — vocabulary both ways
- *Where:* the library. A new one each in-game week.
- *Mechanic: a small crossword.* Clues in English at low levels, in Spanish at high levels. Built by a
  generator from the lesson's words.
- *Rewards:* Lexa and a library stamp. Skills: Ortografía, Vocabulario.

**N28 · El pregonero (The Town Crier)** — listening / fast reading
- *Where:* the plaza, twice a day.
- *Mechanic: catch the news.* The crier's announcement scrolls past once (spoken, when Spanish audio
  exists): "¡Mañana hay mercado! ¡Se venden manzanas a dos monedas!". Then three villagers each ask you what
  he said; tell them by choosing the right detail. The news is true: the market really has that price.
- *Rewards:* gold from each villager, and useful information. Skill: Comprensión.

**N29 · La carta (The Letter)** — writing: greetings, gustar, tú vs usted (U03, U11, U23)
- *Where:* the post office. Pen pals in other valleys write to you.
- *Mechanic: write a reply from parts.* A letter arrives ("¿Qué te gusta hacer los domingos?"). Compose the
  answer by choosing an opening, two or three body sentences with slots to fill, and a closing. Formal pen
  pals need usted and "Estimado..."; friends need tú. Replies arrive a day later and react to what you wrote.
- *Data:* 12 pen pals with 5 letters each; sentence frames with slot options.
- *Rewards:* gifts in the post, Lexa. Skills: Conversación, Ortografía.

**N32 · El día de Luna (Luna's Day)** — routine and reflexive verbs, with times (U13)
- *Where:* Luna's house (a neighbour's house, now open).
- *Mechanic: build a day on a timeline.* Cards read "Me levanto", "Me ducho", "Desayuno", "Voy a la
  escuela", "Me acuesto". Luna describes her day in a short text with times; place each card at its hour on
  a day-long strip. Then do your own, and villagers greet you differently by the time of day you chose.
- *Data:* 20 routine verbs with reflexive forms; day texts.
- *Rewards:* gold, sweets. Skill: Gramática.

**N33 · Las carreras de caracoles (Snail Races)** — comparing (U22)
- *Where:* the fairground (zone D).
- *Mechanic: bet from a form guide written in comparisons.* "Rayo es más rápido que Turbo. Turbo es tan
  lento como Babas. Babas es el más pequeño." Work out the likely winner, place a bet, watch the race. Wet
  ground and other twists are also described in Spanish.
- *Data:* a generator that makes consistent comparison sets from hidden stats.
- *Rewards:* gold winnings. Skills: Lectura, Comercio.

### Smaller additions to things that exist

| Code | Change | Why |
|---|---|---|
| N30 | **Bingo spoken, not shown** once Spanish audio exists; a harder room with numbers to 999 | Real listening |
| N31 | **Forge: more tenses** (imperfecto, condicional, presente de subjuntivo) unlocked by level | U16, U24 |
| N34 | **Fishing at sea** from the boat: longer sentences, new fish (see zone A) | Uses the level 4–5 sentence bank |
| N35 | **Conversations for every villager**, not only the six specialists: 3–4 exchanges each, by act | U03, U12 |
| N36 | **Treasure maps**: a map item with a written riddle leading to a dig spot | Exploración, U19 |

---

## 4. New places

### In the village (fits on the current map)

| Place | Where | What is there |
|---|---|---|
| **La torre del reloj** (clock tower) | On the plaza terrace, north side | N01; shows the in-game time |
| **La oficina de correos** (post office) | North street, beside the music shop | N03, N29; a mailbox outside your house |
| **La botica** (apothecary) | East street, beside the smithy | N10; sells potions |
| **La modista** (dressmaker) | East street | N11; sells cosmetic clothes |
| **La biblioteca** (library) | Beside the church | N22, N24, N25; the lore |
| **El ayuntamiento** (town hall), opened | Existing building | N09; the quest board; the mayor |
| **La carpintería** (carpenter) | West street, by your house | N26; furniture, house upgrades |
| **El gimnasio** (gym) | South street | N20 |
| **La cocina** (kitchen) | Behind the bakery (a door inside it) | N05 |
| **El puesto del buhonero** (pedlar's stall) | Plaza, comes and goes | N06 |
| **Casa de Luna** | The north neighbour's house, opened | N32 |
| **La iglesia**, opened | Existing building | A quiet room; the bell (U13 times); the gravestone of Abuela Rosa's husband (story) |

### New zones (each makes the map bigger)

The world is 176 × 104 tiles today. Each zone below is added on one side.

**Zone A · El Puerto de Valdemar (the harbour), south: about 176 × 40 tiles.** Levels 20–35.
A fishing port on the coast where the river meets the sea. Buildings: la lonja (N14), el faro (lighthouse:
a climb with a view, later a listening game), el astillero (shipyard: buy the boat), la posada del puerto
(inn: a second bed and a second dice table), stalls. Capitán Bravo's boat (N15) leads to sea fishing (N34)
and to the island. Monsters: giant crabs (levels 20–26) on the beach, smugglers' dogs.

**Zone B · La Sierra (the mountains), north: about 176 × 36 tiles.** Levels 15–30.
Pastures, pines, snow higher up. Places: the shepherd's hut and pens (N13), el observatorio (N19), el
monasterio (the scriptorium: a copy-the-manuscript game could go here later; the monks keep the oldest
runes), a mountain cave (a second mine with new ores), a rope bridge. Monsters: wild boar (levels 15–20),
bears (22–28), eagles that steal dropped items.

**Zone C · Las Ruinas Romanas (the Roman ruins), east: about 48 × 104 tiles.** Levels 30–45.
Dry hills beyond the lake: an aqueduct, a broken amphitheatre (plays: a later dialogue activity), the dig
site (N16), a museum tent for relics and fossils (collections with Spanish labels). Monsters: scorpions
(30–36), stone sentinels left by the Demon King (38–45).

**Zone D · La Feria (the fairground), west: about 40 × 60 tiles.** Levels 10–25.
A travelling fair that settles in a meadow: the maze (N17), the fortune teller (N18), snail races (N33), a
shooting gallery (archery with moving targets), a strongman, a stage for the troubadour (N21), food stalls.
No monsters: the safe, silly zone.

**Zone E · La Isla de las Palabras Perdidas (the Island of Lost Words), by boat: about 60 × 50 tiles.** Levels 40–50.
Where the Demon King first hid the words. Signs here are blank until you earn each word; villagers speak
only in the hardest material (U24). Places: a ruined scriptorium, a lighthouse that needs relighting, the
back door of the citadel. Monsters: word-wraiths (42–50) that are fought in real time but can only be hurt
after you answer the word they whisper.

**New monsters need** a level range, a base HP and bite, and a Spanish name with article, following
`Combat.cs` (no other changes are needed for them to scale).

---

## 5. Quest system

How it should work, close to World of Warcraft:

- **Quest givers** have a yellow **!** over their head when they have a quest you can take, a grey **!** if
  your level is too low, and a yellow **?** when you can hand one in.
- **The quest log** opens with **J**. It lists active quests (up to 20) with objectives and progress, and a
  finished tab. Quest text is in English with the key Spanish words in bold; what villagers *say* is in
  Spanish as usual.
- **A tracker** on the right of the screen shows up to 3 pinned quests: "Lee 12/20 cosas".
- **The map** marks where each active quest's next step is.
- **Chains.** A quest can need other quests, a level, or a beaten boss. Main-story quests are a single chain
  per chapter; side quests hang off them.
- **Rewards:** XP, gold, sometimes Lexa, an item, or an unlock (a building opens, an activity becomes
  available, a zone's gate opens).

**Reward sizes** (so quests stay worth doing at every level): quest XP = a share of the XP needed for that
quest's level (`GameState.XpForLevel`): **S** 10%, **M** 20%, **L** 35%, **XL** 60% (chapter finales).
Gold = quest level × 5 (S), × 10 (M), × 20 (L), × 40 (XL).

**Objective types the system needs** (every quest below uses only these):

| Type | Meaning |
|---|---|
| `Talk(npc)` | Speak to someone |
| `Read(n)` / `ReadThing(letter)` | Left-click n different things / one named thing |
| `Go(area or tile)` | Reach a place |
| `Buy(item)`, `Have(item, n)`, `Give(item, n, npc)` | Shop, collect, deliver |
| `Equip(slot or item)`, `Use(item)` | Wear or use something |
| `Play(activity)` | Finish a round of an activity |
| `Score(activity, n)` | Reach a score in one round |
| `Win(activity)` | Win it (a line at bingo, a card duel) |
| `Kill(kind, n)` or `Kill(kind, n, minLevel)` | Defeat monsters |
| `Catch(n)` / `Catch(fishId)` / `CatchRarity(r)` | Fishing results |
| `Harvest(n)`, `Mine(n)`, `Chop(n)` | Farm, mine, trees |
| `Skill(skill, level)`, `Level(n)` | Reach a level |
| `Learn(spell)`, `Enchant()` | Magic |
| `Boss(floor)` | Beat a boss |
| `Collect(set, n)` | Relics, fish kinds, notebook pages |

---

## 6. The quests

124 quests in the order a new player should meet them. **Needs** says whether the quest can be built with
what exists today (**✓**) or needs a new activity or place from sections 3–4 (its code). The level is when
the quest becomes available.

### Chapter 0 · La llegada (Arrival) — levels 1–3. Teaches the controls.

| # | Quest | Lv | Giver → hand in | Objective | Needs | Reward |
|---|---|---|---|---|---|---|
| 1 | **Un extraño en Valdeluz** (A Stranger in Valdeluz) | 1 | (opening) → Abuela Rosa | Walk to Abuela Rosa and talk to her | ✓ | S; 5 bread |
| 2 | **¿Qué es esto?** (What Is This?) | 1 | Abuela Rosa → same | Left-click 5 things to read their names | ✓ | S |
| 3 | **Pan recién hecho** (Fresh Bread) | 1 | Abuela Rosa → same | Go into the bakery, buy bread from Carmen, eat it | ✓ | S; 20 gold |
| 4 | **La fuente de las runas** (The Rune Fountain) | 1 | Abuela Rosa → Sabia | Touch the fountain; talk to Sabia | ✓ | M; story scene |
| 5 | **Las primeras palabras** (First Words) | 1 | Sabia → Sabia | Read 20 different things | ✓ | M; 5 Lexa |
| 6 | **Tu casa** (Your House) | 1 | Sabia → (auto) | Find your house and sleep in the bed | ✓ | S |
| 7 | **La mochila** (The Backpack) | 2 | Doña Elena → same | Open the bag (B); buy and put on a hat | ✓ | S; 30 gold |
| 8 | **El tablón de lecciones** (The Lesson Board) | 2 | Sabia → same | Open lessons (L) and choose a topic and level | ✓ | S |
| 9 | **La niña curiosa** (The Curious Girl) | 2 | Luna → Luna | Play Las parejas once | ✓ | S; sweets |
| 10 | **Buenos días, vecino** (Good Morning, Neighbour) | 2 | Sabia → Sabia | Talk to 6 different villagers | ✓ | M |
| 11 | **El mapa** (The Map) | 2 | Sabia → (auto) | Open the big map (M); walk to the well, the windmill and the pond | ✓ | S |
| 12 | **Manos a la obra** (Getting to Work) | 3 | Juana → Juana | Chop a tree and bring 2 wood | ✓ | M; a stick |

### Chapter 1 · La vida del pueblo (Village Life) — levels 3–10. Units U01–U06. Ends with floors 1 and 2.

| # | Quest | Lv | Giver → hand in | Objective | Needs | Reward |
|---|---|---|---|---|---|---|
| 13 | **La caña de pescar** (The Fishing Rod) | 3 | Mateo → Marina | Buy a rod from Marina | ✓ | S |
| 14 | **El primer pez** (The First Fish) | 3 | Marina → Mateo | Catch 3 fish | ✓ | M; 5 worms |
| 15 | **Semillas** (Seeds) | 3 | Juana → Don Ramón | Buy wheat seeds; plant 3 plots | ✓ | S |
| 16 | **Agua para el huerto** (Water for the Patch) | 3 | Don Ramón → Juana | Water 3 plots (answer right each time) | ✓ | M |
| 17 | **La cosecha** (The Harvest) | 4 | Juana → Juana | Harvest 6 crops; sell some | ✓ | M; tomato seeds |
| 18 | **El arquero** (The Archer) | 4 | Don Felipe → same | Hit 5 targets in one archery round | ✓ | M; a sling |
| 19 | **¿El o la?** | 4 | (fruit stall) → Abuela Rosa | Score 12 at ¿El o la? | ✓ | M |
| 20 | **El intruso** (The Odd One Out) | 4 | Tomás → Tomás | Get 5 of 6 at El intruso | ✓ | M |
| 21 | **Perros en el olivar** (Dogs in the Olive Grove) | 4 | Tomás → Tomás | Defeat 3 wild dogs | ✓ | M; cloth armour piece |
| 22 | **Un amigo fiel** (A Faithful Friend) | 5 | Lucía → Lucía | Buy a pet and set it to follow you | ✓ | S |
| 23 | **El espantapájaros** (The Scarecrow) | 5 | Rosa (reaper) → Rosa | Catch 10 words at La cosecha de palabras | ✓ | M; bread |
| 24 | **La hora del pueblo** (Village Time) | 5 | Maese Segundo → same | Set 6 of 8 times on the clock | N01 | M |
| 25 | **Simón dice** | 5 | Luna → Luna | Survive 10 commands | N02 | M; sweets |
| 26 | **La preparación** (Getting Ready) | 5 | Sabia → Sabia | Have played Leer, Las parejas, archery, ¿El o la?, a conversation | ✓ | S |
| 27 | **El Guardián de Piedra** (boss) | 5 | Sabia → Sabia | Enter the citadel; beat floor 1 | ✓ | XL; first plaza rune relit |
| 28 | **Ovejas y cabras** (Sheep and Goats) | 6 | Paco → Paco | Finish 3 herding orders | N13, zone B | M; cheese |
| 29 | **La cocina de Carmen** | 6 | Carmen → Carmen | Cook 2 recipes without spoiling | N05 | M; the recipes |
| 30 | **Noche de bingo** (Bingo Night) | 6 | Doña Lola → same | Win a line at bingo | ✓ | M; 40 gold |
| 31 | **El buhonero** (The Pedlar) | 7 | Pedlar → Pedlar | Buy something for under his first price | N06 | M; the item |
| 32 | **De colores** (In Colours) | 7 | Doña Aguja → same | Dress the mannequin for 3 customers | N11 | M; a dyed cloak |
| 33 | **El mural del pueblo** (The Village Mural) | 7 | Maestro Pincel → same | Finish the first mural | N12 | M |
| 34 | **El escondite** (Hide and Seek) | 7 | Luna → Luna | Find Luna 3 times | N04 | M |
| 35 | **La mina de Don Ernesto** | 8 | Don Ernesto → same | Buy a pickaxe; break 5 rocks | ✓ | M; an iron pickaxe voucher |
| 36 | **Música en la plaza** (Music in the Plaza) | 8 | Profesora Isabel → same | Buy an instrument; play 3 verses | ✓ | M |
| 37 | **El cuaderno del naturalista** (The Naturalist's Notebook) | 8 | Doña Flora → same | Sketch 8 things from descriptions | N25 | M; notebook |
| 38 | **Los lobos del bosque** (The Forest Wolves) | 9 | Inés → Inés | Defeat 4 wolves (level 6+) | ✓ | L; leather armour piece |
| 39 | **El pescador del lago** (The Lake Fisherman) | 9 | Mateo → Simón | Finish Simón's conversation | ✓ | M; worms |
| 40 | **La preparación II** | 10 | Sabia → Sabia | Have played bingo, La cosecha, and two of: cocina, modista, mural, regateo | partly | S |
| 41 | **La Reina Araña** (boss) | 10 | Sabia → Abuela Rosa | Beat floor 2 | ✓ | XL; the bakery oven scene |

### Chapter 2 · Ser, estar y los buenos modales — levels 10–20. Units U07–U13. Ends with floors 3 and 4.

| # | Quest | Lv | Giver → hand in | Objective | Needs | Reward |
|---|---|---|---|---|---|---|
| 42 | **La academia** | 10 | Sabia → Sera y Estela | Go into the Academy | ✓ | S |
| 43 | **La pelea de las gemelas** (The Twins' Quarrel) | 10 | Sera → Sera | Score 10 at ¿Ser o estar? | ✓ | M |
| 44 | **Las gemelas hacen las paces** (The Twins Make Peace) | 12 | Estela → both | Score 18 with a streak of 8 | ✓ | L; twin pendant (+mana) |
| 45 | **Me duele todo** (Everything Hurts) | 10 | Don Remedio → same | Treat 5 patients | N10 | M; 2 potions |
| 46 | **Hierbas para la botica** (Herbs for the Apothecary) | 11 | Don Remedio → same | Grow and bring 3 herbs | N10 | M; herb seeds |
| 47 | **La feria llega** (The Fair Arrives) | 10 | Tomé → fair gatekeeper | Travel to the fairground | zone D | S |
| 48 | **El laberinto** (The Maze) | 11 | Gatekeeper → same | Reach the centre of the maze | N17 | M; a chest |
| 49 | **Carreras de caracoles** (Snail Races) | 11 | Bookmaker → same | Pick the winner twice | N33 | M |
| 50 | **Mi casa, mi hogar** (My House, My Home) | 12 | Carpenter → same | Furnish a room from the list | N26 | M; a table and chairs |
| 51 | **El cartero** (The Postman) | 12 | Doña Carta → same | Deliver 5 letters in one run | N03 | M |
| 52 | **Cartas de lejos** (Letters from Afar) | 13 | Doña Carta → mailbox | Answer your first pen pal | N29 | M |
| 53 | **El día de Luna** (Luna's Day) | 13 | Luna → Luna | Place her whole day on the timeline | N32 | M |
| 54 | **¿A qué hora?** (At What Time?) | 13 | Maese Segundo → same | A perfect clock round (8 of 8) | N01 | M; pocket watch (shows the time on the HUD) |
| 55 | **Jabalíes** (Wild Boar) | 14 | Paco → Paco | Defeat 5 boar in La Sierra | zone B | L |
| 56 | **La preparación III** | 15 | Sabia → Sabia | Have played ¿Ser o estar?, la botica, el escondite | partly | S |
| 57 | **El Rey Trol** (boss) | 15 | Sabia → Sera y Estela | Beat floor 3 | ✓ | XL |
| 58 | **Buenos modales** (Good Manners) | 15 | Don Cortés → same | Finish ¿Tú o usted? with no mistakes | ✓ | L; a fine hat |
| 59 | **El ayuntamiento abre** (The Town Hall Opens) | 15 | Don Cortés → the mayor | Greet the mayor correctly (a conversation in usted) | N35 | M |
| 60 | **El caso del queso robado** (The Case of the Stolen Cheese) | 16 | Inspectora Pista → same | Solve case 1 | N09 | L |
| 61 | **El caso del gallo mudo** (The Case of the Silent Rooster) | 17 | Inspectora Pista → same | Solve case 2 | N09 | L; detective's hat |
| 62 | **Dados y mentiras** (Dice and Lies) | 16 | Tavern regular → same | Win a game of liar's dice | N07 | M; 60 gold |
| 63 | **El pregonero** (The Town Crier) | 16 | Crier → three villagers | Pass on the news correctly 3 times | N28 | M |
| 64 | **Charlas** (Chats) | 17 | Sabia → Sabia | Finish conversations with Rosa, Benito and Pepe | ✓ | M |
| 65 | **El hermano de Inés** (Inés's Brother) | 17 | Inés → her brother | Catch a river fish of rare quality or better and bring it | ✓ | L; story scene |
| 66 | **Trucos** (Tricks) | 17 | Lucía → Lucía | Teach your pet 3 tricks | N27 | M; pet collar |
| 67 | **Una reliquia para el minero** (A Relic for the Miner) | 18 | Don Ernesto → same | Find any relic | ✓ | L |
| 68 | **El adivino** (The Fortune Teller) | 18 | Madame Mañana → same | Make 3 prophecies come true | N18 | M |
| 69 | **La preparación IV** | 20 | Sabia → Sabia | Have played ¿Tú o usted?, a detective case, the clock, Luna's day | partly | S |
| 70 | **El Brujo de la Niebla** (boss) | 20 | Sabia → Doña Lola | Beat floor 4 | ✓ | XL; the tavern celebration |

### Chapter 3 · Ayer y mañana (Yesterday and Tomorrow) — levels 20–35. Units U14–U21. Floors 5, 6 and 7.

| # | Quest | Lv | Giver → hand in | Objective | Needs | Reward |
|---|---|---|---|---|---|---|
| 71 | **La fragua fría** (The Cold Forge) | 20 | Bruno → Bruno | Forge a bronze blade | ✓ | M |
| 72 | **Acero y verbos** (Steel and Verbs) | 22 | Bruno → Bruno | Forge a silver blade | ✓ | L; a short sword upgrade |
| 73 | **La torre en el bosque** (The Tower in the Forest) | 20 | Sabia → Doña Runa | Find the Rune Tower | ✓ | M |
| 74 | **Aprendiz de maga** (Mage's Apprentice) | 25 | Doña Runa → same | Learn Chispa; cast it on a monster with key 1 | ✓ | L |
| 75 | **El primer encantamiento** (The First Enchantment) | 25 | Doña Runa → same | Enchant any weapon | ✓ | M; 100 Lexa |
| 76 | **El puerto** (The Harbour) | 20 | Mateo → Capitán Bravo | Travel to the harbour | zone A | S |
| 77 | **La lonja** (The Fish Auction) | 21 | Auctioneer → same | Buy a lot below 200 | N14 | M |
| 78 | **Al timón** (At the Helm) | 22 | Capitán Bravo → same | Reach the fishing ground without damage | N15 | L; sea fishing opens |
| 79 | **Pesca de altura** (Deep-Sea Fishing) | 23 | Capitán Bravo → Marina | Catch 3 sea fish | N34 | M |
| 80 | **Cangrejos gigantes** (Giant Crabs) | 23 | Harbour master → same | Defeat 6 giant crabs | zone A | L |
| 81 | **El trovador** (The Troubadour) | 22 | Lope → Lope | Finish a song with 80% on the beat | N21 | M |
| 82 | **Érase una vez** (Once Upon a Time) | 22 | Doña Flora → same | Finish 3 tales in the library | N22 | L; a book (+1 Intelligence) |
| 83 | **El caso de la campana** (The Case of the Bell) | 24 | Inspectora Pista → same | Solve case 3 (pretérito vs imperfecto) | N09 | L |
| 84 | **El nombre borrado** (The Erased Name) | 24 | Pepe → Doña Flora | Bring the Roman coin to the library | ✓ | M; story scene |
| 85 | **La preparación V** | 25 | Sabia → Sabia | Have played the forge (past), a past-tense case, a tale | partly | S |
| 86 | **El Rey de Hielo** (boss) | 25 | Sabia → Abuela Rosa | Beat floor 5 | ✓ | XL; Abuela Rosa remembers |
| 87 | **El observatorio** | 25 | Benito → the astronomer | Climb to the observatory | zone B | S |
| 88 | **El tiempo de mañana** (Tomorrow's Weather) | 26 | Astronomer → same | Set 3 forecast boards right | N19 | M |
| 89 | **Osos en la sierra** (Bears in the Mountains) | 26 | Paco → Paco | Defeat 4 bears | zone B | L; iron armour piece |
| 90 | **El gimnasio** (The Gym) | 26 | Sargento Músculo → same | Win a sparring round | N20 | M; +1 Fuerza |
| 91 | **Profecías** (Prophecies) | 27 | Madame Mañana → same | 5 prophecies in a row | N18 | L |
| 92 | **Órdenes del capitán** (Captain's Orders) | 28 | Capitán Bravo → same | Reach the far buoy in a storm | N15 | L |
| 93 | **Las cartas de runas** (The Rune Cards) | 28 | Card player → same | Win your first card duel | N08 | M; a starter deck |
| 94 | **La preparación VI** | 30 | Sabia → Sabia | Have played the forge (future), el adivino, Simón dice or la cocina | partly | S |
| 95 | **La Serpiente Emplumada** (boss) | 30 | Sabia → Doña Runa | Beat floor 6 | ✓ | XL |
| 96 | **Las ruinas** (The Ruins) | 30 | Doña Flora → Doña Ánfora | Travel to the Roman ruins | zone C | S |
| 97 | **La primera excavación** (The First Dig) | 30 | Doña Ánfora → same | Find a relic with 3 digs to spare | N16 | L |
| 98 | **Escorpiones** (Scorpions) | 31 | Doña Ánfora → same | Defeat 8 scorpions | zone C | L |
| 99 | **El mapa del tesoro** (The Treasure Map) | 31 | Pepe → (the dig spot) | Follow a written riddle to the treasure | N36 | L; a gem |
| 100 | **Correo urgente** (Urgent Post) | 32 | Doña Carta → same | Deliver 5 letters across three zones | N03 | L; the carriage (fast travel) |
| 101 | **Los cuatro hallazgos** (The Four Finds) | 32 | Don Ernesto → Doña Runa | Collect all 4 relics | ✓ | L; story scene |
| 102 | **Por y para** | 33 | Maze keeper → same | The hard maze (por / para) | N17 | L |
| 103 | **La preparación VII** | 35 | Sabia → Sabia | Have played el cartero, the dig, the hard maze, 2 more tales | partly | S |
| 104 | **El Gigante de Lava** (boss) | 35 | Sabia → Bruno | Beat floor 7 | ✓ | XL |

### Chapter 4 · El nombre del escribano (The Scribe's Name) — levels 35–50. Units U22–U24. Floors 8 and 9.

| # | Quest | Lv | Giver → hand in | Objective | Needs | Reward |
|---|---|---|---|---|---|---|
| 105 | **La confesión** (The Confession) | 35 | Doña Runa → same | Hear her story (a long conversation) | N35 | L |
| 106 | **Más rápido que nadie** (Faster than Anyone) | 35 | Bookmaker → same | Win 3 snail bets in a row | N33 | M |
| 107 | **El gran regateo** (The Great Haggle) | 36 | Pedlar → same | Buy the rune compass for under half price | N06 | L; rune compass |
| 108 | **Me gusta, no me gusta** (I Like It, I Don't) | 36 | Carmen → Carmen | Serve 6 customers what they asked for | N05 | L |
| 109 | **El torneo de cartas** (The Card Tournament) | 37 | Card player → same | Beat 4 opponents | N08 | L; a rare card |
| 110 | **Cartas formales** (Formal Letters) | 38 | The mayor → same | Write to the governor (usted) and get a reply | N29 | L |
| 111 | **La preparación VIII** | 40 | Sabia → Sabia | Have played snail races, haggling, the kitchen orders, a card duel | partly | S |
| 112 | **La Bruja del Espejo** (boss) | 40 | Sabia → Sabia | Beat floor 8 | ✓ | XL |
| 113 | **El reflejo** (The Reflection) | 40 | (after the boss) → Sabia | Refuse the witch's offer (a reply built with no English shown) | N35 | L |
| 114 | **Un nombre para el caballero** (A Name for the Knight) | 42 | Inés → Inés | Collect four memories from four villagers | N35 | L |
| 115 | **La isla** (The Island) | 42 | Capitán Bravo → (the island) | Sail to the Island of Lost Words | zone E, N15 | L |
| 116 | **Palabras perdidas** (Lost Words) | 43 | Island hermit → same | Defeat 10 word-wraiths | zone E | L; rune armour piece |
| 117 | **Ojalá** | 44 | Madame Mañana → same | 5 wishes in the advanced mode | N18 | L |
| 118 | **La preparación IX** | 45 | Sabia → Sabia | Have played every activity at least once | all | M |
| 119 | **El Caballero Sin Nombre** (boss) | 45 | Sabia → Inés | Beat floor 9 | ✓ | XL; say his name |

### Chapter 5 · La última palabra (The Last Word) — level 50

| # | Quest | Lv | Giver → hand in | Objective | Needs | Reward |
|---|---|---|---|---|---|---|
| 120 | **Todos juntos** (All Together) | 48 | Sabia → the citadel door | Finish a conversation with every villager | N35 | L |
| 121 | **La escalera final** (The Last Stair) | 50 | Abuela Rosa → (floor 10) | The village opens the last stair (a scene) | ✓ | M |
| 122 | **El Rey Demonio** (boss) | 50 | Sabia → Sabia | Beat floor 10 | ✓ | XL |
| 123 | **¿Qué palabra quieres darme?** (What Word Will You Give Me?) | 50 | El Rey Demonio → (ending) | Build your last word: Perdón, Adiós or Nada | new scene | The ending |
| 124 | **Otros valles** (Other Valleys) | 50 | Tomé → Tomé | Talk to Tomé about the valleys beyond | ✓ | Opens the next language |

### Repeatable quests (daily, from the town hall board)

These reset each in-game day and keep the player returning. Each gives M XP and gold for the player's level.

| # | Quest | Objective | Needs |
|---|---|---|---|
| D1 | **La palabra del día** | Solve today's word | N23 |
| D2 | **El pan nuestro** (Our Daily Bread) | Cook any recipe | N05 |
| D3 | **Pesca del día** (Catch of the Day) | Catch today's named fish | ✓ |
| D4 | **Se busca** (Wanted) | Defeat 5 of today's monster at your level | ✓ |
| D5 | **El reparto** (The Round) | Deliver 5 letters | N03 |
| D6 | **Racha** (Streak) | A streak of 10 in any rush game | ✓ |
| D7 | **El mineral del día** (Ore of the Day) | Bring today's ore | ✓ |
| D8 | **La noticia** (The News) | Pass on the crier's news | N28 |
| D9 | **Práctica** (Practice) | Beat any boss again with a grade of Notable or better | ✓ |
| D10 | **Una charla** (A Chat) | Finish any conversation with no mistakes | ✓ |

### Collections (long goals, shown in the quest log)

| Collection | Goal | Reward |
|---|---|---|
| **El pescador completo** | Catch all 17 fish (more with sea fishing) | A golden rod skin |
| **El museo** | Give all relics and fossils to the museum | A title; a rune armour piece |
| **El cuaderno lleno** | Sketch all 60 notebook entries | The naturalist's cloak |
| **La baraja completa** | Own every rune card | A unique card back |
| **Maestro de todo** | A Sobresaliente grade on all ten bosses | A crown you can wear |
| **Políglota** | Read 500 different things | +10% XP for good |

**Quests that can be built today with no new activity:** 1–23, 26, 27, 30, 35, 36, 38, 39, 41–44, 57, 58,
64, 65, 67, 70–75, 84, 86, 95, 101, 104, 112, 119, 121, 122, 124, and dailies D3, D4, D6, D7, D9, D10.
That is 55 quests and 6 dailies: enough to ship the quest system first and add the rest as activities are built.

---

## 7. Build order

1. **The quest system** (section 5) with the 55 quests and 6 dailies that need nothing new. This alone gives a new player
   a path from arrival to the first two bosses.
2. **The "Preparación" rule for bosses** and the re-mapped floor topics (section 2).
3. **World activities first**, because they change how the game feels most: N02 Simón dice, N04 El escondite,
   N03 El cartero (with the post office), N01 El reloj.
4. **Village buildings and their games**: N05 kitchen, N10 apothecary, N11 dressmaker, N12 mural, N09
   detective (town hall), N22 library, N26 house, N32 Luna's day.
5. **The tavern's back room**: N07 dice, then N08 rune cards (the biggest single item).
6. **Zone D, the fair**: N17, N18, N33, N21. Small and safe, a good first new zone.
7. **Zone B, the mountains**: N13, N19, boar and bears.
8. **Zone A, the harbour**: N14, N15, N34, crabs.
9. **Zone C, the ruins**: N16, N36, scorpions, the museum.
10. **Zone E, the island**, the last chapters, and the ending.
11. **Dailies and collections**; N23, N24, N28, N29.
12. **Spanish audio**, then the listening versions (N30, spoken bingo, the crier).

---

## 8. Notes for whoever builds it

How the project is put together, so new things fit in. More detail is in the code comments.

- **Everything is made from code.** There is one Unity scene. UI is built at runtime with `UIFactory`
  (`Label`, `LLabel` for Spanish/English pairs, `Btn`, `LBtn`, `Box`, `Img`, `Panel`). A window is a
  `GameWindow` subclass: `CreateWindow(...)` in `Build`, `OpenWindow()` to show it, `Close()`; it gets the
  globe (translate) button and Esc for free. See `Activities/GrammarGames.cs` and `Activities/FunGames.cs`
  for short, complete examples.
- **Hooking an activity into the world** is done in `World/VillageController.cs`: add a field, build it in
  `Awake` beside the others, add it to `Busy`, add a `case` in `Interact` (what E does) and in `Describe`
  (the prompt text). A villager who starts an activity is added in `SpawnPeople` with `AddVillager`, and gets
  a line in the villager branch of `Interact`.
- **The world is generated by `Tools/art/generate_village.py`**, never edited by hand. It writes
  `Maps/village.txt` (one letter per tile), `Maps/village_objects.json`, and the ground image. To add a
  building add a row to `BUILDINGS` (wall letter, door letter, position, size, sign). To add an interior add
  a row to `ROOMS` and a style to `ROOM_STYLE`. To place a person add their marker letter to `PEOPLE`. Each
  new letter needs an entry in `WORDS` (its Spanish and English name), door letters go in the "door" loop
  and in the door string in `VillageController.Interact`. Then run the script.
- **Letters already used** as map markers include most of ASCII and many accented and Greek letters. Check
  `WORDS` and `grep` the map before choosing a new one.
- **Rooms** are 14 × 10 tiles and sit to the right of the outdoor world in three columns. Only two slots are
  free (the bottom of the first two columns), so the first new building should add a **fourth column**
  (raise `GW` by 16 and use x = 162 in the pre-shift coordinates).
- **Making the world bigger**: `VW, VH` in the generator. Roads are rectangles in `ROADS`; water, forest and
  fields are masks painted in `paint_ground`. The ground image is one texture (its import limit is 4096
  pixels a side, which allows about 256 × 256 tiles; beyond that, split it into several).
- **Words and sentences**: `Lessons.Words()` and `Lessons.Sentences()` return the player's chosen topic and
  level from the 21,000-word, 48,000-sentence bank. `Conjugator` (in `GrammarGames.cs`) makes verb forms.
  New generators needed by this plan: time-to-Spanish, number-to-words above 99, a syllable splitter,
  direction sentences from the map, comparison sets.
- **Rewards**: `GameState.Reward(gold, lexa)`, `GameState.AddXp(skill, Lessons.Xp(base))`,
  `GameState.AddItem(id, n)`. New skills go at the **end** of the `SkillType` enum (saves store them by
  number) and into the name lists and tabs in `UI/ProfileWindow.cs`.
- **Items** are rows in `Items/ItemDatabase.cs`; each needs a 16 × 16 icon in `Resources/Art/Icons`. Art is
  drawn by the Python scripts in `Tools/art` (see `generate_fishing.py` for icons, `generate_bosses.py` for
  larger sprites).
- **Monsters**: `World/Creatures.cs` (`Mob`). A new kind needs a sprite pair, base HP, bite, speed and XP;
  levels and scaling come from `Core/Combat.cs`. Spawns are listed in the generator with a level.
- **Saving**: add fields to `SaveData` in `Core/GameState.cs`; give lists a default so old saves load.
  The quest system needs: active quests with progress, finished quest ids, daily reset day, collections.
- **Testing settings**: `GameConfig.GiveTestMoney` gives 1m gold and Lexa and level 500 on every load. Turn
  it off to test quest pacing.
- **Keep the documents current**: add what is built to GAME_GUIDE.md, and strike it through in PLANNER.md.

---

## 9. Two things that sound expensive but aren't

### The card game's opponent needs no API and no AI model

"AI" here means ordinary game code that picks a move by simple rules. It runs inside the game, offline, and
costs nothing. Build it like this.

**Rules of Baraja de runas (N08), precisely:**
- Each player has 20 rune stones (their life), a deck of 30 cards, a hand of 5, and draws 1 card a turn.
- Each turn gives **energy**: 1 on turn 1, rising by 1 a turn to a maximum of 6. Cards cost 1–4 energy.
- Three kinds of card, all made from the word bank:
  - **Noun** (a creature): attack, health, gender (m/f) and number (singular/plural) taken from its article.
    Up to 4 on the table.
  - **Adjective** (a boost): gives +attack or +health to one noun. It is printed in all four forms (rojo,
    roja, rojos, rojas); the player must pick the form that agrees with the noun. Wrong form = the card is
    discarded with no effect.
  - **Verb** (an action): "atacar" (hit now), "curar" (heal), "proteger" (shield), "robar" (draw 2). The
    player picks the form that matches the noun doing it (singular → ataca, plural → atacan). Wrong form =
    discarded with no effect.
- Nouns attack once a turn: another noun, or the opponent's stones if they have no nouns.
- Win by bringing the opponent's stones to 0.
- Card stats are generated, not hand-written: cost from the word's lesson level; attack + health = cost × 3,
  split by a hash of the word so each card is always the same.

**The opponent (a class `CardOpponent` with one method, `TakeTurn(board)`):**
1. List every legal play it can afford.
2. Score each play with fixed numbers: kill an enemy noun = 10 + that noun's attack; damage to stones = the
   damage (×3 if it would win the game); play a noun = its attack + health; boost a noun = the boost,
   doubled if that noun can attack this turn; heal = the amount, only if below 10 stones.
3. Play the highest-scoring option, repeat until out of energy, then attack with every noun using the same
   scoring.
4. **Difficulty is a mistake rate, not smarter code.** Each opponent has a `skill` from 0.5 to 1.0. With
   probability (1 − skill) it picks a random legal play instead of the best one, and with the same
   probability it picks a *wrong word form* (so beginners see the opponent's cards fizzle and learn the rule).
5. **Personality is a deck and two numbers:** `aggression` (multiplies the score for hitting stones) and a
   themed deck (the baker plays food nouns, the hunter plays animals).

That is about 150 lines of C#. The eight opponents are eight rows of data: name, deck topic, skill, aggression.

**Liar's dice (N07) is the same idea:** the opponent counts its own dice, estimates how many of a face
exist in total (its own count + the unseen dice ÷ 6), raises if the current bid is below that estimate,
calls the bluff if it is well above, and bluffs at a fixed rate per character.

### Spanish audio needs no translation work and very little building

**Translations already exist.** Every one of the 21,077 words and 48,640 sentences in the bank already has
its English. Nothing needs translating for the listening activities.

**The speaking system already exists too.** `Core/Speech.cs` plays a clip for any text;
`Tools/audio/generate_speech.py` and `speak.ps1` make the clips with the voices built into Windows, offline
and free. English is already recorded (334 clips). Spanish was never made only because the Spanish voice
is not installed on this PC.

**What it takes:**
1. Install the voice (a person does this once, about two minutes): Windows Settings → Time & language →
   Speech → Add voices → **Español (España)**.
2. Decide how the clips are made. This is the only real choice:

   | Way | Good | Bad |
   |---|---|---|
   | **Record ahead of time** (how English works now) | Instant playback; works on any PC the game is copied to | About 63 KB a clip as WAV: the whole bank would be roughly 4 GB. Only practical for a part of it |
   | **Speak live while playing** | No files at all; every word and sentence can be heard | Needs the Spanish voice on the player's PC; Windows only |

   **Recommended: both.** Record ahead of time everything that is fixed (villager lines, item names, the
   world's object names, numbers, spell words: about 1,000 clips, 60 MB). Speak everything else live.
3. To speak live, keep **one hidden PowerShell process** open for the whole session, running the same
   Windows speech code as `speak.ps1` but playing to the speakers, and send it a line of text each time
   (starting a new process per word is too slow). `Speech.Play` should use a recorded clip if there is one
   and fall back to the live voice if not.

**Size of the job:** step 3 is one small C# class plus a short PowerShell script; changing
`generate_speech.py` to cover the fixed lines is a few lines. The listening activities themselves (the town
crier, spoken bingo, the troubadour) are ordinary activities like the others in section 3. None of it is
large, and none of it uses paid services.

**One more source of real voices:** the 10000 Spanish Vocabulary Anki decks (still in the Downloads folder)
contain a recorded clip for every word and example sentence. Their licence is unclear, so they are fine for
a personal copy of the game but should not be shipped.

"""Writes Docs/QUEST_LIST.md: the lesson order (units) and every quest in order with what it teaches.

Run after changing quests:  python Tools/list_quests.py
Quests come from Assets/Scripts/Core/Quests.cs, people's names from VillageController.cs / FunGames.cs.
"""
import io, re

ROOT = __file__.replace('\\', '/').rsplit('/Tools/', 1)[0]
def read(p): return io.open(ROOT + '/' + p, encoding='utf-8').read()

# ---------------------------------------------------------------- the lesson order (Docs/EXPANSION_PLAN.md section 2)
UNITS = [
    ("U00", "The alphabet and how Spanish sounds (ñ, ll, rr, silent h, b = v, the tilde)", "1", "El abecedario (Abuela Rosa, or L)", 1),
    ("U01", "Names of everyday things (village, home)", "1–5", "Leer (click and hold), Las parejas, Tiro con arco", 1),
    ("U02", "El / la / los / las; plurals", "1–5", "¿El o la?, La mina", 1),
    ("U03", "Greetings and basic phrases", "1–5", "Conversations with the specialists", 1),
    ("U04", "Numbers 1–100, prices", "3–10", "El bingo, El regateo, Los dados", 2),
    ("U05", "Food and animals", "3–10", "La cosecha de palabras, El intruso, La cocina", 2),
    ("U06", "Colours, clothes, adjective agreement (rojo / roja / rojos)", "5–10", "La modista, El mural, Baraja de runas", 2),
    ("U07", "Ser vs estar", "10–15", "¿Ser o estar?, La botica", 3),
    ("U08", "The body, \"me duele\", tener + feelings", "10–15", "La botica, Simón dice", 3),
    ("U09", "Where things are: prepositions of place", "10–15", "El escondite, Mi casa, El mural", 3),
    ("U10", "Question words (qué, quién, dónde, cuándo...)", "15–20", "El detective", 4),
    ("U11", "Tú vs usted", "15–20", "¿Tú o usted?, La carta", 4),
    ("U12", "Replying in conversation", "15–20", "Conversations, El detective, Los dados", 4),
    ("U13", "Telling the time, days, routine; reflexive verbs", "15–20", "El reloj, El día de Luna", 4),
    ("U14", "Present tense, regular and irregular", "20–25", "La forja de verbos, Baraja de runas", 5),
    ("U15", "Past: pretérito", "20–25", "La forja, El detective", 5),
    ("U16", "Past: imperfecto, and pretérito vs imperfecto", "22–27", "El detective, La biblioteca", 5),
    ("U17", "Future, and \"ir a\" + verb", "25–30", "La forja", 6),
    ("U18", "Commands (imperative, tú and usted)", "25–30", "Simón dice, La cocina, El gimnasio", 6),
    ("U19", "Directions and getting around", "28–33", "El cartero", 7),
    ("U20", "Long sentences, word order, connectors", "30–35", "La pesca, La música, La biblioteca", 7),
    ("U21", "Por vs para; a / de / en / con", "30–35", "El cartero", 7),
    ("U22", "Comparing: más que, menos que, tan como", "33–38", "El regateo", 8),
    ("U23", "Gustar and similar verbs; object pronouns", "35–40", "La carta, La cocina, Baraja de runas", 8),
    ("U24", "Conditional and present subjunctive", "40–50", "El detective (late cases), La forja", "9–10"),
]
BOSSES = ["El Guardián de Piedra", "La Reina Araña", "El Rey Trol", "El Brujo de la Niebla", "El Rey de Hielo",
          "La Serpiente Emplumada", "El Gigante de Lava", "La Bruja del Espejo", "El Caballero Sin Nombre", "El Rey Demonio"]
BOSS_TESTS = ["U00–U03", "U04–U06", "U07–U09", "U10–U13", "U14–U16", "U17–U18", "U19–U21", "U22–U23 + translation",
              "U01–U23 mixed", "everything, incl. U24"]

# ---------------------------------------------------------------- what each objective trains
ACTIVITY = {
    "alphabet": "U00 alphabet and sounds",
    "pairs": "U01 everyday words", "archery": "U01 everyday words", "articles": "U02 el/la/los/las",
    "bingo": "U04 numbers", "haggle": "U04/U22 big numbers, comparing", "dice": "U04 numbers, U12 replying",
    "harvestgame": "U05 topic words", "intruso": "U05 topic words", "kitchen": "U05 food, U18 commands",
    "tailor": "U06 colours, clothes, agreement", "mural": "U06 colours, U09 place words",
    "cards": "U06/U14 agreement, verb forms", "serestar": "U07 ser vs estar", "serestarstreak": "U07 ser vs estar",
    "apothecary": "U08 body, me duele", "simon": "U18 commands, listening", "hide": "U09 place words",
    "furniture": "U09 place words", "detective": "U10 question words, U15/U16 past tenses",
    "courtesy": "U11 tú vs usted", "letter": "U11 tú/usted, U23 gustar", "clock": "U13 telling the time",
    "lunaday": "U13 routine, reflexive verbs", "forge": "U14/U15/U17 verb tenses", "library": "U16 past tenses, U20 reading",
    "gym": "U18 commands (listening)", "post": "U19 directions, U21 a/de/en", "music": "U20 word order",
    "crier": "listening for detail", "wordle": "spelling", "convo": "U03/U12 conversation",
}
TYPE = {
    "read": "U01 everyday words (reading)", "talkn": "U03 greetings", "convo": "U03/U12 conversation",
    "tale": "U16 past tenses, U20 reading", "case": "U10 question words, U15/U16 past tenses", "letter": "U11 tú/usted, U23 gustar",
    "cook": "U05 food, U18 commands", "dicewin": "U04 numbers", "cardwin": "U06/U14 agreement, verb forms",
    "wordle": "spelling", "potion": "U08 body", "catch": "U20 word order (fishing sentences)",
    "catchrarity": "U20 word order (fishing sentences)", "mine": "U02 articles, spelling (mining tasks)",
    "relic": "U02 articles, spelling (mining tasks)", "relics": "U02 articles, spelling (mining tasks)",
    "learn": "magic (spelling a spell word)", "cast": "magic (spelling a spell word)", "enchant": "magic",
    "kill": "combat", "chop": "game skill (woodcutting)", "plant": "game skill (farming)", "water": "game skill (farming)",
    "harvest": "game skill (farming)", "sell": "shopping", "buy": "shopping", "buykind": "shopping", "eat": "game basics",
    "open": "game basics (controls)", "equip": "game basics (controls)", "enter": "finding places", "touch": "game basics",
    "go": "exploring", "give": "story", "pet": "game basics", "lessonpick": "choosing lessons",
}

def teaches(otype, arg):
    if otype in ("score", "play", "win"): return ACTIVITY.get(arg, arg)
    if otype == "boss":
        n = int(arg)
        return "TEST of " + BOSS_TESTS[n - 1]
    if otype in ("convo", "talk") and arg not in ("", "*"): return "U03/U12 conversation"
    return TYPE.get(otype, otype)

# ---------------------------------------------------------------- read the quests
vc, fun = read('Assets/Scripts/World/VillageController.cs'), read('Assets/Scripts/Activities/FunGames.cs')
names = {m.group(1): m.group(2) for m in re.finditer(r"AddVillager\('(.)', \"([^\"]+)\"", vc)}
names.update({m.group(1): m.group(2) for m in re.finditer(r"marker = '(.)', name = \"([^\"]+)\"", fun)})
names['Ю'] = 'Quest board'
src = read('Assets/Scripts/Core/Quests.cs')
pat = re.compile(r"Q\((\d+), (\d+), '([^']{1,2})', '([^']{1,2})', \"([^\"]*)\", \"([^\"]*)\",\s*\"([^\"]*)\",\s*'(.)', N\(([\d, ]*)\)((?:,\s*O\(\"[^\"]*\", \"[^\"]*\", \"[^\"]*\"\))*)")
quests = []
for m in pat.finditer(src):
    qid, lvl, giver, turn, es, en, desc, size, pre, objs = m.groups()
    obj = re.findall(r'O\("([^"]*)", "[^"]*", "([^"]*)"\)', objs)
    todo = '; '.join(o[1] for o in obj) or 'Talk to them'
    topics = []
    for spec, _ in obj:
        parts = spec.split(':')
        t = teaches(parts[0], parts[1] if len(parts) > 1 else '')
        if t not in topics: topics.append(t)
    if not topics: topics = ['story']
    g = '(starts by itself)' if len(giver) == 2 else names.get(giver, giver)
    t = '(by itself)' if len(turn) == 2 else names.get(turn, turn)
    quests.append((int(qid), int(lvl), es, en, g, t, todo, ', '.join(topics), pre.strip() or '-'))
quests.sort(key=lambda r: (r[0] >= 1000, r[1], r[0]))      # in play order: by level, then by id

# ---------------------------------------------------------------- write
L = ['# The learning path: lessons and quests, in order', '',
     'Made by `python Tools/list_quests.py` from the game\'s code, so run it again after changing quests.', '',
     '## 1. The lessons, in order', '',
     'Every lesson is a **unit**. The units come in the order a learner should meet them. The **level** column is the character',
     'level where the quests for that unit appear. Each citadel boss tests the units before it (bosses only test, they',
     'never teach anything new). Inside every unit, the words also have 5 difficulty levels (Principiante → Experto),',
     'picked at the lesson board.', '',
     'The very first lesson is **U00, the alphabet**: it is the second quest of the game (Abuela Rosa).', '',
     '| Order | Unit | What it teaches | Level | Practised in | Tested by |', '|---|---|---|---|---|---|']
for i, (u, what, band, where, floor) in enumerate(UNITS, 1):
    boss = ('Floor %s: %s' % (floor, BOSSES[int(floor) - 1])) if isinstance(floor, int) else 'Floors 9–10'
    L.append('| %d | %s | %s | %s | %s | %s |' % (i, u, what, band, where, boss))
L += ['', '## 2. Every quest, in order', '',
      '%d story quests and %d dailies. "Needs" = the quest(s) you must finish first. Quests 1000+ are **dailies**: the quest' %
      (sum(1 for q in quests if q[0] < 1000), sum(1 for q in quests if q[0] >= 1000)),
      'board in the town hall offers 4 of them each real day.', '',
      '| # | Lv | Quest | Giver → hand in | What to do | Teaches | Needs |', '|---|---|---|---|---|---|---|']
for q in quests:
    L.append('| %d | %d | %s *(%s)* | %s → %s | %s | %s | %s |' % (q[0], q[1], q[2], q[3], q[4], q[5], q[6], q[7], q[8]))
# ---------------------------------------------------------------- how each skill goes up (read from the activities' code)
FRIENDLY = {
    "AlphabetGame": "El abecedario", "ArcheryGame": "Tiro con arco", "BattleWindow": "Boss battles", "FishingGame": "La pesca",
    "BingoGame": "El bingo", "PairsGame": "Las parejas", "HarvestGame": "La cosecha de palabras", "ReplyWindow": "Conversations (specialists)",
    "ForgeGame": "La forja de verbos", "SerEstarGame": "¿Ser o estar?", "CourtesyGame": "¿Tú o usted?", "ArticleGame": "¿El o la?",
    "IntrusoGame": "El intruso", "DetectiveGame": "El detective", "LibraryGame": "La biblioteca", "WordleGame": "La palabra del día",
    "LunaDayGame": "El día de Luna", "LetterGame": "La carta", "FurnitureGame": "Mi casa", "MiningGame": "La mina",
    "MusicGame": "La música", "ClockGame": "El reloj", "KitchenGame": "La cocina", "ApothecaryGame": "La botica",
    "TailorGame": "La modista", "MuralGame": "El mural", "HaggleGame": "El regateo", "GymGame": "El gimnasio",
    "DiceGame": "Los dados mentirosos", "CardGame": "Baraja de runas", "SimonGame": "Simón dice", "HideGame": "El escondite",
    "PostGame": "El cartero", "CrierGame": "El pregonero",
}
OUTSIDE = {   # ways to raise a skill without a mini-game
    "Reading": "click and hold on things (each new word)", "Woodcutting": "chopping trees", "Farming": "planting, watering, harvesting",
    "Combat": "fighting animals and monsters", "Exploration": "finding new places and going into buildings for the first time",
    "Trading": "buying and selling in shops", "Magic": "casting spells and enchanting"
}
import glob
skills = {}
for f in sorted(glob.glob(ROOT + '/Assets/Scripts/Activities/*.cs')):
    src_f = io.open(f, encoding='utf-8').read()
    chunks = re.split(r'\n    public (?:static )?class (\w+)', src_f)
    for k in range(1, len(chunks), 2):
        if chunks[k] not in FRIENDLY: continue
        for sk in sorted(set(re.findall(r'AddXp\(SkillType\.(\w+)', chunks[k + 1]))):
            skills.setdefault(sk, []).append(FRIENDLY[chunks[k]])
L += ['', '## 3. How each skill goes up', '', '%d activities so far (mini-games and conversations). Every one raises at least one skill.' % len(FRIENDLY), '',
      '| Skill | Activities that raise it | Without an activity |', '|---|---|---|']
for sk in ["Vocabulary", "Grammar", "Reading", "Listening", "Spelling", "Conversation", "Cooking", "Fishing", "Farming", "Trading",
           "Crafting", "Exploration", "Magic", "Archery", "Combat", "Woodcutting", "Music", "Mining"]:
    L.append('| %s | %s | %s |' % (sk, ', '.join(skills.get(sk, [])) or '-', OUTSIDE.get(sk, '-')))
io.open(ROOT + '/Docs/QUEST_LIST.md', 'w', encoding='utf-8', newline='\n').write('\n'.join(L) + '\n')
print(len(quests), 'quests')

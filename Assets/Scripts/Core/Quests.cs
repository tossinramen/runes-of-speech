using System;
using System.Collections.Generic;
using UnityEngine;

namespace LLG
{
    [Serializable] public class QuestState { public int id; public List<int> progress = new List<int>(); public List<string> seen = new List<string>(); }

    /// <summary>
    /// Quests, like World of Warcraft: givers have a ! over their head, you accept, objectives fill in by
    /// themselves as you play (the game reports what you do through Quests.Count / Score / Played), and you
    /// hand in where the ? is. The full list is in Docs/EXPANSION_PLAN.md section 6; quests here are the ones
    /// the game can already support. The rest are added as their activities are built.
    /// </summary>
    public static class Quests
    {
        public class Objective
        {
            public string type, arg, es, en;
            public int count, minLevel;
            public bool IsScore => type == "score";        // the best result in one round, not a running total
        }

        public class Quest
        {
            public int id, level;
            public string es, en, textEn, doneEs, doneEn;
            public char giver, turnIn;                      // villager markers ('\0' giver = starts by itself; '\0' turnIn = completes by itself)
            public int[] needs = new int[0];
            public Objective[] objectives;
            public char size = 'M';                          // S, M, L, X (= XL): how big the reward is
            public int extraGold;
            public string item; public int itemCount = 1;
            public int lexa;
        }

        // ------------------------------------------------------------ building the list
        static Objective O(string spec, string es, string en)
        {
            // spec: "type", "type:arg", "type:arg:count" or "type:arg:count:minLevel"
            var p = spec.Split(':');
            return new Objective
            {
                type = p[0], arg = p.Length > 1 ? p[1] : "", count = p.Length > 2 ? int.Parse(p[2]) : 1,
                minLevel = p.Length > 3 ? int.Parse(p[3]) : 0, es = es, en = en,
            };
        }

        static Quest Q(int id, int level, char giver, char turnIn, string es, string en, string text, char size, int[] needs, params Objective[] obj) =>
            new Quest { id = id, level = level, giver = giver, turnIn = turnIn, es = es, en = en, textEn = text, size = size, needs = needs, objectives = obj };

        static int[] N(params int[] ids) => ids;

        public static readonly List<Quest> All = new List<Quest>
        {
            // ---- Chapter 0: arrival (levels 1-3). The alphabet, first words, articles, greetings, and how skills go up.
            Q(1, 1, '\0', '1', "Un extraño en Valdeluz", "A Stranger in Valdeluz",
                "You have arrived in Valdeluz knowing no Spanish. An old woman is waving at you from the north street: walk over to **Abuela Rosa** and press **E** to talk to her.",
                'S', N()).With(i: "bread", n: 5, doneEs: "¡Hola, hola! Toma un poco de pan. ¿De dónde vienes?", doneEn: "Hello, hello! Have some bread. Where are you from?"),
            Q(2, 1, '1', '1', "El abecedario", "The Alphabet",
                "Before words come letters. Abuela Rosa will teach you the Spanish alphabet and how it sounds (much more regular than English!). Talk to her again, choose **El abecedario** and get **12 of 16** right. You can replay it any time from the lessons window (**L**). Raises **Ortografía** (Spelling) and **Comprensión** (Listening).",
                'M', N(1), O("score:alphabet:12", "Acierta 12 de 16", "Get 12 of 16")).With(lexa: 5,
                doneEs: "¡Muy bien! Ahora puedes leer cualquier palabra en voz alta.", doneEn: "Very good! Now you can read any word out loud."),
            Q(3, 1, '1', '1', "¿Qué es esto?", "What Is This?",
                "Now the names of things. **Click and hold** the left mouse button on **10 different things** around you (a tree, a house, a barrel...) to see their Spanish name; press the speaker to hear it. This is how you raise **Lectura** (Reading) anywhere, without a game.",
                'S', N(2), O("read::10", "Lee 10 cosas", "Read 10 things")),
            Q(4, 1, '1', '5', "La fuente de las runas", "The Rune Fountain",
                "Abuela Rosa says the fountain in the plaza used to sing. Walk up the stairs onto the terrace, touch **la fuente** (E), then talk to **Sabia**, the wise woman beside it. (The fountain also refills your mana.)",
                'M', N(3), O("touch:R", "Toca la fuente", "Touch the fountain")).With(doneEs: "Las runas te han elegido. Hace años, alguien robó las palabras del valle. Tú puedes devolverlas.",
                doneEn: "The runes have chosen you. Years ago someone stole the valley's words. You can bring them back."),
            Q(9, 1, '3', '3', "La niña curiosa", "The Curious Girl",
                "Luna, the girl by the candy shop, plays **Las parejas** (pairs): match Spanish words to their English meaning. Talk to her and finish a game. Trains everyday words and raises **Vocabulario**.",
                'S', N(4), O("play:pairs", "Juega a las parejas", "Play pairs")).With(i: "candy", n: 3),
            Q(19, 2, '1', '1', "¿El o la?", "El or La?",
                "Every Spanish noun is **el** or **la** (and **los** / **las** for more than one). Abuela Rosa's fruit stalls in the plaza are a mess: press **E** at a stall and **score 10** at ¿El o la?",
                'M', N(9), O("score:articles:10", "Consigue 10 aciertos", "Get 10 right")),
            Q(10, 2, '5', '5', "Buenos días, vecino", "Good Morning, Neighbour",
                "Greetings and replies. **Rosa the reaper** works in the wheat fields south of the village: talk to her and **finish a conversation** by building your replies word by word. Conversations raise **Conversación**.",
                'M', N(4), O("convo:β", "Habla con Rosa", "Talk with Rosa")),
            Q(8, 2, '5', '5', "El tablón de lecciones", "The Lesson Board",
                "The lessons decide which words the games use. Press **L**, pick a **topic** (try La comida) and a **level**, then press **Jugar a El intruso** and get **4 of 6**.",
                'S', N(4), O("open:lessons", "Abre las lecciones (L)", "Open the lessons (L)"), O("lessonpick", "Elige un tema o un nivel", "Pick a topic or a level"),
                O("score:intruso:4", "Acierta 4 de 6 en El intruso", "Get 4 of 6 at El intruso")),
            Q(11, 2, '5', '\0', "El explorador", "The Explorer",
                "Every new place you find raises **Exploración** (Exploration), and so does going into a building for the first time. Open the map (**M**) and find **el pozo** (the well, west), **el molino** (the windmill, north-west) and **el estanque** (the pond, south).",
                'S', N(4), O("go:well", "Ve al pozo", "Go to the well"), O("go:windmill", "Ve al molino", "Go to the windmill"), O("go:pond", "Ve al estanque", "Go to the pond")),
            Q(12, 2, '&', '&', "Manos a la obra", "Getting to Work",
                "Juana the farmer needs firewood. **Right-click a tree** until it falls (this raises **Leñador**, Woodcutting) and bring her **2 pieces of wood** (la madera). Tip: when your hunger bar is low, open the bag (**B**) and click food to eat.",
                'M', N(4), O("chop", "Tala un árbol", "Fell a tree"), O("give:wood:2", "Lleva 2 maderas", "Bring 2 wood")).With(i: "stick"),

            // ---- Chapter 1: village life (levels 3-10). Numbers, food and animals, colours and clothes; the life skills.
            Q(13, 3, '2', '2', "El primer pez", "The First Fish",
                "Mateo the fisherman will teach you. **Buy a rod** at Marina's fishing shop (Pesca, on the road to the pond), press **E** at the water and **catch 3 fish**: strike when the bobber dips, then build the Spanish sentence word by word. Raises **Pesca** (Fishing) and **Gramática**.",
                'M', N(4), O("buy:rod*", "Compra una caña", "Buy a rod"), O("catch::3", "Pesca 3 peces", "Catch 3 fish")).With(i: "bait_worm", n: 5),
            Q(15, 3, '&', '&', "El huerto", "The Vegetable Patch",
                "Juana sends you to Don Ramón's seed shop (Semillas). **Buy wheat seeds**, **plant 3** in the patch beside your house (E on a plot) and **water 3**: watering asks for a Spanish word, and a right answer makes the plant grow twice as fast. Raises **Agricultura** (Farming).",
                'M', N(12), O("buy:seed_wheat", "Compra semillas de trigo", "Buy wheat seeds"), O("plant::3", "Planta 3 semillas", "Plant 3 seeds"),
                O("water::3", "Riega 3 plantas", "Water 3 plants")),
            Q(17, 4, '&', '&', "La cosecha", "The Harvest",
                "**Harvest 6 crops** when they're ready, and **sell** at least one thing in any shop (selling raises **Comercio**, Trading).",
                'M', N(15), O("harvest::6", "Cosecha 6 veces", "Harvest 6 times"), O("sell", "Vende algo", "Sell something")).With(i: "seed_tomato", n: 3),
            Q(18, 3, '4', '4', "El arquero", "The Archer",
                "Don Felipe runs the archery range (north). An English word appears: shoot the target with its Spanish. **Hit 5 targets** in one round. Raises **Tiro con arco** and **Vocabulario**.",
                'M', N(4), O("score:archery:5", "Acierta 5 dianas en una ronda", "Hit 5 targets in one round")).With(i: "sling"),
            Q(20, 4, '%', '%', "El intruso perfecto", "The Perfect Round",
                "Tomás the woodcutter (by the bridge) wants a perfect round of El intruso: **6 of 6**. Pick the topics La comida or Los animales in the lessons (**L**) to practise food and animal words.",
                'M', N(8), O("score:intruso:6", "Acierta 6 de 6", "Get 6 of 6")),
            Q(21, 4, '%', '%', "Perros en el olivar", "Dogs in the Olive Grove",
                "Wild dogs are scaring people in the olive grove (south-west). **Defeat 3 wild dogs** (right-click to attack). Fighting raises **Combate**.",
                'M', N(20), O("kill:wilddog:3", "Vence a 3 perros salvajes", "Defeat 3 wild dogs")).With(i: "armor_cloth_chest"),
            Q(23, 4, 'β', 'β', "El espantapájaros", "The Scarecrow",
                "Rosa the reaper's scarecrow in the wheat fields catches falling words. Catch only the words of the topic shown: **10 words** in one harvest. Trains topic words (food, animals, nature...).",
                'M', N(10), O("score:harvestgame:10", "Atrapa 10 palabras", "Catch 10 words")).With(i: "bread", n: 2),
            Q(26, 5, '5', '5', "La preparación", "Getting Ready",
                "The first guardian tests **names of things, articles and greetings**. Before Sabia lets you go, play: Las parejas, archery, ¿El o la?, and one conversation with a specialist.",
                'S', N(9, 18, 19), O("play:pairs", "Juega a las parejas", "Play pairs"), O("play:archery", "Juega al tiro con arco", "Play archery"),
                O("play:articles", "Juega a ¿El o la?", "Play El or La"), O("convo:*", "Termina una conversación", "Finish a conversation")),
            Q(27, 5, '5', '5', "El Guardián de Piedra", "The Stone Guardian",
                "Cross the bridge, follow the forest path to **La Ciudadela del Sol** and go in. The **Stone Guardian** waits in the first hall: walk up to him and press **E**.",
                'X', N(26), O("boss:1", "Vence al Guardián de Piedra", "Defeat the Stone Guardian")).With(lexa: 30,
                doneEs: "¡Lo hiciste! La primera runa de la plaza brilla otra vez.", doneEn: "You did it! The plaza's first rune shines again."),
            Q(30, 4, 'ο', 'ο', "Noche de bingo", "Bingo Night",
                "Numbers! Doña Lola runs bingo in the tavern (south street). She calls the numbers in Spanish words (\"treinta y cinco\"): **win a line**. Raises **Comprensión** (Listening).",
                'M', N(9), O("win:bingo", "Gana una línea", "Win a line")).With(gold: 40),
            Q(35, 8, 'ĥ', 'ĥ', "La mina de Don Ernesto", "Don Ernesto's Mine",
                "Don Ernesto stands outside the mine (north meadow). **Buy a pickaxe** and **break 5 rocks** inside.",
                'M', N(27), O("buy:pickaxe*", "Compra un pico", "Buy a pickaxe"), O("mine::5", "Rompe 5 rocas", "Break 5 rocks")).With(i: "pickaxe_iron"),
            Q(36, 8, '!', '!', "Música en la plaza", "Music in the Plaza",
                "Profesora Isabel (the music school, north street) needs students. **Buy an instrument** at the music shop and **play 3 verses** in one concert.",
                'M', N(27), O("buykind:Instrument", "Compra un instrumento", "Buy an instrument"), O("score:music:3", "Toca 3 versos", "Play 3 verses")),
            Q(38, 9, 'ε', 'ε', "Los lobos del bosque", "The Forest Wolves",
                "Inés the huntress guards the forest path. **Defeat 4 wolves** of level 6 or more in the forest clearings.",
                'L', N(27), O("kill:wolf:4:6", "Vence a 4 lobos (nivel 6+)", "Defeat 4 wolves (level 6+)")).With(i: "armor_leather_chest"),
            Q(39, 9, '2', 'α', "El pescador del lago", "The Lake Fisherman",
                "Mateo's old friend **Simón** fishes at the big lake out east (past the forest). Find him and have a **conversation**.",
                'M', N(13, 27), O("convo:α", "Habla con Simón", "Talk with Simón")).With(i: "bait_shrimp", n: 3),
            Q(40, 10, '5', '5', "La preparación II", "Getting Ready II",
                "The second guardian tests **numbers, food and animals, and colours**. Play bingo, the word harvest and El intruso first.",
                'S', N(27), O("play:bingo", "Juega al bingo", "Play bingo"), O("play:harvestgame", "Juega a la cosecha", "Play the word harvest"),
                O("play:intruso", "Juega a El intruso", "Play El intruso")),
            Q(41, 10, '5', '1', "La Reina Araña", "The Spider Queen",
                "Climb to the **second floor** of the citadel (the stairs open after the first guardian) and defeat the **Spider Queen**. Then tell Abuela Rosa.",
                'X', N(40), O("boss:2", "Vence a la Reina Araña", "Defeat the Spider Queen")).With(lexa: 40,
                doneEs: "¿Lo hueles? ¡El horno de la panadería se ha encendido solo! Hace años que no pasaba.",
                doneEn: "Can you smell that? The bakery oven lit by itself! That hasn't happened in years."),

            // ---- Chapter 2: ser, estar and manners (levels 10-20)
            Q(42, 10, '5', 'μ', "La academia", "The Academy",
                "Sabia sends you to **La Academia** (south street, east end), where they still teach grammar. Go in and meet the twins.",
                'S', N(41), O("enter:academy", "Entra en la academia", "Go into the Academy")),
            Q(43, 10, 'μ', 'μ', "La pelea de las gemelas", "The Twins' Quarrel",
                "Sera and Estela argue about SER and ESTAR. Prove who is right: **score 10** at ¿Ser o estar?",
                'M', N(42), O("score:serestar:10", "Consigue 10 aciertos", "Get 10 right")),
            Q(44, 12, 'μ', 'μ', "Las gemelas hacen las paces", "The Twins Make Peace",
                "Show them both forms matter: **score 18** in one round, with a **streak of 8**.",
                'L', N(43), O("score:serestar:18", "Consigue 18 aciertos", "Get 18 right"), O("score:serestarstreak:8", "Racha de 8", "A streak of 8")).With(i: "necklace"),
            Q(56, 15, '5', '5', "La preparación III", "Getting Ready III",
                "The troll king tests **ser and estar, the body and where things are**. Play ¿Ser o estar? and break 3 rocks in the mine (the article and gap questions).",
                'S', N(41, 43), O("play:serestar", "Juega a ¿Ser o estar?", "Play Ser or Estar"), O("mine::3", "Rompe 3 rocas", "Break 3 rocks")),
            Q(57, 15, '5', 'μ', "El Rey Trol", "The Troll King",
                "Defeat the **Troll King** on the third floor of the citadel. The twins will want to hear about it.",
                'X', N(56), O("boss:3", "Vence al Rey Trol", "Defeat the Troll King")).With(lexa: 50),
            Q(58, 15, 'ν', 'ν', "Buenos modales", "Good Manners",
                "Don Cortés (in the Academy) insists on manners. Greet all ten visitors properly: **10 of 10** at ¿Tú o usted?",
                'L', N(42), O("score:courtesy:10", "10 de 10", "10 out of 10")).With(i: "hat"),
            Q(64, 17, '5', '5', "Charlas", "Chats",
                "People around the valley want to talk. Finish a conversation with **Rosa** (wheat fields), **Benito** (the north-east meadow) and **Pepe** (the hills).",
                'M', N(57), O("convo:β", "Habla con Rosa", "Talk with Rosa"), O("convo:γ", "Habla con Benito", "Talk with Benito"), O("convo:δ", "Habla con Pepe", "Talk with Pepe")),
            Q(65, 17, 'ε', 'ε', "El hermano de Inés", "Inés's Brother",
                "Inés's brother came back from the citadel unable to speak. Old stories say a rare fish can help. **Catch a rare fish** (or better).",
                'L', N(38, 57), O("catchrarity:3", "Pesca un pez raro", "Catch a rare fish")).With(doneEs: "Mi hermano... ha dicho una palabra: «Gracias». ¡Gracias a ti!",
                doneEn: "My brother... he said a word: «Gracias». Thank you!"),
            Q(67, 18, 'ĥ', 'ĥ', "Una reliquia para el minero", "A Relic for the Miner",
                "Don Ernesto believes the mine hides things older than the village. **Find a relic** in any rock (the miner's helmet doubles your chances).",
                'L', N(35), O("relic::1", "Encuentra una reliquia", "Find a relic")),
            Q(69, 20, '5', '5', "La preparación IV", "Getting Ready IV",
                "The fog sorcerer tests **questions, replies, tú and usted, numbers and time**. Play ¿Tú o usted?, bingo, and finish two conversations.",
                'S', N(57), O("play:courtesy", "Juega a ¿Tú o usted?", "Play Tú or Usted"), O("play:bingo", "Juega al bingo", "Play bingo"), O("convo:*:2", "Termina 2 conversaciones", "Finish 2 conversations")),
            Q(70, 20, '5', 'ο', "El Brujo de la Niebla", "The Fog Sorcerer",
                "Defeat the **Fog Sorcerer** on the fourth floor. Doña Lola is planning a party at the tavern.",
                'X', N(69), O("boss:4", "Vence al Brujo de la Niebla", "Defeat the Fog Sorcerer")).With(lexa: 60,
                doneEs: "¡Esta noche hay fiesta en la taberna! La gente vuelve a hablar.", doneEn: "There's a party in the tavern tonight! People are talking again."),

            // ---- Chapter 3: yesterday and tomorrow (levels 20-35)
            Q(71, 20, '@', '@', "La fragua fría", "The Cold Forge",
                "Bruno the blacksmith's forge is cold: a blade only holds if the right verb is spoken over it. Use the **anvil** in the Herrería and **forge any blade** (not scrap).",
                'M', N(70), O("win:forge", "Forja una hoja", "Forge a blade")),
            Q(72, 22, '@', '@', "Acero y verbos", "Steel and Verbs",
                "Now a real one: forge a **silver blade** (quality 9 or more).",
                'L', N(71), O("score:forge:9", "Calidad 9 o más", "Quality 9 or more")).With(i: "shortsword"),
            Q(73, 20, '5', 'Ø', "La torre en el bosque", "The Tower in the Forest",
                "Sabia says a woman called **Doña Runa** knows rune magic. Her tower stands in a clearing deep in the forest: take the forest path south from the bridge, then the small path east.",
                'M', N(70), O("enter:tower", "Entra en la torre rúnica", "Go into the Rune Tower")),
            Q(74, 25, 'Ø', 'Ø', "Aprendiz de maga", "Mage's Apprentice",
                "Open the spellbook (**K**), **learn Chispa**, then cast it at a monster by pressing **its slot number** (1-6).",
                'L', N(73), O("learn:spark", "Aprende Chispa", "Learn Chispa"), O("cast:spark", "Lanza Chispa", "Cast Chispa")),
            Q(75, 25, 'Ø', 'Ø', "El primer encantamiento", "The First Enchantment",
                "Use the **altar** in the tower to put an enchantment on something you are wearing.",
                'M', N(74), O("enchant", "Encanta algo", "Enchant something")).With(lexa: 100),
            Q(84, 24, 'δ', 'Ø', "El nombre borrado", "The Erased Name",
                "Pepe found a Roman coin with a name scratched out. Find a **moneda romana** in the mine or the hills and bring it to **Doña Runa**.",
                'M', N(67, 73), O("give:relic_coin:1", "Lleva una moneda romana", "Bring a Roman coin")).With(
                doneEs: "Este nombre... Escribano. No. No puede ser. Vuelve más tarde, por favor.", doneEn: "This name... Escribano. No. It can't be. Come back later, please."),
            Q(85, 25, '5', '5', "La preparación V", "Getting Ready V",
                "The Ice King tests **the present and the past**. Forge a blade and finish a conversation.",
                'S', N(70), O("play:forge", "Juega en la forja", "Use the forge"), O("convo:*", "Termina una conversación", "Finish a conversation")),
            Q(86, 25, '5', '1', "El Rey de Hielo", "The Ice King",
                "Defeat the **Ice King** on the fifth floor, frozen in a single moment of the past.",
                'X', N(85), O("boss:5", "Vence al Rey de Hielo", "Defeat the Ice King")).With(lexa: 70,
                doneEs: "Me acuerdo... Se llamaba Antonio. Mi marido se llamaba Antonio. Gracias, cariño.",
                doneEn: "I remember... His name was Antonio. My husband's name was Antonio. Thank you, dear."),
            Q(95, 30, '5', 'Ø', "La Serpiente Emplumada", "The Feathered Serpent",
                "Defeat the **Feathered Serpent** on the sixth floor. It tests **the future and commands**.",
                'X', N(86), O("boss:6", "Vence a la Serpiente Emplumada", "Defeat the Feathered Serpent")).With(lexa: 80),
            Q(101, 32, 'ĥ', 'Ø', "Los cuatro hallazgos", "The Four Finds",
                "Collect **all four relics** (arrowhead, fossil, Roman coin, amphora) and show them to Doña Runa.",
                'L', N(84), O("relics::4", "Encuentra las 4 reliquias", "Find the 4 relics")).With(
                doneEs: "Los cuatro juntos dicen la verdad. El Rey Demonio era Escribano, el primer escriba. Y yo... fui su aprendiz.",
                doneEn: "Together the four tell the truth. The Demon King was Escribano, the first scribe. And I... was his apprentice."),
            Q(104, 35, '5', '@', "El Gigante de Lava", "The Lava Giant",
                "Defeat the **Lava Giant** on the seventh floor. He speaks in **long sentences**.",
                'X', N(95), O("boss:7", "Vence al Gigante de Lava", "Defeat the Lava Giant")).With(lexa: 90),

            // ---- Chapter 4 and 5: the scribe's name (levels 35-50)
            Q(112, 40, '5', '5', "La Bruja del Espejo", "The Mirror Witch",
                "Defeat the **Mirror Witch** on the eighth floor. She tests **translation both ways**.",
                'X', N(104), O("boss:8", "Vence a la Bruja del Espejo", "Defeat the Mirror Witch")).With(lexa: 100),
            Q(119, 45, '5', 'ε', "El Caballero Sin Nombre", "The Nameless Knight",
                "Defeat the **Nameless Knight** on the ninth floor. He tests **everything**. Inés will want to know.",
                'X', N(112), O("boss:9", "Vence al Caballero Sin Nombre", "Defeat the Nameless Knight")).With(lexa: 120),
            Q(122, 50, '5', '5', "El Rey Demonio", "The Demon King",
                "The last stair is open. Defeat **El Rey Demonio** on the tenth floor and bring the words home.",
                'X', N(119), O("boss:10", "Vence al Rey Demonio", "Defeat the Demon King")).With(lexa: 300,
                doneEs: "Las palabras vuelven. Escucha: todo el valle está hablando.", doneEn: "The words are coming back. Listen: the whole valley is talking."),
            // ---- the new village buildings and their activities (plan section 6)
            Q(24, 5, 'κ', 'κ', "La hora del pueblo", "Village Time",
                "Maese Segundo looks after the clock on the plaza terrace. He says a time; you **drag the hands** and ring the bell. Get **6 of 8** right in one round.",
                'M', N(10), O("score:clock:6", "Acierta 6 de 8 horas", "Get 6 of 8 times")),
            Q(25, 5, '3', '3', "Simón dice", "Simon Says",
                "Luna wants to play **Simón dice** in the plaza. Do what she says with your own controls (Space jumps, Shift crouches...), but **only** when she starts with «Simón dice». Score **10**.",
                'M', N(9), O("score:simon:10", "Consigue 10 puntos", "Score 10 points")).With(i: "candy", n: 5),
            Q(29, 6, '6', '6', "La cocina de Carmen", "Carmen's Kitchen",
                "Carmen will teach you to cook. Talk to her (or use the **oven** in the bakery) and **cook 2 recipes**: pick the ingredient, then the tool, exactly as the recipe says.",
                'M', N(3), O("cook::2", "Cocina 2 recetas", "Cook 2 recipes")).With(i: "dish_tortilla"),
            Q(31, 7, 'π', 'π', "El buhonero", "The Pedlar",
                "Tío Trapos sells rare things in the plaza, but only by haggling. His prices are in **words**. Buy something for at least **10% less** than his first price.",
                'M', N(10), O("score:haggle:10", "Ahorra un 10%", "Save 10%")),
            Q(32, 7, 'ϖ', 'ϖ', "De colores", "In Colours",
                "Doña Aguja the dressmaker (Calle Nueva) needs help. Dress the mannequin for **3 customers**: the dye has to **agree** with the garment (roja, rojos...).",
                'M', N(10), O("score:tailor:3", "Viste a 3 clientes", "Dress 3 customers")).With(i: "cloak"),
            Q(33, 7, 'ω', 'ω', "El mural del pueblo", "The Village Mural",
                "Maestro Pincel is painting the wall by the post office. Follow his instructions (colours and **where things are**): get **8 of 12** right.",
                'M', N(10), O("score:mural:8", "Acierta 8 de 12", "Get 8 of 12")),
            Q(34, 7, '3', '3', "El escondite", "Hide and Seek",
                "Luna hides somewhere in the village and tells you where: «Estoy detrás del pozo»... Walk there and **find her 3 times**.",
                'M', N(25), O("score:hide:3", "Encuentra a Luna 3 veces", "Find Luna 3 times")).With(i: "chocolate", n: 2),
            Q(45, 10, 'ϕ', 'ϕ', "Me duele todo", "Everything Hurts",
                "Don Remedio's apothecary (Calle Nueva) is full of patients. Click **where it hurts**, then mix the herbs on the prescription. **Cure 5** in one round.",
                'M', N(27), O("score:apothecary:5", "Cura a 5 pacientes", "Cure 5 patients")).With(i: "potion_heal", n: 2),
            Q(50, 12, 'ψ', 'ψ', "Mi casa, mi hogar", "My House, My Home",
                "Don Serrucho the carpenter (beside the post office) reads where each piece of furniture goes. **Furnish a room** with at most one mistake.",
                'M', N(27), O("score:furniture:5", "Amuebla la habitación", "Furnish the room")),
            Q(51, 12, 'ϒ', 'ϒ', "El cartero", "The Postman",
                "Doña Carta needs a postman. Each letter has an address in Spanish («la casa al lado del pozo»). **Deliver 5 letters** in one run.",
                'M', N(27), O("score:post:5", "Reparte 5 cartas", "Deliver 5 letters")),
            Q(52, 13, 'ϒ', 'ϒ', "Cartas de lejos", "Letters from Afar",
                "Pen pals from other valleys have written. **Answer a letter**: tú for friends, usted for grown-ups.",
                'M', N(51), O("letter", "Contesta una carta", "Answer a letter")),
            Q(53, 13, 'ϟ', '3', "El día de Luna", "Luna's Day",
                "Luna's mother (in their house, north-west) wants Luna's day on the calendar. Read when Luna **se levanta, desayuna, se acuesta**... and **place every card**. Then tell Luna.",
                'M', N(25), O("play:lunaday", "Ordena el día de Luna", "Put Luna's day in order")),
            Q(54, 13, 'κ', 'κ', "¿A qué hora?", "At What Time?",
                "Maese Segundo wants a perfect round now: **8 of 8**, with «y cuarto», «menos diez»...",
                'L', N(24), O("score:clock:8", "8 de 8", "8 out of 8")),
            Q(59, 15, 'ν', 'ϝ', "El ayuntamiento abre", "The Town Hall Opens",
                "The town hall (north street, by the plaza) has opened again. Go in and greet the mayor, **Doña Clara**, politely.",
                'M', N(58), O("touch:ϝ", "Saluda a la alcaldesa", "Greet the mayor")).With(
                doneEs: "Encantada. Si quiere trabajo, mire el tablón: cada día hay misiones nuevas.", doneEn: "Pleased to meet you. If you want work, look at the board: there are new jobs every day."),
            Q(60, 16, 'ϛ', 'ϛ', "El caso del queso robado", "The Case of the Stolen Cheese",
                "Inspectora Pista (in the town hall) has a case. Ask each suspect **¿Dónde? ¿Cuándo? ¿Con quién? ¿Qué viste?** and find the **two notes that can't both be true**.",
                'L', N(59), O("case:1", "Resuelve el caso 1", "Solve case 1")),
            Q(61, 17, 'ϛ', 'ϛ', "El caso del gallo mudo", "The Case of the Silent Rooster",
                "The rooster didn't crow this morning. Someone is lying about it. **Solve case 2.**",
                'L', N(60), O("case:2", "Resuelve el caso 2", "Solve case 2")),
            Q(62, 16, 'ρ', 'ρ', "Dados y mentiras", "Dice and Lies",
                "Paquita plays **liar's dice** in the tavern. Bid («Hay tres cincos») or call the lie («¡No te creo!»). **Win a game.**",
                'M', N(30), O("dicewin", "Gana una partida", "Win a game")).With(gold: 60),
            Q(63, 16, 'τ', 'τ', "El pregonero", "The Town Crier",
                "Don Pregón shouts the news in the plaza, once. Listen (or read fast) and answer **3 questions** about it.",
                'M', N(27), O("score:crier:3", "Acierta 3 preguntas", "Get 3 questions right")),
            Q(82, 22, 'ϗ', 'ϗ', "Érase una vez", "Once Upon a Time",
                "Doña Flora's library holds the valley's tales. **Read 3 tales** and put each one back in order.",
                'L', N(70), O("tale::3", "Lee 3 cuentos", "Read 3 tales")).With(i: "book"),
            Q(83, 24, 'ϛ', 'ϛ', "El caso de la campana", "The Case of the Bell",
                "The bell didn't ring at midnight. This case turns on **«estaba» vs «estuve»**, how people describe what was going on and what happened. **Solve case 3.**",
                'L', N(61), O("case:3", "Resuelve el caso 3", "Solve case 3")),
            Q(90, 26, 'ϙ', 'ϙ', "El gimnasio", "The Gym",
                "Sargento Músculo (Calle Nueva) shouts the next move a moment before it lands. React to **15 of 20** calls to earn **+1 Fuerza** (Strength).",
                'M', N(70), O("score:gym:15", "Reacciona a 15 de 20", "React to 15 of 20")),
            Q(93, 28, 'σ', 'σ', "Las cartas de runas", "The Rune Cards",
                "Don Naipe plays a card game made of words. Adjectives must **agree** with the noun, verbs must **match** it (el lobo ataca, los lobos atacan). **Win your first duel.**",
                'M', N(70), O("cardwin", "Gana un duelo", "Win a duel")),
            Q(109, 37, 'σ', 'σ', "El torneo de cartas", "The Card Tournament",
                "Beat **4 opponents** at Baraja de runas: Don Naipe, Paquita, Carmen and the hunter.",
                'L', N(93), O("cardwin::4", "Gana 4 duelos", "Win 4 duels")).With(lexa: 40),

            // ---- daily quests from the town hall board (ids 1000+; they come back every day)
            Q(1001, 1, 'Ю', '\0', "La palabra del día", "Word of the Day", "Solve today's **word of the day** (the desk in the town hall or the library).", 'S', N(), O("wordle", "Adivina la palabra", "Guess the word")),
            Q(1002, 1, 'Ю', '\0', "El pan nuestro", "Our Daily Bread", "**Cook** any recipe in Carmen's kitchen.", 'S', N(), O("cook", "Cocina algo", "Cook something")),
            Q(1003, 1, 'Ю', '\0', "Pescado fresco", "Fresh Fish", "**Catch 3 fish** anywhere.", 'S', N(), O("catch::3", "Pesca 3 peces", "Catch 3 fish")),
            Q(1004, 1, 'Ю', '\0', "Leña para el invierno", "Wood for Winter", "**Fell 2 trees.**", 'S', N(), O("chop::2", "Tala 2 árboles", "Fell 2 trees")),
            Q(1005, 1, 'Ю', '\0', "El reparto", "The Round", "Deliver **5 letters** in one run for Doña Carta.", 'S', N(), O("score:post:5", "Reparte 5 cartas", "Deliver 5 letters")),
            Q(1006, 1, 'Ю', '\0', "Monstruos cerca", "Monsters Nearby", "**Defeat 5 monsters** of any kind.", 'S', N(), O("kill::5", "Vence a 5 monstruos", "Defeat 5 monsters")),
            Q(1007, 1, 'Ю', '\0', "Día de consulta", "Surgery Day", "**Cure 4 patients** in one round at the apothecary.", 'S', N(), O("score:apothecary:4", "Cura a 4 pacientes", "Cure 4 patients")),
            Q(1008, 1, 'Ю', '\0', "La noticia", "The News", "Answer **3 of the crier's questions** right.", 'S', N(), O("score:crier:3", "Acierta 3 preguntas", "Get 3 right")),
            Q(1009, 1, 'Ю', '\0', "Un poco de estudio", "A Little Study", "**Read 1 tale** in the library.", 'S', N(), O("tale", "Lee un cuento", "Read a tale")),
            Q(1010, 1, 'Ю', '\0', "Una partida", "A Game", "Win a game of **liar's dice** or **rune cards**.", 'S', N(), O("dicewin", "Gana a los dados", "Win at dice")),

            Q(124, 50, 'ζ', 'ζ', "Otros valles", "Other Valleys",
                "Tomé the pilgrim has seen other valleys fall silent. Talk to him by the south bridge.",
                'M', N(122), O("convo:ζ", "Habla con Tomé", "Talk with Tomé")).With(
                doneEs: "Hay valles al este donde hablan otras lenguas. Cuando quieras, te llevo.", doneEn: "There are valleys to the east where they speak other languages. Whenever you like, I'll take you."),
        };

        static Quest With(this Quest q, string i = null, int n = 1, int gold = 0, int lexa = 0, string doneEs = null, string doneEn = null)
        {
            if (i != null) { q.item = i; q.itemCount = n; }
            q.extraGold = gold;
            if (lexa > 0) q.lexa = lexa;
            if (doneEs != null) { q.doneEs = doneEs; q.doneEn = doneEn; }
            return q;
        }

        public static Quest Get(int id) => All.Find(q => q.id == id);

        // ------------------------------------------------------------ state
        static SaveData D => GameState.Data;
        public static event Action Changed;

        public static QuestState Active(int id) => D.quests.Find(s => s.id == id);
        public static bool Done(int id) => D.questsDone.Contains(id);

        public static bool IsDaily(Quest q) => q.id >= 1000;

        public static bool CanTake(Quest q) =>
            (IsDaily(q) ? !D.dailyDone.Contains(q.id) : !Done(q.id)) && Active(q.id) == null && Array.TrueForAll(q.needs, Done);

        /// <summary>Today's four daily quests on the town hall board (a new set each real day).</summary>
        public static List<Quest> Dailies()
        {
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            if (D.dailyDate != today)
            {
                D.dailyDate = today;
                D.dailyDone.Clear();
                D.quests.RemoveAll(s => s.id >= 1000);            // yesterday's unfinished dailies expire
            }
            var pool = All.FindAll(IsDaily);
            var rng = new System.Random(DateTime.Today.DayOfYear + DateTime.Today.Year * 400);
            for (int i = pool.Count - 1; i > 0; i--) { int j = rng.Next(i + 1); (pool[i], pool[j]) = (pool[j], pool[i]); }
            return pool.GetRange(0, Math.Min(4, pool.Count));
        }

        public static bool LevelOk(Quest q) => D.level >= q.level;

        public static bool Complete(Quest q)
        {
            var st = Active(q.id);
            if (st == null) return false;
            for (int i = 0; i < q.objectives.Length; i++)
                if (Progress(q, st, i) < q.objectives[i].count) return false;
            return true;
        }

        /// <summary>Progress of one objective. "give" and "have" are read from the bag live.</summary>
        public static int Progress(Quest q, QuestState st, int i)
        {
            var o = q.objectives[i];
            if (o.type == "give" || o.type == "have") return Math.Min(o.count, GameState.Count(o.arg));
            if (o.type == "relics") { int n = 0; foreach (var r in Mine.Relics) if (D.relicsFound.Contains(r)) n++; return n; }
            if (o.type == "level") return D.level;
            return i < st.progress.Count ? st.progress[i] : 0;
        }

        /// <summary>The early quests were redone (version 2): progress on the ones that changed or were removed is
        /// cleared once, so an old save gets the new versions offered again.</summary>
        public static void Migrate()
        {
            if (D == null || D.questVersion >= 2) return;
            var changed = new HashSet<int> { 2, 3, 5, 6, 7, 8, 10, 11, 13, 14, 15, 16, 19, 20, 22, 23, 30 };
            D.questsDone.RemoveAll(changed.Contains);
            D.quests.RemoveAll(st => changed.Contains(st.id));
            D.questsTracked.RemoveAll(changed.Contains);
            D.questVersion = 2;
        }

        public static void Accept(Quest q)
        {
            if (!CanTake(q)) return;
            var st = new QuestState { id = q.id };
            foreach (var _ in q.objectives) st.progress.Add(0);
            D.quests.Add(st);
            // things already true count at once (a hat already worn, a pet already following ...)
            for (int i = 0; i < q.objectives.Length; i++)
            {
                var o = q.objectives[i];
                if (o.type == "equip" && Enum.TryParse(o.arg, out EquipSlot slot) && GameState.Equipped(slot) != null) st.progress[i] = o.count;
                if (o.type == "pet" && !string.IsNullOrEmpty(D.pet)) st.progress[i] = o.count;
                if (o.type == "learn" && Magic.Rank(o.arg) > 0) st.progress[i] = o.count;
                if (o.type == "boss" && int.TryParse(o.arg, out int f) && D.dungeonFloor >= f) st.progress[i] = o.count;
            }
            GameState.Say("Misión aceptada: " + q.es);
            if (q.turnIn == '\0' && Complete(q)) Finish(q);
            GameState.Save();
            Changed?.Invoke();
        }

        public static void Abandon(int id)
        {
            D.quests.RemoveAll(s => s.id == id);
            Changed?.Invoke();
        }

        /// <summary>XP for a quest: a share of what its level needs (S 10%, M 20%, L 35%, XL 60%).</summary>
        public static int XpFor(Quest q) => Mathf.RoundToInt(GameState.XpForLevel(q.level) * (q.size == 'S' ? 0.1f : q.size == 'M' ? 0.2f : q.size == 'L' ? 0.35f : 0.6f));
        public static int GoldFor(Quest q) => q.level * (q.size == 'S' ? 5 : q.size == 'M' ? 10 : q.size == 'L' ? 20 : 40) + q.extraGold;

        public static void Finish(Quest q)
        {
            if (!Complete(q)) return;
            foreach (var o in q.objectives)
                if (o.type == "give")
                    for (int left = o.count; left > 0;)
                    {
                        int slot = D.bag.FindIndex(b => b.id == o.arg);
                        if (slot < 0) break;
                        int take = Math.Min(left, D.bag[slot].count);
                        GameState.RemoveAt(slot, take);
                        left -= take;
                    }
            D.quests.RemoveAll(s => s.id == q.id);
            if (IsDaily(q)) D.dailyDone.Add(q.id); else D.questsDone.Add(q.id);
            GameState.AddGold(GoldFor(q));
            if (q.lexa > 0) GameState.AddCurrency(q.lexa);
            if (!string.IsNullOrEmpty(q.item)) GameState.AddItem(q.item, q.itemCount);
            GameState.AddXp(SkillType.Exploration, XpFor(q));
            GameState.Say("¡Misión completada! " + q.es);
            GameState.Save();
            Changed?.Invoke();
            StartAutomatic();
        }

        /// <summary>Quests with no giver start by themselves (the first one, when you arrive).</summary>
        public static void StartAutomatic()
        {
            foreach (var q in All)
                if (q.giver == '\0' && CanTake(q) && LevelOk(q)) Accept(q);
        }

        // ------------------------------------------------------------ the game reports what you do
        /// <summary>Something happened: add to every active objective of this type (and matching arg).</summary>
        public static void Count(string type, string arg = "", int amount = 1, int level = 0, string unique = null)
        {
            if (D == null) return;
            bool any = false;
            foreach (var st in D.quests.ToArray())
            {
                var q = Get(st.id);
                if (q == null) continue;
                if (st.seen == null) st.seen = new List<string>();
                // "unique" things (words read...) count once per quest, from when the quest was accepted
                if (unique != null && st.seen.Contains(unique)) continue;
                bool counted = false;
                for (int i = 0; i < q.objectives.Length; i++)
                {
                    var o = q.objectives[i];
                    if (o.type != type || o.IsScore || !Matches(o.arg, arg) || level < o.minLevel) continue;
                    while (st.progress.Count <= i) st.progress.Add(0);
                    if (st.progress[i] >= o.count) continue;
                    st.progress[i] = Math.Min(o.count, st.progress[i] + amount);
                    any = counted = true;
                    if (st.progress[i] >= o.count) GameState.Say("✔ " + o.es);
                    else if (o.count > 1) GameState.Say(o.es + "  " + st.progress[i] + "/" + o.count);
                }
                if (counted && unique != null) st.seen.Add(unique);
                if (any && q.turnIn == '\0' && Complete(q)) Finish(q);
            }
            if (any) Changed?.Invoke();
        }

        /// <summary>A round of an activity ended with this result: counts for "play" and for "score" (best round).</summary>
        /// <summary>A round of some activity just ended (GameWindow shows the "game over" card).</summary>
        public static event Action<string, int> Scored;

        public static void Score(string activity, int value)
        {
            Scored?.Invoke(activity, value);
            if (D == null) return;
            if (!D.activitiesPlayed.Contains(activity)) D.activitiesPlayed.Add(activity);
            Count("play", activity);
            bool any = false;
            foreach (var st in D.quests.ToArray())
            {
                var q = Get(st.id);
                if (q == null) continue;
                bool changed = false;
                for (int i = 0; i < q.objectives.Length; i++)
                {
                    var o = q.objectives[i];
                    if (!o.IsScore || o.arg != activity) continue;
                    while (st.progress.Count <= i) st.progress.Add(0);
                    int before = st.progress[i];
                    st.progress[i] = Math.Min(o.count, Math.Max(before, value));
                    if (st.progress[i] != before) { any = changed = true; if (st.progress[i] >= o.count) GameState.Say("✔ " + o.es); }
                }
                if (changed && q.turnIn == '\0' && Complete(q)) Finish(q);
            }
            if (any) Changed?.Invoke();
        }

        public static void Played(string activity) => Score(activity, 0);

        static bool Matches(string want, string got)
        {
            if (string.IsNullOrEmpty(want) || want == "*") return true;
            if (want.EndsWith("*")) return got.StartsWith(want.Substring(0, want.Length - 1));
            return want == got;
        }

        /// <summary>For a villager: '?' if you can hand something in, '!' if they have a quest for you,
        /// '·' if they will have one at a higher level, or '\0' for nothing.</summary>
        public static char Marker(char villager)
        {
            if (D == null) return '\0';
            foreach (var st in D.quests)
            {
                var q = Get(st.id);
                if (q != null && q.turnIn == villager && Complete(q)) return '?';
            }
            bool later = false;
            foreach (var q in All)
            {
                if (q.giver != villager || !CanTake(q)) continue;
                if (LevelOk(q)) return '!';
                later = true;
            }
            return later ? '·' : '\0';
        }

        /// <summary>The quest a villager wants to talk about first: one to hand in, then one to offer.</summary>
        public static (Quest quest, bool handIn) For(char villager)
        {
            foreach (var st in D.quests)
            {
                var q = Get(st.id);
                if (q != null && q.turnIn == villager && Complete(q)) return (q, true);
            }
            foreach (var q in All)
                if (q.giver == villager && CanTake(q) && LevelOk(q)) return (q, false);
            return (null, false);
        }

        // ------------------------------------------------------------ places named in "go" objectives
        public static readonly Dictionary<string, string> PlaceNames = new Dictionary<string, string>
        {
            { "well", "el pozo" }, { "windmill", "el molino" }, { "pond", "el estanque" }, { "lake", "el lago" },
            { "citadel", "la Ciudadela del Sol" }, { "fields", "los campos" }, { "hills", "las colinas" },
        };

        public static readonly Dictionary<string, (int x, int y, int r)> Places = new Dictionary<string, (int, int, int)>
        {
            { "well", (20, 22, 3) }, { "windmill", (8, 10, 4) }, { "pond", (58, 50, 9) }, { "lake", (150, 44, 14) },
            { "citadel", (100, 17, 4) }, { "fields", (46, 83, 10) }, { "hills", (151, 82, 14) },
        };
    }

}

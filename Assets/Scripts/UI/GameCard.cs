using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LLG
{
    /// <summary>
    /// The cards every mini-game shows:
    ///  * before it starts, "Cómo se juega": the rules in Spanish with the English under them, and a
    ///    "¡A jugar!" button (or Enter). The game is paused until you press it.
    ///  * when a round ends, "¡Fin de la partida!" with "Otra vez" (play again) and "Salir" (leave), so a
    ///    finished or failed game never just sits there.
    /// GameWindow shows them by itself for every game listed in <see cref="Games"/> (the end card comes when
    /// the game reports its result through Quests.Score). Archery and fishing call them directly.
    /// </summary>
    public class GameCard : MonoBehaviour
    {
        public class Info
        {
            public string activity, es, en;
            public bool endCard = true;         // false: the game ends very often (mining: every rock), no end card
            public bool oncePerSession;         // the rules only the first time this session
        }

        static Info G(string activity, string es, string en, bool endCard = true, bool once = false) =>
            new Info { activity = activity, es = es, en = en, endCard = endCard, oncePerSession = once };

        /// <summary>The rules of every game, by window class name.</summary>
        public static readonly Dictionary<string, Info> Games = new Dictionary<string, Info>
        {
            { "AlphabetGame", G("alphabet",
                "Parte 1: escucha el nombre de una letra (\"jota\") y haz clic en esa letra. Parte 2: escucha una palabra y elige cómo se escribe, o contesta una pregunta sobre los sonidos. Después de cada respuesta verás la regla. Pulsa el altavoz para oírlo otra vez.",
                "Part 1: listen to a letter's name (\"jota\") and click that letter. Part 2: listen to a word and pick how it's spelled, or answer a question about the sounds. After each answer you see the rule. Press the speaker to hear it again.") },
            { "HarvestGame", G("harvestgame",
                "Arriba dice qué palabras atrapar (por ejemplo: la comida). Mueve la cesta con el ratón o con A / D. Atrapa solo las palabras de ese tema. Una palabra equivocada te quita una vida. Tienes 45 segundos y 3 vidas.",
                "The top line says which words to catch (for example: food). Move the basket with the mouse or A / D. Catch only words from that topic. A wrong word costs a life. You have 45 seconds and 3 lives.") },
            { "BingoGame", G("bingo",
                "Doña Lola dice números en español (\"treinta y cinco\"). Si el número está en tu cartón, haz clic en él. Cuatro en línea (horizontal, vertical o diagonal) gana. Un número que no ha dicho te quita una vida.",
                "Doña Lola calls numbers in Spanish words (\"treinta y cinco\" = 35). If it's on your card, click it. Four in a row (across, down or diagonal) wins. Clicking a number she hasn't called costs a life.") },
            { "PairsGame", G("pairs",
                "Hay 16 cartas boca abajo: 8 palabras en español y sus 8 significados en inglés. Gira dos cartas. Si son pareja, se quedan arriba. Menos turnos = más oro.",
                "16 cards are face down: 8 Spanish words and their 8 English meanings. Turn two over. If they match, they stay up. Fewer turns = more gold.") },
            { "ForgeGame", G("forge",
                "Forja una espada en cinco golpes. Para cada golpe, elige la forma correcta del verbo (mira la persona y si es ayer, hoy o mañana). Luego para el martillo en el centro de la barra. Tres errores y el metal se enfría.",
                "Forge a blade in five strikes. For each strike, pick the right form of the verb (check the person and whether it's yesterday, today or tomorrow). Then stop the hammer in the middle of the bar. Three mistakes and the metal goes cold.") },
            { "SerEstarGame", G("serestar",
                "Sale una frase con un hueco. Elige SER (izquierda, A o ←) o ESTAR (derecha, D o →). Después te dice por qué. Tienes 60 segundos; las rachas dan más puntos.",
                "A sentence with a gap appears. Choose SER (left, A or ←) or ESTAR (right, D or →). It then tells you why. You have 60 seconds; streaks score more.") },
            { "CourtesyGame", G("courtesy",
                "Llegan diez visitantes. Salúdalos bien: \"tú\" con amigos, familia y niños; \"usted\" con desconocidos, mayores y gente importante. Tres errores y se acaba.",
                "Ten visitors arrive. Greet each one the right way: \"tú\" for friends, family and children; \"usted\" for strangers, older people and important people. Three slips and it's over.") },
            { "ArticleGame", G("articles",
                "Sale una palabra. Elige su artículo: el, la, los o las (botones o teclas 1-4). Tienes 45 segundos; las rachas dan más puntos.",
                "A noun appears. Pick its article: el, la, los or las (buttons or keys 1-4). You have 45 seconds; streaks score more.") },
            { "IntrusoGame", G("intruso",
                "Salen cuatro palabras: tres son del mismo tema y una no. Haz clic en la que no encaja.",
                "Four words appear: three belong to the same topic and one doesn't. Click the one that doesn't fit.") },
            { "DetectiveGame", G("detective",
                "Elige a un sospechoso y una pregunta (¿Dónde? ¿Cuándo? ¿Con quién? ¿Qué viste?). Sus respuestas van a tu cuaderno. Para acusar al mentiroso, elige las dos notas que no pueden ser verdad a la vez.",
                "Pick a suspect and a question (Where? When? With whom? What did you see?). Their answers go into your notebook. To accuse the liar, pick the two notes that can't both be true.") },
            { "LibraryGame", G("library",
                "Lee un cuento corto. Después pon sus frases en orden y contesta una pregunta sobre él.",
                "Read a short tale. Then put its sentences back in order and answer one question about it.") },
            { "WordleGame", G("wordle",
                "Adivina la palabra española de cinco letras en seis intentos. Escribe con el teclado o haz clic en las letras. Verde = letra bien colocada. Amarillo = está en la palabra, en otro sitio. Gris = no está.",
                "Guess the five-letter Spanish word in six tries. Type, or click the letters. Green = right letter, right place. Yellow = in the word, somewhere else. Grey = not in the word.") },
            { "LunaDayGame", G("lunaday",
                "La madre de Luna cuenta su día con horas (\"Luna se levanta a las siete\"). Pon cada tarjeta en la hora correcta del día.",
                "Luna's mother describes Luna's day with times (\"Luna se levanta a las siete\" = Luna gets up at seven). Put each card on the right hour of the day.") },
            { "LetterGame", G("letter",
                "Un amigo te escribe una carta. Construye la respuesta con partes: un saludo, una respuesta a cada pregunta y una despedida. Con amigos usa tú; con adultos usa usted.",
                "A pen pal writes to you. Build your reply from parts: a greeting, an answer to each question, and a goodbye. Use tú with friends and usted with grown-ups.") },
            { "FurnitureGame", G("furniture",
                "El carpintero dice dónde va cada mueble (\"Pon la mesa en el centro\"). Haz clic en la casilla correcta del plano.",
                "The carpenter says where each piece of furniture goes (\"Pon la mesa en el centro\" = put the table in the middle). Click the right square on the plan.") },
            { "MusicGame", G("music",
                "Construye un verso en español: haz clic en sus palabras en orden. Cada palabra correcta toca una nota. Son tres versos.",
                "Build a Spanish verse by clicking its words in order. Each right word plays a note. There are three verses.") },
            { "ClockGame", G("clock",
                "Maese Segundo dice una hora en español. Arrastra las agujas del reloj a esa hora y toca la campana. Son ocho horas.",
                "Maese Segundo says a time in Spanish. Drag the clock's hands to that time and ring the bell. There are eight times.") },
            { "KitchenGame", G("kitchen",
                "Sigue la receta. En cada paso haz clic en el ingrediente y luego en el utensilio, tantas veces como diga (\"Corta dos tomates\" = tomate, cuchillo, dos veces). Tres errores y el plato se estropea.",
                "Follow the recipe. For each step, click the ingredient, then the tool, as many times as it says (\"Corta dos tomates\" = tomato, knife, twice). Three mistakes spoil the dish.") },
            { "ApothecaryGame", G("apothecary",
                "Un paciente dice qué le duele (\"Me duele la rodilla\"). Haz clic en esa parte del cuerpo y luego mezcla las dos hierbas de la receta. Son seis pacientes.",
                "A patient says what hurts (\"Me duele la rodilla\" = my knee hurts). Click that part of the body, then mix the two herbs the prescription names. There are six patients.") },
            { "TailorGame", G("tailor",
                "Viste el maniquí como pide el cliente (\"Quiero una falda roja\"). Elige cada prenda y luego el tinte que concuerda con ella: rojo, roja, rojos o rojas.",
                "Dress the mannequin the way the customer asks (\"Quiero una falda roja\" = I want a red skirt). Pick each garment, then the dye whose ending agrees with it: rojo, roja, rojos or rojas.") },
            { "MuralGame", G("mural",
                "Lee la instrucción (\"Pinta el cielo de azul\"). Elige el color y luego haz clic en esa parte del dibujo.",
                "Read the instruction (\"Pinta el cielo de azul\" = paint the sky blue). Pick the colour, then click that part of the picture.") },
            { "HaggleGame", G("haggle",
                "El buhonero dice su precio en palabras (\"ochocientos cincuenta\"). Escribe tu oferta en números. Sus respuestas te dicen si estás cerca. ¡Si ofreces muy poco, se enfada y se va!",
                "The pedlar says his price in words (\"ochocientos cincuenta\" = 850). Type your offer in numbers. His replies tell you how close you are. Offer far too little and he packs up and leaves!") },
            { "GymGame", G("gym",
                "Tu compañero grita el golpe justo antes de que llegue: \"¡Izquierda!\" (A o ←), \"¡Derecha!\" (D o →), \"¡Agáchate!\" (S o ↓), \"¡Golpea!\" (Espacio). Con \"¡No...!\" no hagas nada. Son 20 golpes.",
                "Your partner calls the move just before it lands: \"¡Izquierda!\" (left: A or ←), \"¡Derecha!\" (right: D or →), \"¡Agáchate!\" (duck: S or ↓), \"¡Golpea!\" (hit: Space). If the call starts with \"¡No...!\", do nothing. 20 calls.") },
            { "DiceGame", G("dice",
                "Cada jugador tira cinco dados escondidos. En tu turno, sube la apuesta (\"Hay tres cincos\" = hay por lo menos tres cincos en toda la mesa) o di \"¡No te creo!\". El que se equivoca pierde un dado. Gana el último con dados.",
                "Everyone rolls five hidden dice. On your turn, raise the bid (\"Hay tres cincos\" = there are at least three fives on the whole table) or say \"¡No te creo!\" (I don't believe you). Whoever was wrong loses a die. The last player with dice wins.") },
            { "CardGame", G("cards",
                "Los sustantivos son criaturas, los adjetivos las hacen más fuertes y los verbos son acciones. Usa la forma que concuerda: lobo feroz / lobos feroces, el gato ataca / los gatos atacan. Una forma equivocada no funciona.",
                "Nouns are creatures, adjectives power them up, and verbs are actions. Use the form that agrees: lobo feroz / lobos feroces, el gato ataca / los gatos atacan. A wrong form fizzles out.") },
            { "CrierGame", G("crier",
                "El pregonero da la noticia una vez, en voz alta y en la pantalla unos segundos. ¡Escucha bien! Luego tres vecinos te preguntan qué dijo.",
                "The town crier calls out the news once, out loud and on screen for a few seconds. Listen carefully! Then three villagers ask you what he said.") },
            { "MiningGame", G("mining",
                "Cada golpe de pico es una pequeña tarea en español: deletrear una palabra, elegir el artículo, completar una frase o elegir la palabra correcta. Acierta para romper la roca.",
                "Each swing of the pickaxe is a small Spanish task: spell a word, pick the article, fill a gap or pick the right word. Get it right to break the rock.", endCard: false, once: true) },
            { "ArcheryGame", G("archery",
                "Sale una palabra en inglés. Cuatro dianas llevan palabras en español. Dispara a la correcta (clic o teclas 1-4) antes de que se acabe el tiempo.",
                "An English word appears. Four targets carry Spanish words. Shoot the right one (click or keys 1-4) before time runs out.") },
            { "FishingGame", G("fishing",
                "Lanza y espera. Cuando el corcho se hunda, pulsa \"¡Tira!\" (o Espacio). Luego construye la frase en español palabra por palabra: cada palabra correcta acerca el pez; tres errores y se rompe el hilo.",
                "Cast and wait. When the bobber dips, press \"¡Tira!\" (or Space). Then build the Spanish sentence word by word: each right word pulls the fish closer; three wrong words and the line snaps.", endCard: false, once: true) },
        };

        static readonly HashSet<string> shownThisSession = new HashSet<string>();
        /// <summary>True while a rules card is up (Speech waits until you press "¡A jugar!").</summary>
        public static bool IntroShowing { get; private set; }

        MonoBehaviour game;
        Action close;
        GameObject card;
        bool intro, pausedTime;
        float savedScale = 1, showEndAt = -1;
        Action endAgain, endLeave;

        public static GameCard For(Transform panel, MonoBehaviour game, Action close)
        {
            var c = panel.GetComponent<GameCard>();
            if (c == null) c = panel.gameObject.AddComponent<GameCard>();
            c.game = game;
            c.close = close;
            return c;
        }

        /// <summary>Shows the rules (if this game has some and they're due), pausing the game until you press start.</summary>
        public void ShowIntro(string key)
        {
            if (!Games.TryGetValue(key, out var info)) return;
            if (info.oncePerSession && shownThisSession.Contains(key)) return;
            shownThisSession.Add(key);
            Hide();
            Build("Cómo se juega", "How to play", info.es, info.en, ("¡A jugar!", UIFactory.Green, Hide), (null, default, null));
            intro = true;
            IntroShowing = true;
            if (game != null) game.enabled = false;
            savedScale = Time.timeScale;
            Time.timeScale = 0;
            pausedTime = true;
        }

        /// <summary>A moment after a round ends: "¡Fin de la partida!" with play again (if possible) and leave.</summary>
        public void ShowEndSoon(string key, Action again, Action leave)
        {
            if (!Games.TryGetValue(key, out var info) || !info.endCard) return;
            if (card != null || showEndAt > 0) return;
            endAgain = again;
            endLeave = leave;
            showEndAt = Time.unscaledTime + 1.3f;       // let you see how the round ended first
        }

        void Update()
        {
            // games add buttons as they set up a round: the card always stays on top of them
            if (card != null && card.transform.GetSiblingIndex() != transform.childCount - 1) card.transform.SetAsLastSibling();
            if (showEndAt > 0 && Time.unscaledTime >= showEndAt)
            {
                showEndAt = -1;
                var again = endAgain;
                var leave = endLeave;
                Build("¡Fin de la partida!", "Game over!", "Mira tu resultado arriba. ¿Otra vez?", "Your result is shown above. Play again?",
                    again != null ? ("Otra vez", UIFactory.Green, () => { Hide(); again(); }) : (null, default, null),
                    ("Salir", UIFactory.Red, () => { Hide(); leave?.Invoke(); }));
                if (game != null) game.enabled = false;
            }
            if (card != null && intro && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))) Hide();
            else if (card != null && Input.GetKeyDown(KeyCode.Escape)) { Hide(); close?.Invoke(); }   // the game is paused, so Esc is handled here
        }

        /// <summary>Removes the card and lets the game run again.</summary>
        public void Hide()
        {
            showEndAt = -1;
            if (card != null) Destroy(card);
            card = null;
            if (game != null) game.enabled = true;
            if (pausedTime) { Time.timeScale = savedScale <= 0 ? 1 : savedScale; pausedTime = false; }
            if (intro) { intro = false; IntroShowing = false; Speech.FlushWaiting(); }
        }

        void OnDisable() => Hide();         // the window closed

        void Build(string titleEs, string titleEn, string es, string en, (string label, Color colour, Action act) left, (string label, Color colour, Action act) right)
        {
            var panel = (RectTransform)transform;
            var room = panel.rect.size;
            // a soft dim over the whole window (stretched, so the window's border check ignores it)
            var dim = UIFactory.Img("CardDim", panel, Vector2.zero, Vector2.zero, new Color(0.1f, 0.07f, 0.1f, 0.55f));
            dim.rectTransform.anchorMin = Vector2.zero;
            dim.rectTransform.anchorMax = Vector2.one;
            dim.rectTransform.offsetMin = new Vector2(8, 8);
            dim.rectTransform.offsetMax = new Vector2(-8, -44);      // the title bar (close, globe) stays usable
            dim.raycastTarget = true;           // the game underneath can't be clicked
            card = dim.gameObject;

            float w = Mathf.Min(420, room.x - 48), h = Mathf.Min(230, room.y - 40), k = h / 230f;
            var box = UIFactory.Panel("Card", dim.transform, Vector2.zero, new Vector2(w, h));
            box.rectTransform.anchorMin = box.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            UIFactory.Label("Title", box.transform, new Vector2(0, 88 * k), new Vector2(w - 40, 28 * k), titleEs + "  ·  " + titleEn, UIFactory.Purple, TextAnchor.MiddleCenter, 22, true);
            UIFactory.Label("Es", box.transform, new Vector2(0, 30 * k), new Vector2(w - 44, 80 * k), es, UIFactory.Ink, TextAnchor.MiddleCenter, 15);
            UIFactory.Label("En", box.transform, new Vector2(0, -42 * k), new Vector2(w - 44, 58 * k), en, UIFactory.Faded, TextAnchor.MiddleCenter, 13);
            bool two = left.label != null && right.label != null;
            if (left.label != null)
                UIFactory.Btn("Left", box.transform, new Vector2(two ? -80 : 0, -88 * k), new Vector2(140, 26), left.label, left.colour, left.act);
            if (right.label != null)
                UIFactory.Btn("Right", box.transform, new Vector2(two ? 80 : 0, -88 * k), new Vector2(140, 26), right.label, right.colour, right.act);
            card.transform.SetAsLastSibling();
        }
    }
}

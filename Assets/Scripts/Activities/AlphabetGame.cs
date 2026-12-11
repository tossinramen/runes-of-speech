using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LLG
{
    /// <summary>
    /// El abecedario (Abuela Rosa, or the lessons window): the very first lesson, the alphabet and how
    /// Spanish sounds. Two parts of 8 questions:
    ///  1. Las letras: Rosa says a letter's name ("jota") out loud and on screen; click that letter on the
    ///     27-letter board (with ñ). Each answer shows the letter with an example word.
    ///  2. Los sonidos: listen to a word and pick how it's written (perro / pero, gente / guente...), or
    ///     answer a question about a sound rule (the silent h, b = v, the tilde...). Each answer explains the rule.
    /// Score = right answers out of 16. Trains Spelling + Listening. Quest: El abecedario (12 of 16).
    /// </summary>
    public class AlphabetGame : GameWindow
    {
        const int PerPart = 8;

        // letter, its Spanish name, an example word, its English
        static readonly (string letter, string name, string word, string en)[] Letters =
        {
            ("A", "a", "el agua", "water"), ("B", "be", "el barco", "boat"), ("C", "ce", "la casa", "house"),
            ("D", "de", "el dedo", "finger"), ("E", "e", "la escuela", "school"), ("F", "efe", "el fuego", "fire"),
            ("G", "ge", "el gato", "cat"), ("H", "hache", "hola", "hello"), ("I", "i", "la isla", "island"),
            ("J", "jota", "el jamón", "ham"), ("K", "ka", "el kilo", "kilo"), ("L", "ele", "la luna", "moon"),
            ("M", "eme", "la mano", "hand"), ("N", "ene", "la nube", "cloud"), ("Ñ", "eñe", "el niño", "boy"),
            ("O", "o", "el oso", "bear"), ("P", "pe", "el pan", "bread"), ("Q", "cu", "el queso", "cheese"),
            ("R", "erre", "el ratón", "mouse"), ("S", "ese", "el sol", "sun"), ("T", "te", "el tren", "train"),
            ("U", "u", "la uva", "grape"), ("V", "uve", "la vaca", "cow"), ("W", "uve doble", "el kiwi", "kiwi"),
            ("X", "equis", "el taxi", "taxi"), ("Y", "ye", "yo", "I"), ("Z", "zeta", "el zapato", "shoe"),
        };

        class Sound
        {
            public string listen;           // the word that's spoken (null = a rule question, nothing spoken)
            public string qEs, qEn, tipEs, tipEn;
            public string[] options;        // options[0] is the right one (they're shuffled when shown)
        }

        static Sound L(string word, string[] options, string tipEs, string tipEn) =>
            new Sound { listen = word, qEs = "Escucha. ¿Qué palabra es?", qEn = "Listen. Which word is it?", options = options, tipEs = tipEs, tipEn = tipEn };
        static Sound R(string qEs, string qEn, string[] options, string tipEs, string tipEn) =>
            new Sound { qEs = qEs, qEn = qEn, options = options, tipEs = tipEs, tipEn = tipEn };

        static readonly Sound[] Sounds =
        {
            R("¿Qué letra no suena nunca?", "Which letter is never pronounced?", new[] { "H", "J", "R" },
                "La H es muda: «hola» suena «ola».", "H is silent: «hola» sounds like «ola»."),
            R("¿Qué letra tiene el español y el inglés no?", "Which letter does Spanish have that English doesn't?", new[] { "Ñ", "W", "K" },
                "La Ñ (eñe): niño, año, España. Suena como «ny» en «canyon».", "Ñ (eñe): niño, año, España. It sounds like «ny» in «canyon»."),
            L("perro", new[] { "perro", "pero", "puro" },
                "RR suena fuerte, vibrando: perro (dog). Una R entre vocales es suave: pero (but).", "RR is a strong rolled sound: perro (dog). One R between vowels is soft: pero (but)."),
            L("caro", new[] { "caro", "carro", "coro" },
                "Una R entre vocales es suave: caro (expensive). Carro (car) tiene la RR fuerte.", "One R between vowels is soft: caro (expensive). Carro (car) has the strong RR."),
            L("niño", new[] { "niño", "nino", "nido" },
                "Ñ suena como «ny» en «canyon»: niño (boy).", "Ñ sounds like «ny» in «canyon»: niño (boy)."),
            L("llave", new[] { "llave", "lave", "clave" },
                "LL suena como la Y de «yes»: llave (key).", "LL sounds like the Y in «yes»: llave (key)."),
            L("jamón", new[] { "jamón", "gamón", "amón" },
                "La J suena fuerte, desde la garganta, como una H inglesa muy fuerte: jamón.", "J is a strong sound from the throat, like a very strong English H: jamón."),
            L("gente", new[] { "gente", "guente", "quente" },
                "G antes de E o I suena como la J: gente (people), gigante.", "G before E or I sounds like J: gente (people), gigante."),
            L("guitarra", new[] { "guitarra", "gitarra", "kitarra" },
                "GU antes de E o I: la U no suena y la G es suave: guitarra.", "GU before E or I: the U is silent and the G is soft: guitarra."),
            L("queso", new[] { "queso", "cueso", "keso" },
                "QU antes de E o I suena como K y la U no suena: queso (cheese).", "QU before E or I sounds like K and the U is silent: queso (cheese)."),
            L("cine", new[] { "cine", "kine", "chine" },
                "C antes de E o I suena como «s» (América) o «th» (España): cine. Antes de A, O, U suena como K: casa.",
                "C before E or I sounds like «s» (Latin America) or «th» (Spain): cine. Before A, O, U it's a K: casa."),
            L("zapato", new[] { "zapato", "chapato", "japato" },
                "La Z suena como «s» (América) o «th» (España): zapato (shoe).", "Z sounds like «s» (Latin America) or «th» (Spain): zapato (shoe)."),
            L("chocolate", new[] { "chocolate", "socolate", "cocolate" },
                "CH suena como en inglés «church»: chocolate.", "CH sounds like English «church»: chocolate."),
            R("En español, la B y la V suenan...", "In Spanish, B and V sound...", new[] { "igual", "distinto", "solo suena la B" },
                "Igual: «vaca» (cow) y «baca» suenan igual.", "The same: «vaca» (cow) and «baca» sound the same."),
            R("Las vocales (a, e, i, o, u) suenan...", "The vowels (a, e, i, o, u) sound...", new[] { "siempre igual", "distinto en cada palabra", "mudas al final" },
                "Siempre igual: a (papá), e (mesa), i (sí), o (no), u (tú). ¡Mucho más fácil que en inglés!", "Always the same: a (papá), e (mesa), i (sí), o (no), u (tú). Much easier than English!"),
            R("La tilde (á, é, í, ó, ú) dice...", "The accent mark (á, é, í, ó, ú) tells you...", new[] { "dónde va la fuerza", "que la vocal es larga", "que la letra no suena" },
                "Dónde va la fuerza de la palabra: café (ca-FÉ), árbol (ÁR-bol).", "Where the stress goes: café (ca-FÉ), árbol (ÁR-bol)."),
            R("¿Cómo se llama la letra J?", "What is the letter J called?", new[] { "jota", "je", "jay" },
                "J = jota. Otras: G = ge, H = hache, Y = ye, Z = zeta.", "J = jota. Others: G = ge, H = hache, Y = ye, Z = zeta."),
        };

        LocalizedText info, instruction, tip;
        Text bigName;
        Button listen, next;
        readonly List<Button> letterButtons = new List<Button>();
        readonly Button[] options = new Button[3];
        readonly LocalizedText[] optionText = new LocalizedText[3];
        GameObject board, choices;

        readonly List<int> letterQuestions = new List<int>();
        readonly List<Sound> soundQuestions = new List<Sound>();
        string[] shownOptions = new string[3];
        int part, index, right;
        bool answered;
        string speakNow;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -6), new Vector2(600, 330), "El abecedario", "The Alphabet");
            info = UIFactory.LLabel("Info", W, new Vector2(0, 116), new Vector2(540, 16), "", "", UIFactory.Faded, TextAnchor.MiddleCenter, 12).GetComponent<LocalizedText>();
            instruction = UIFactory.LLabel("Instr", W, new Vector2(0, 94), new Vector2(520, 22), "", "", UIFactory.Purple).GetComponent<LocalizedText>();
            bigName = UIFactory.Label("Name", W, new Vector2(0, 64), new Vector2(300, 32), "", UIFactory.Ink, TextAnchor.MiddleCenter, 26, true);
            listen = UIFactory.ListenButton(W, new Vector2(170, 64), () => speakNow, "es", 28);

            // part 1: the letter board (9 x 3)
            board = UIFactory.Rect("Board", W, new Vector2(0, -6), new Vector2(530, 110)).gameObject;
            for (int i = 0; i < Letters.Length; i++)
            {
                int k = i;
                var b = UIFactory.Btn("Letter", board.transform, new Vector2(-232 + (i % 9) * 58, 38 - (i / 9) * 38), new Vector2(52, 32), Letters[i].letter, UIFactory.Teal, () => PickLetter(k));
                letterButtons.Add(b);
            }

            // part 2: three options
            choices = UIFactory.Rect("Choices", W, new Vector2(0, 8), new Vector2(530, 40)).gameObject;
            for (int i = 0; i < 3; i++)
            {
                int k = i;
                options[i] = UIFactory.Btn("Option", choices.transform, new Vector2(-170 + i * 170, 0), new Vector2(156, 34), "", UIFactory.Teal, () => PickOption(k));
                var label = UIFactory.LLabel("Text", options[i].transform, new Vector2(0, 1), new Vector2(148, 30), "", "", Color.white);
                UIFactory.Outline(label);
                optionText[i] = label.GetComponent<LocalizedText>();
            }

            tip = UIFactory.LLabel("Tip", W, new Vector2(0, -88), new Vector2(520, 40), "", "", UIFactory.Ink, TextAnchor.MiddleCenter, 13).GetComponent<LocalizedText>();
            next = UIFactory.LBtn("Next", W, new Vector2(0, -130), new Vector2(140, 24), "Siguiente", "Next", UIFactory.Green, Next);
            UIFactory.LBtn("Leave", W, new Vector2(214, -130), new Vector2(110, 22), "Salir", "Leave", UIFactory.Red, Close);
        }

        public void Begin()
        {
            // part 1: eight letters, always with ñ and one of the tricky ones (h, j, g, ll-sound y)
            letterQuestions.Clear();
            letterQuestions.Add(14);                                          // Ñ
            letterQuestions.Add(new[] { 7, 9, 6, 25 }[Random.Range(0, 4)]);   // H, J, G or Y
            var rest = new List<int>();
            for (int i = 0; i < Letters.Length; i++) if (!letterQuestions.Contains(i)) rest.Add(i);
            Pick.Shuffle(rest);
            letterQuestions.AddRange(rest.GetRange(0, PerPart - 2));
            Pick.Shuffle(letterQuestions);

            // part 2: the two key rules (silent h, ñ) and six more
            soundQuestions.Clear();
            var pool = new List<Sound>(Sounds);
            soundQuestions.Add(pool[0]);
            soundQuestions.Add(pool[1]);
            pool.RemoveRange(0, 2);
            Pick.Shuffle(pool);
            soundQuestions.AddRange(pool.GetRange(0, PerPart - 2));
            Pick.Shuffle(soundQuestions);

            part = 1;
            index = 0;
            right = 0;
            OpenWindow();
            Show();
        }

        void Show()
        {
            answered = false;
            tip.Set("", "");
            next.gameObject.SetActive(false);
            board.SetActive(part == 1);
            choices.SetActive(part == 2);
            string partEs = part == 1 ? "Parte 1 de 2 · Las letras" : "Parte 2 de 2 · Los sonidos";
            string partEn = part == 1 ? "Part 1 of 2 · The letters" : "Part 2 of 2 · The sounds";
            info.Set(partEs + "   ·   Pregunta " + (index + 1) + " / " + PerPart + "   ·   Bien " + right,
                partEn + "   ·   Question " + (index + 1) + " / " + PerPart + "   ·   Right " + right);

            if (part == 1)
            {
                var l = Letters[letterQuestions[index]];
                instruction.Set("Escucha el nombre de la letra y haz clic en ella.", "Listen to the letter's name and click that letter.");
                bigName.text = "«" + l.name + "»";
                speakNow = l.name;
                foreach (var b in letterButtons) { b.interactable = true; b.GetComponent<Image>().color = UIFactory.Teal; }
            }
            else
            {
                var s = soundQuestions[index];
                instruction.Set(s.qEs, s.qEn);
                bigName.text = s.listen != null ? "♪" : "";
                speakNow = s.listen;
                shownOptions = (string[])s.options.Clone();
                Pick.Shuffle(shownOptions);
                for (int i = 0; i < 3; i++)
                {
                    options[i].interactable = true;
                    options[i].GetComponent<Image>().color = UIFactory.Teal;
                    optionText[i].Set(shownOptions[i], shownOptions[i]);
                }
            }
            listen.gameObject.SetActive(!string.IsNullOrEmpty(speakNow));
            if (!string.IsNullOrEmpty(speakNow)) Speech.Play(speakNow, "es");
            translate.Set(translate.English);
        }

        void PickLetter(int i)
        {
            if (answered) return;
            answered = true;
            int want = letterQuestions[index];
            bool ok = i == want;
            if (ok) right++;
            foreach (var b in letterButtons) b.interactable = false;
            letterButtons[want].GetComponent<Image>().color = UIFactory.Green;
            if (!ok) letterButtons[i].GetComponent<Image>().color = UIFactory.Red;
            var l = Letters[want];
            tip.Set((ok ? "¡Muy bien! " : "¡Casi! ") + l.letter + " se llama «" + l.name + "», como en «" + l.word + "».",
                (ok ? "Well done! " : "Almost! ") + l.letter + " is called «" + l.name + "», as in «" + l.word + "» (" + l.en + ").");
            Speech.Play(l.word, "es");
            next.gameObject.SetActive(true);
        }

        void PickOption(int i)
        {
            if (answered) return;
            answered = true;
            var s = soundQuestions[index];
            bool ok = shownOptions[i] == s.options[0];
            if (ok) right++;
            for (int k = 0; k < 3; k++)
            {
                options[k].interactable = false;
                if (shownOptions[k] == s.options[0]) options[k].GetComponent<Image>().color = UIFactory.Green;
                else if (k == i) options[k].GetComponent<Image>().color = UIFactory.Red;
            }
            tip.Set((ok ? "¡Muy bien! " : "¡Casi! ") + s.tipEs, (ok ? "Well done! " : "Almost! ") + s.tipEn);
            next.gameObject.SetActive(true);
        }

        void Next()
        {
            if (!answered) return;
            index++;
            if (index >= PerPart && part == 1) { part = 2; index = 0; }
            if (index >= PerPart) { Finish(); return; }
            Show();
        }

        void Finish()
        {
            board.SetActive(false);
            choices.SetActive(false);
            next.gameObject.SetActive(false);
            listen.gameObject.SetActive(false);
            bigName.text = right + " / " + PerPart * 2;
            int reward = right * 2;
            instruction.Set(right >= 12 ? "¡Ya conoces el abecedario!" : "¡Sigue practicando!", right >= 12 ? "You know the alphabet now!" : "Keep practising!");
            info.Set("Aciertos: " + right + " / " + PerPart * 2, "Correct: " + right + " / " + PerPart * 2);
            tip.Set("+" + reward + " " + GameConfig.GoldName + "   ·   Ortografía y Comprensión suben.", "+" + reward + " " + GameConfig.GoldName + "   ·   Spelling and Listening go up.");
            if (right > 0)
            {
                GameState.Reward(reward, Mathf.Max(1, reward / 3));
                GameState.AddXp(SkillType.Spelling, Lessons.Xp(right * 3));
                GameState.AddXp(SkillType.Listening, Lessons.Xp(right * 2));
            }
            Quests.Score("alphabet", right);
            GameState.Save();
        }

        protected override void Update()
        {
            base.Update();
            if (Open && answered && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))) Next();
        }
    }
}

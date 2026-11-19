using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace LLG
{
    static class Pick
    {
        public static void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (list[i], list[j]) = (list[j], list[i]); }
        }
        public static readonly Color Good = new Color32(40, 140, 60, 255);
    }

    // ===================================================================================== the detective
    /// <summary>
    /// El detective (Inspectora Pista, in the town hall): choose a suspect and a question word (¿Dónde?
    /// ¿Cuándo? ¿Con quién? ¿Qué viste?). Their answers, in the past tense, go into your notebook. Pick the two
    /// notes that cannot both be true to accuse the liar. Three cases; case 3 turns on pretérito vs imperfecto.
    /// Trains question words and past tenses. XP: Reading + Grammar.
    /// </summary>
    public class DetectiveGame : GameWindow
    {
        class Suspect { public string name; public string[] answers; }      // one answer per question word
        class Case { public string es, en, intro, solved; public Suspect[] suspects; public int liar; public (int s, int q) a, b; }

        static readonly string[] Questions = { "¿Dónde estabas?", "¿Cuándo?", "¿Con quién?", "¿Qué viste?" };
        static readonly string[] QuestionsEn = { "Where were you?", "When?", "With whom?", "What did you see?" };

        static readonly Case[] Cases =
        {
            new Case { es = "El caso del queso robado", en = "The Case of the Stolen Cheese",
                intro = "Ayer por la tarde alguien robó un queso enorme de la tienda. Tres personas pasaron por la plaza.",
                suspects = new[] {
                    new Suspect { name = "Pepe", answers = new[] { "Estuve en el molino toda la tarde.", "Llegué al molino a las tres.", "Estuve con Rosa.", "Comí pan. ¡Pan, no queso!" } },
                    new Suspect { name = "Doña Lola", answers = new[] { "Yo estaba en la taberna.", "Abrí la taberna a las cuatro.", "Estaba sola.", "Vi a Don Ernesto al lado de la tienda a las cinco." } },
                    new Suspect { name = "Don Ernesto", answers = new[] { "Fui a la mina a las dos y no salí hasta la noche.", "Salí de la mina a las nueve.", "Trabajé solo.", "No vi nada. Además, no me gusta el queso." } } },
                liar = 2, a = (1, 3), b = (2, 0),
                solved = "¡Don Ernesto salió de la mina! Tenía el queso en la mochila..." },
            new Case { es = "El caso del gallo mudo", en = "The Case of the Silent Rooster",
                intro = "Esta mañana el gallo no cantó y medio pueblo se despertó tarde. ¿Quién lo escondió?",
                suspects = new[] {
                    new Suspect { name = "Luna", answers = new[] { "Estaba en mi casa, durmiendo.", "Me desperté a las nueve. ¡Muy tarde!", "Con mi madre.", "No oí al gallo. Esta mañana no cantó." } },
                    new Suspect { name = "Carmen", answers = new[] { "Estuve en la panadería toda la noche.", "Empecé a hornear a las cinco.", "Estaba sola con el horno.", "Oí al gallo a las seis, como siempre." } },
                    new Suspect { name = "Pepe", answers = new[] { "Fui al campo muy temprano.", "Llegué al campo a las seis.", "Con las gallinas.", "El gallo no estaba en el gallinero." } } },
                liar = 1, a = (0, 3), b = (1, 3),
                solved = "¡Carmen escondió el gallo en la panadería para hornear en silencio!" },
            new Case { es = "El caso de la campana", en = "The Case of the Bell",
                intro = "Anoche la campana de la torre no sonó a las doce. Alguien se llevó el badajo.",
                suspects = new[] {
                    new Suspect { name = "Maese Segundo", answers = new[] { "Estaba en la torre, como todas las noches.", "Siempre subía a las doce, pero anoche me dormí.", "Nadie estaba conmigo.", "Cuando desperté, el badajo ya no estaba." } },
                    new Suspect { name = "Paquita", answers = new[] { "Jugaba a los dados en la taberna.", "Jugué hasta la medianoche.", "Jugaba con Don Naipe.", "Don Naipe salió de la taberna a las once y volvió a las doce y media." } },
                    new Suspect { name = "Don Naipe", answers = new[] { "Estuve en la taberna toda la noche. Nunca salí.", "Llegué a las nueve.", "Jugaba con Paquita.", "Oí la campana a las doce, seguro." } } },
                liar = 2, a = (1, 3), b = (2, 0),
                solved = "¡Don Naipe salió una hora! El badajo estaba debajo de su mesa de cartas." },
        };

        Text title, said, feedback, info;
        Transform suspects, questions, notebook;
        Case current;
        int caseIndex, suspect = -1, wrong;
        readonly List<(int s, int q)> notes = new List<(int, int)>();
        readonly List<int> picked = new List<int>();
        bool solved;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -4), new Vector2(620, 340), "El detective", "The Detective");
            title = UIFactory.Label("Case", W, new Vector2(0, 124), new Vector2(580, 20), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            info = UIFactory.Label("Intro", W, new Vector2(0, 100), new Vector2(580, 30), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            suspects = UIFactory.Rect("Suspects", W, new Vector2(-200, 50), Vector2.zero);
            questions = UIFactory.Rect("Questions", W, new Vector2(-200, -30), Vector2.zero);
            said = UIFactory.Label("Said", W, new Vector2(-200, -100), new Vector2(200, 50), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.Box("NoteBack", W, new Vector2(100, -14), new Vector2(390, 210), new Color32(250, 244, 220, 255));
            UIFactory.LLabel("NoteTitle", W, new Vector2(100, 82), new Vector2(380, 16), "Cuaderno: elige dos notas que no pueden ser verdad a la vez",
                "Notebook: pick two notes that can't both be true", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            notebook = UIFactory.Rect("Notes", W, new Vector2(100, 0), Vector2.zero);
            feedback = UIFactory.Label("Feedback", W, new Vector2(100, -134), new Vector2(380, 20), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(-200, -142), new Vector2(120, 20), "Salir", "Leave", UIFactory.Red, Close);
        }

        /// <summary>The next unsolved case (or case 1 again once all are solved).</summary>
        public void Begin()
        {
            caseIndex = 0;
            while (caseIndex < Cases.Length && GameState.Data.casesSolved.Contains(caseIndex + 1)) caseIndex++;
            if (caseIndex >= Cases.Length) caseIndex = Random.Range(0, Cases.Length);
            current = Cases[caseIndex];
            notes.Clear(); picked.Clear();
            suspect = -1; wrong = 0; solved = false;
            OpenWindow();
            title.text = "Caso " + (caseIndex + 1) + ": " + current.es;
            info.text = current.intro;
            said.text = "";
            feedback.text = "";
            foreach (Transform c in suspects) Destroy(c.gameObject);
            for (int i = 0; i < current.suspects.Length; i++)
            {
                int s = i;
                UIFactory.Btn("Suspect", suspects, new Vector2(0, 26 - i * 26), new Vector2(170, 22), current.suspects[i].name, UIFactory.Teal, () => ChooseSuspect(s));
            }
            foreach (Transform c in questions) Destroy(c.gameObject);
            Rebuild();
        }

        void ChooseSuspect(int s)
        {
            suspect = s;
            said.text = "Interrogas a " + current.suspects[s].name + ".";
            foreach (Transform c in questions) Destroy(c.gameObject);
            for (int i = 0; i < Questions.Length; i++)
            {
                int q = i;
                UIFactory.Btn("Q", questions, new Vector2(-46 + (i % 2) * 92, 12 - (i / 2) * 26), new Vector2(88, 22), Questions[i], UIFactory.Blue, () => Ask(q));
            }
        }

        void Ask(int q)
        {
            if (solved || suspect < 0) return;
            said.text = current.suspects[suspect].name + ": «" + current.suspects[suspect].answers[q] + "»";
            Speech.Play(current.suspects[suspect].answers[q], "es");
            if (!notes.Contains((suspect, q))) { notes.Add((suspect, q)); Rebuild(); }
        }

        void Rebuild()
        {
            foreach (Transform c in notebook) Destroy(c.gameObject);
            for (int i = 0; i < notes.Count && i < 12; i++)
            {
                int n = i;
                var (s, q) = notes[i];
                var b = UIFactory.Btn("Note", notebook, new Vector2(0, 66 - i * 16), new Vector2(376, 15), "", picked.Contains(i) ? UIFactory.Gold : new Color32(246, 236, 214, 255), () => PickNote(n));
                UIFactory.Label("T", b.transform, Vector2.zero, new Vector2(370, 14), current.suspects[s].name + ": " + current.suspects[s].answers[q], UIFactory.Ink, TextAnchor.MiddleLeft, 12);
            }
        }

        void PickNote(int n)
        {
            if (solved) return;
            if (picked.Contains(n)) picked.Remove(n); else picked.Add(n);
            if (picked.Count == 2)
            {
                var x = notes[picked[0]]; var y = notes[picked[1]];
                bool right = (x == current.a && y == current.b) || (x == current.b && y == current.a);
                picked.Clear();
                if (right) { Solve(); return; }
                wrong++;
                feedback.color = UIFactory.Red;
                feedback.text = "Esas dos notas pueden ser verdad a la vez. Sigue preguntando.";
            }
            Rebuild();
        }

        void Solve()
        {
            solved = true;
            Rebuild();
            feedback.color = Pick.Good;
            feedback.text = "¡Caso resuelto!";
            said.text = current.solved;
            bool first = !GameState.Data.casesSolved.Contains(caseIndex + 1);
            if (first) GameState.Data.casesSolved.Add(caseIndex + 1);
            GameState.Reward(first ? 60 : 15, first ? 5 : 1);
            GameState.AddXp(SkillType.Reading, Lessons.Xp(first ? 40 : 10));
            GameState.AddXp(SkillType.Grammar, Lessons.Xp(first ? 25 : 6));
            if (caseIndex == 1 && first) GameState.AddItem("hat_detective");
            Quests.Count("case", (caseIndex + 1).ToString());
            Quests.Score("detective", 3 - Mathf.Min(3, wrong));
            GameState.Save();
        }
    }

    // ===================================================================================== the library
    /// <summary>
    /// La biblioteca (Doña Flora): read a short tale of the valley (in the imperfecto and pretérito), then
    /// put its sentences back in order and answer one question about it. Trains reading, past tenses and
    /// connectors. Each new tale gives a book's worth of Intelligence every third tale. XP: Reading.
    /// </summary>
    public class LibraryGame : GameWindow
    {
        class Tale { public string es, en; public int level; public string[] lines; public string question; public string[] options; public int answer; }

        static readonly Tale[] Tales =
        {
            new Tale { es = "El molino", en = "The Windmill", level = 1, lines = new[] {
                    "Hace muchos años, el pueblo no tenía molino.", "La gente llevaba el trigo a la ciudad.", "El viaje era largo y difícil.",
                    "Un día, un carpintero llegó al pueblo.", "Construyó el molino en la colina.", "Desde entonces, todos comen pan del pueblo." },
                question = "¿Dónde construyó el molino?", options = new[] { "En la colina", "En la ciudad", "En el río" }, answer = 0 },
            new Tale { es = "El perro de la plaza", en = "The Dog of the Plaza", level = 1, lines = new[] {
                    "Había un perro que vivía en la plaza.", "Cada mañana, esperaba a los niños.", "Los niños le daban pan y agua.",
                    "Una noche, el perro ladró mucho.", "¡Había un incendio en la panadería!", "Gracias al perro, nadie se hizo daño." },
                question = "¿Por qué ladró el perro?", options = new[] { "Porque tenía hambre", "Porque había un incendio", "Porque estaba solo" }, answer = 1 },
            new Tale { es = "Las runas", en = "The Runes", level = 2, lines = new[] {
                    "Antes, todos los habitantes del valle hablaban con las runas.", "Las palabras tenían poder y la magia era fácil.",
                    "Pero un escribano quería todas las palabras para él.", "Una noche robó el gran libro de las runas.",
                    "Al día siguiente, la gente se despertó sin palabras.", "Desde entonces, hay que aprender las palabras otra vez." },
                question = "¿Qué robó el escribano?", options = new[] { "El gran libro", "La campana", "Un queso" }, answer = 0 },
            new Tale { es = "La pescadora", en = "The Fisherwoman", level = 2, lines = new[] {
                    "Marina pescaba en el lago todos los días.", "Normalmente pescaba peces pequeños.", "Pero un día sintió algo muy pesado.",
                    "Tiró de la caña durante una hora.", "Por fin sacó un pez dorado enorme.", "Lo devolvió al agua porque era el rey del lago." },
                question = "¿Por qué devolvió el pez?", options = new[] { "Porque era pequeño", "Porque era el rey del lago", "Porque no tenía hambre" }, answer = 1 },
            new Tale { es = "El caballero sin nombre", en = "The Nameless Knight", level = 3, lines = new[] {
                    "Cuando era joven, el caballero protegía el valle.", "Tenía una espada brillante y un caballo blanco.",
                    "Una tarde, mientras cruzaba el bosque, encontró al escribano.", "El escribano le quitó su nombre con una sola palabra.",
                    "Desde ese día, el caballero vive en el castillo sin recordar quién es.", "Dicen que solo una palabra amable puede devolverle su nombre." },
                question = "¿Qué hacía el caballero cuando encontró al escribano?", options = new[] { "Dormía en el castillo", "Cruzaba el bosque", "Pescaba en el lago" }, answer = 1 },
            new Tale { es = "La fiesta de la cosecha", en = "The Harvest Festival", level = 3, lines = new[] {
                    "Todos los otoños, el pueblo celebraba la cosecha.", "Las familias preparaban comida durante días.",
                    "Por la noche, la música sonaba en la plaza y todos bailaban.", "Un año, llovió tanto que no pudieron celebrar la fiesta.",
                    "Entonces, el alcalde abrió el ayuntamiento para todos.", "Fue la mejor fiesta que el pueblo recuerda." },
                question = "¿Dónde celebraron la fiesta el año de la lluvia?", options = new[] { "En la plaza", "En el ayuntamiento", "En la taberna" }, answer = 1 },
        };

        Text title, body, feedback, info;
        Transform choices, order;
        Tale tale;
        int index, step, mistakes;
        readonly List<int> shuffled = new List<int>();
        readonly List<int> placed = new List<int>();
        int stage;      // 0 reading, 1 ordering, 2 question, 3 done

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -4), new Vector2(600, 340), "La biblioteca", "The Library");
            title = UIFactory.Label("Title", W, new Vector2(0, 124), new Vector2(560, 20), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            info = UIFactory.Label("Info", W, new Vector2(0, 106), new Vector2(560, 14), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            body = UIFactory.Label("Body", W, new Vector2(0, 30), new Vector2(540, 150), "", UIFactory.Ink, TextAnchor.UpperLeft, 16);
            body.supportRichText = true;
            choices = UIFactory.Rect("Choices", W, new Vector2(0, -70), Vector2.zero);
            order = UIFactory.Rect("Order", W, Vector2.zero, Vector2.zero);
            feedback = UIFactory.Label("Feedback", W, new Vector2(0, -122), new Vector2(560, 18), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(230, -144), new Vector2(100, 20), "Salir", "Leave", UIFactory.Red, Close);
            UIFactory.ListenButton(W, new Vector2(270, 124), () => tale == null ? "" : string.Join(" ", tale.lines), "es");
        }

        public void Begin()
        {
            var options = Enumerable.Range(0, Tales.Length).Where(i => Tales[i].level <= Mathf.Max(1, (Lessons.Level + 1) / 2 + 1)).ToList();
            var unread = options.Where(i => !GameState.Data.talesRead.Contains(i)).ToList();
            index = unread.Count > 0 ? unread[0] : options[Random.Range(0, options.Count)];
            tale = Tales[index];
            OpenWindow();
            stage = 0; mistakes = 0;
            title.text = tale.es;
            info.text = "Lee el cuento con calma. Después tendrás que ordenarlo.";
            body.text = string.Join(" ", tale.lines);
            feedback.text = "";
            Clear();
            UIFactory.LBtn("Done", choices, Vector2.zero, new Vector2(180, 24), "Ya lo he leído", "I've read it", UIFactory.Green, StartOrdering);
        }

        void Clear()
        {
            foreach (Transform c in choices) Destroy(c.gameObject);
            foreach (Transform c in order) Destroy(c.gameObject);
        }

        void StartOrdering()
        {
            stage = 1;
            shuffled.Clear(); placed.Clear();
            for (int i = 0; i < tale.lines.Length; i++) shuffled.Add(i);
            Pick.Shuffle(shuffled);
            info.text = "Haz clic en las frases en el orden del cuento.";
            ShowOrdering();
        }

        void ShowOrdering()
        {
            Clear();
            var lines = placed.Select((p, i) => (i + 1) + ". " + tale.lines[p]);
            body.text = "<color=#3c8c3c>" + string.Join("\n", lines) + "</color>";
            int row = 0;
            for (int i = 0; i < shuffled.Count; i++)
            {
                int line = shuffled[i];
                if (placed.Contains(line)) continue;
                var b = UIFactory.Btn("Line", order, new Vector2(0, -40 - row++ * 15), new Vector2(540, 14), "", new Color32(246, 236, 214, 255), () => Place(line));
                UIFactory.Label("T", b.transform, Vector2.zero, new Vector2(534, 15), tale.lines[line], UIFactory.Ink, TextAnchor.MiddleLeft, 12);
            }
        }

        void Place(int line)
        {
            if (stage != 1) return;
            if (line != placed.Count)
            {
                mistakes++;
                feedback.color = UIFactory.Red;
                feedback.text = "Esa frase no va ahora.";
                return;
            }
            feedback.text = "";
            placed.Add(line);
            if (placed.Count < tale.lines.Length) { ShowOrdering(); return; }
            stage = 2;
            Clear();
            body.text = string.Join(" ", tale.lines) + "\n\n<b>" + tale.question + "</b>";
            info.text = "Una pregunta:";
            for (int i = 0; i < tale.options.Length; i++)
            {
                int o = i;
                UIFactory.Btn("Opt", choices, new Vector2(-180 + i * 180, 0), new Vector2(172, 24), tale.options[i], UIFactory.Teal, () => Answer(o));
            }
        }

        void Answer(int o)
        {
            if (stage != 2) return;
            stage = 3;
            Clear();
            bool ok = o == tale.answer;
            if (!ok) mistakes++;
            feedback.color = ok ? Pick.Good : UIFactory.Red;
            feedback.text = ok ? "¡Correcto!" : "No: " + tale.options[tale.answer] + ".";
            bool first = !GameState.Data.talesRead.Contains(index);
            if (first)
            {
                GameState.Data.talesRead.Add(index);
                if (GameState.Data.talesRead.Count % 3 == 0)
                {
                    GameState.Data.stats.intelligence++;
                    GameState.Data.stats.maxMana++;
                    GameState.Say("Has leído " + GameState.Data.talesRead.Count + " cuentos. ¡Inteligencia +1!");
                }
            }
            info.text = "Cuentos leídos: " + GameState.Data.talesRead.Count + "/" + Tales.Length + "   ·   errores: " + mistakes;
            GameState.Reward(first ? 20 : 6, first ? 3 : 1);
            GameState.AddXp(SkillType.Reading, Lessons.Xp(Mathf.Max(5, 30 - mistakes * 4)));
            Quests.Count("tale");
            Quests.Score("library", Mathf.Max(0, 6 - mistakes));
            GameState.Save();
        }
    }

    // ===================================================================================== word of the day
    /// <summary>
    /// La palabra del día (the desk in the town hall): guess the five-letter Spanish word in six tries. Green =
    /// right letter, right place; yellow = in the word, elsewhere; grey = not in it. Type on the keyboard or
    /// click the letters. Once a (real) day for the reward and the streak; practice words after that.
    /// Trains spelling. XP: Spelling.
    /// </summary>
    public class WordleGame : GameWindow
    {
        const string Keys = "QWERTYUIOPASDFGHJKLÑZXCVBNM";
        Text[,] cells = new Text[6, 5];
        Image[,] backs = new Image[6, 5];
        readonly Dictionary<char, Image> keys = new Dictionary<char, Image>();
        Text info, feedback;
        string answer, hint, typed = "";
        int row;
        bool done, practice;

        static string Today => DateTime.Today.ToString("yyyy-MM-dd");

        static string Plain(string s)
        {
            // strips the article and accents (but keeps ñ) and uppercases
            int space = s.IndexOf(' ');
            if (space > 0 && space <= 3) s = s.Substring(space + 1);
            return s.ToUpperInvariant().Replace('Á', 'A').Replace('É', 'E').Replace('Í', 'I').Replace('Ó', 'O').Replace('Ú', 'U').Replace('Ü', 'U');
        }

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -4), new Vector2(420, 350), "La palabra del día", "Word of the Day");
            info = UIFactory.Label("Info", W, new Vector2(0, 132), new Vector2(380, 14), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            for (int r = 0; r < 6; r++)
                for (int c = 0; c < 5; c++)
                {
                    backs[r, c] = UIFactory.Box("Cell", W, new Vector2(-64 + c * 32, 106 - r * 32), new Vector2(29, 29), new Color32(246, 236, 214, 255));
                    cells[r, c] = UIFactory.Label("L", backs[r, c].transform, Vector2.zero, new Vector2(28, 28), "", UIFactory.Ink, TextAnchor.MiddleCenter, 24, true);
                }
            for (int i = 0; i < Keys.Length; i++)
            {
                char k = Keys[i];
                int rowIndex = i < 10 ? 0 : i < 20 ? 1 : 2;
                int col = i < 10 ? i : i < 20 ? i - 10 : i - 20;
                float x = -171 + col * 38 + (rowIndex == 2 ? 38 : 0);
                var b = UIFactory.Btn("Key", W, new Vector2(x, -96 - rowIndex * 24), new Vector2(34, 21), k.ToString(), new Color32(200, 190, 176, 255), () => Type(k));
                keys[k] = b.GetComponent<Image>();
            }
            UIFactory.Btn("Back", W, new Vector2(-171, -144), new Vector2(34, 21), "←", UIFactory.Red, () => { if (typed.Length > 0) { typed = typed.Substring(0, typed.Length - 1); Draw(); } });
            UIFactory.LBtn("Enter", W, new Vector2(171, -144), new Vector2(60, 21), "OK", "OK", UIFactory.Green, Submit);
            feedback = UIFactory.Label("Feedback", W, new Vector2(150, 60), new Vector2(100, 120), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(-150, 60), new Vector2(80, 20), "Salir", "Leave", UIFactory.Red, Close);
        }

        public void Begin()
        {
            practice = GameState.Data.wordDate == Today;
            var words = GameState.Pack.words.Where(w => w.tier <= Mathf.Max(2, Lessons.Level))
                .Select(w => (plain: Plain(w.word), w)).Where(p => p.plain.Length == 5 && p.plain.All(ch => Keys.IndexOf(ch) >= 0)).ToList();
            if (words.Count == 0) { answer = "PERRO"; hint = "dog"; }
            else
            {
                // the same word for everyone on the same day; a random one when practising
                int seed = practice ? Random.Range(0, 100000) : DateTime.Today.DayOfYear + DateTime.Today.Year * 7;
                var pick = words[Mathf.Abs(seed) % words.Count];
                answer = pick.plain;
                hint = pick.w.english;
            }
            row = 0; typed = ""; done = false;
            OpenWindow();
            for (int r = 0; r < 6; r++) for (int c = 0; c < 5; c++) { cells[r, c].text = ""; backs[r, c].color = new Color32(246, 236, 214, 255); }
            foreach (var k in keys.Values) k.color = new Color32(200, 190, 176, 255);
            info.text = (practice ? "Práctica (ya hiciste la de hoy)" : "Racha: " + GameState.Data.wordStreak + " días") + "   ·   seis intentos";
            feedback.color = UIFactory.Ink;
            feedback.text = "Escribe una palabra de 5 letras.";
        }

        void Type(char k)
        {
            if (done || typed.Length >= 5) return;
            typed += k;
            Draw();
        }

        void Draw()
        {
            for (int c = 0; c < 5; c++) cells[row, c].text = c < typed.Length ? typed[c].ToString() : "";
        }

        void Submit()
        {
            if (done) return;
            if (typed.Length < 5) { feedback.text = "Faltan letras."; return; }
            var green = new Color32(90, 170, 90, 255); var yellow = new Color32(230, 190, 60, 255); var grey = new Color32(140, 130, 130, 255);
            var left = answer.ToCharArray().ToList();
            var result = new Color32[5];
            for (int c = 0; c < 5; c++) if (typed[c] == answer[c]) { result[c] = green; left.Remove(typed[c]); }
            for (int c = 0; c < 5; c++)
            {
                if (typed[c] == answer[c]) continue;
                if (left.Contains(typed[c])) { result[c] = yellow; left.Remove(typed[c]); } else result[c] = grey;
            }
            for (int c = 0; c < 5; c++)
            {
                backs[row, c].color = result[c];
                cells[row, c].color = Color.white;
                var key = keys[typed[c]];
                if (!key.color.Equals((Color)green)) key.color = result[c].Equals(grey) && key.color != (Color)yellow ? grey : result[c];
            }
            bool win = typed == answer;
            row++;
            typed = "";
            if (win || row >= 6) Finish(win);
        }

        void Finish(bool win)
        {
            done = true;
            feedback.color = win ? Pick.Good : UIFactory.Red;
            feedback.text = (win ? "¡Bravo! " : "Era: ") + answer + "\n(" + hint + ")";
            Speech.Play(answer.ToLowerInvariant(), "es");
            if (!practice)
            {
                string yesterday = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");
                GameState.Data.wordStreak = win ? (GameState.Data.wordDate == yesterday ? GameState.Data.wordStreak + 1 : 1) : 0;
                GameState.Data.wordDate = Today;
                if (win) GameState.Reward(10, 3 + Mathf.Min(10, GameState.Data.wordStreak) * 2);
                info.text = "Racha: " + GameState.Data.wordStreak + " días";
            }
            GameState.AddXp(SkillType.Spelling, Lessons.Xp(win ? 10 + (6 - row) * 5 : 4));
            if (win) Quests.Count("wordle");
            Quests.Score("wordle", win ? 7 - row : 0);
            GameState.Save();
        }

        protected override void Update()
        {
            base.Update();
            if (!Open || done) return;
            foreach (char ch in Input.inputString)
            {
                if (ch == '\b') { if (typed.Length > 0) { typed = typed.Substring(0, typed.Length - 1); Draw(); } }
                else if (ch == '\n' || ch == '\r') Submit();
                else
                {
                    char u = Plain(ch.ToString())[0];
                    if (Keys.IndexOf(u) >= 0) Type(u);
                }
            }
        }
    }

    // ===================================================================================== Luna's day
    /// <summary>
    /// El día de Luna (the calendar in Luna's house): Luna's mother describes Luna's day with times ("Luna se
    /// levanta a las siete y media..."). Put each routine card on the right hour of the day strip.
    /// Trains reflexive verbs, routine and telling the time. XP: Grammar + Reading.
    /// </summary>
    public class LunaDayGame : GameWindow
    {
        static readonly (string card, string en, string third)[] Routine =
        {
            ("Me levanto", "I get up", "se levanta"), ("Me ducho", "I shower", "se ducha"), ("Me visto", "I get dressed", "se viste"),
            ("Desayuno", "I have breakfast", "desayuna"), ("Voy a la escuela", "I go to school", "va a la escuela"), ("Como", "I have lunch", "come"),
            ("Juego con el perro", "I play with the dog", "juega con el perro"), ("Hago los deberes", "I do homework", "hace los deberes"),
            ("Ceno", "I have dinner", "cena"), ("Me lavo los dientes", "I brush my teeth", "se lava los dientes"), ("Leo un libro", "I read a book", "lee un libro"),
            ("Me acuesto", "I go to bed", "se acuesta"),
        };
        // the hour each routine step usually happens around, so the day makes sense
        static readonly int[] Around = { 7, 7, 8, 8, 9, 14, 17, 18, 21, 21, 22, 22 };

        Text text, feedback, info;
        Transform cards, strip;
        readonly List<(int routine, int hour)> day = new List<(int, int)>();
        readonly Dictionary<int, int> placed = new Dictionary<int, int>();   // slot index -> routine
        int held = -1, mistakes;
        bool done;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -4), new Vector2(620, 330), "El día de Luna", "Luna's Day");
            info = UIFactory.Label("Info", W, new Vector2(0, 122), new Vector2(580, 14), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            text = UIFactory.Label("Text", W, new Vector2(0, 80), new Vector2(580, 70), "", UIFactory.Ink, TextAnchor.UpperLeft, 12);
            strip = UIFactory.Rect("Strip", W, new Vector2(0, 6), Vector2.zero);
            cards = UIFactory.Rect("Cards", W, new Vector2(0, -70), Vector2.zero);
            feedback = UIFactory.Label("Feedback", W, new Vector2(0, -122), new Vector2(580, 16), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(250, -144), new Vector2(90, 20), "Salir", "Leave", UIFactory.Red, Close);
        }

        public void Begin()
        {
            OpenWindow();
            day.Clear(); placed.Clear(); held = -1; mistakes = 0; done = false;
            // six steps of the routine, in order, at believable times (whole or half hours)
            var steps = Enumerable.Range(0, Routine.Length).ToList();
            Pick.Shuffle(steps);
            steps = steps.Take(6).OrderBy(i => i).ToList();
            int last = 6;
            foreach (int s in steps)
            {
                int hour = Mathf.Max(last + 1, Around[s] + Random.Range(0, 2));
                last = hour;
                day.Add((s, hour));
            }
            // keep every hour inside the day (≤ 23) and still in order
            for (int i = day.Count - 1; i >= 0; i--)
            {
                int max = i == day.Count - 1 ? 23 : day[i + 1].hour - 1;
                if (day[i].hour > max) day[i] = (day[i].routine, max);
            }
            var said = new List<string>();
            foreach (var (r, h) in day)
            {
                int minute = Random.value < 0.5f ? 0 : 30;
                string t = Numbers.Time(h, minute).Replace("Son las", "a las").Replace("Es la", "a la");
                said.Add("Luna " + Routine[r].third + " " + t + ".");
            }
            text.text = "La madre de Luna: «" + string.Join(" ", said) + "»";
            Speech.Play(string.Join(" ", said), "es");
            info.text = "Elige una tarjeta y luego su hora en la línea del día.";
            feedback.text = "";
            foreach (Transform c in strip) Destroy(c.gameObject);
            for (int i = 0; i < day.Count; i++)
            {
                int slot = i;
                var b = UIFactory.Btn("Slot", strip, new Vector2(-240 + i * 96, 0), new Vector2(90, 46), "", new Color32(246, 236, 214, 255), () => Drop(slot));
                UIFactory.Label("Hour", b.transform, new Vector2(0, 14), new Vector2(86, 14), day[i].hour + ":00 - " + day[i].hour + ":59", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
                UIFactory.Label("Card", b.transform, new Vector2(0, -6), new Vector2(86, 26), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            }
            ShowCards();
        }

        void ShowCards()
        {
            foreach (Transform c in cards) Destroy(c.gameObject);
            var left = day.Select(d => d.routine).Where(r => !placed.ContainsValue(r)).ToList();
            left.Add(Enumerable.Range(0, Routine.Length).First(r => !day.Exists(d => d.routine == r)));   // one card that isn't in her day
            left.Sort((a, b) => Routine[a].card.CompareTo(Routine[b].card));
            for (int i = 0; i < left.Count; i++)
            {
                int r = left[i];
                UIFactory.Btn("Card", cards, new Vector2(-240 + (i % 6) * 96, 14 - (i / 6) * 28), new Vector2(92, 24), Routine[r].card, r == held ? UIFactory.Gold : UIFactory.Teal, () => { held = r; ShowCards(); });
            }
        }

        void Drop(int slot)
        {
            if (done || held < 0 || placed.ContainsKey(slot)) return;
            if (day[slot].routine != held)
            {
                mistakes++;
                feedback.color = UIFactory.Red;
                feedback.text = "A esa hora Luna no dice «" + Routine[held].card + "». Lee otra vez.";
                return;
            }
            placed[slot] = held;
            strip.GetChild(slot).GetChild(1).GetComponent<Text>().text = Routine[held].card;
            strip.GetChild(slot).GetComponent<Image>().color = new Color32(200, 236, 200, 255);
            feedback.color = Pick.Good;
            feedback.text = "¡Sí! " + Routine[held].card + " (" + Routine[held].en + ")";
            held = -1;
            if (placed.Count == day.Count) Finish(); else ShowCards();
        }

        void Finish()
        {
            done = true;
            foreach (Transform c in cards) Destroy(c.gameObject);
            info.text = "¡El día de Luna está completo! Errores: " + mistakes;
            GameState.Reward(Mathf.Max(5, 25 - mistakes * 4), 2);
            if (mistakes == 0) GameState.AddItem("candy", 3);
            GameState.AddXp(SkillType.Grammar, Lessons.Xp(Mathf.Max(5, 24 - mistakes * 3)));
            GameState.AddXp(SkillType.Reading, Lessons.Xp(10));
            Quests.Score("lunaday", Mathf.Max(0, 6 - mistakes));
            GameState.Save();
        }
    }

    // ===================================================================================== letters
    /// <summary>
    /// La carta (the mailbox outside the post office): a pen pal writes to you. Build the reply from parts: a
    /// greeting, an answer to each question, and a goodbye. Friends need tú ("Querida Ana", "¿Y a ti?"),
    /// grown-ups need usted ("Estimado señor", "¿Y a usted?"). Trains tú/usted, gustar and letter phrases.
    /// XP: Conversation + Spelling.
    /// </summary>
    public class LetterGame : GameWindow
    {
        class Part { public string prompt; public string[] options; public int right; }
        class PenPal { public string name, letter; public bool formal; public Part[] parts; }

        static readonly PenPal[] Pals =
        {
            new PenPal { name = "Ana (Sevilla)", formal = false,
                letter = "¡Hola! Me llamo Ana y tengo diez años. Me gusta mucho nadar. ¿Qué te gusta hacer los domingos? ¿Tienes mascota? ¡Escríbeme pronto!",
                parts = new[] {
                    new Part { prompt = "Saludo", options = new[] { "Querida Ana:", "Estimada señora Ana:", "Querido Ana:" }, right = 0 },
                    new Part { prompt = "Los domingos...", options = new[] { "Los domingos me gusta pescar.", "Los domingos me gustan pescar.", "Los domingos le gusta pescar." }, right = 0 },
                    new Part { prompt = "¿Mascota?", options = new[] { "Sí, tengo un perro. ¿Y tú?", "Sí, tengo un perro. ¿Y usted?", "Sí, tienes un perro." }, right = 0 },
                    new Part { prompt = "Despedida", options = new[] { "Un abrazo,", "Atentamente,", "Hasta luego, señora," }, right = 0 } } },
            new PenPal { name = "Señor Gómez (alcalde de Río Claro)", formal = true,
                letter = "Estimado vecino: Le escribo para invitarle a la feria de nuestro pueblo. ¿Le gustaría venir el sábado? ¿Cuántas personas vienen con usted? Atentamente, Señor Gómez.",
                parts = new[] {
                    new Part { prompt = "Saludo", options = new[] { "Estimado señor Gómez:", "¡Hola, Gómez!", "Querido amigo:" }, right = 0 },
                    new Part { prompt = "¿Venir el sábado?", options = new[] { "Sí, me gustaría mucho ir.", "Sí, te gustaría mucho ir.", "Sí, me gusto mucho ir." }, right = 0 },
                    new Part { prompt = "¿Cuántas personas?", options = new[] { "Vamos tres personas. Muchas gracias.", "Vamos tres personas, tío.", "Va tres personas." }, right = 0 },
                    new Part { prompt = "Despedida", options = new[] { "Atentamente,", "¡Besos!", "Chao," }, right = 0 } } },
            new PenPal { name = "Diego (Valencia)", formal = false,
                letter = "¿Qué tal? Soy Diego. Me encantan los animales, sobre todo los caballos. ¿Te gustan los animales? ¿Cuál es tu comida favorita? Un saludo.",
                parts = new[] {
                    new Part { prompt = "Saludo", options = new[] { "Hola, Diego:", "Estimado señor Diego:", "Querida Diego:" }, right = 0 },
                    new Part { prompt = "¿Te gustan los animales?", options = new[] { "Sí, me gustan mucho los gatos.", "Sí, me gusta mucho los gatos.", "Sí, le gustan mucho los gatos." }, right = 0 },
                    new Part { prompt = "Comida favorita", options = new[] { "Mi comida favorita es la paella.", "Mi comida favorito es la paella.", "Mis comida favorita es la paella." }, right = 0 },
                    new Part { prompt = "Despedida", options = new[] { "¡Hasta pronto!", "Le saluda atentamente,", "Estimado," }, right = 0 } } },
            new PenPal { name = "Doña Elena (la abuela de Luna)", formal = true,
                letter = "Querido joven: Luna me habla mucho de usted. ¿Cómo está? ¿Le gusta vivir en el pueblo? Un saludo cordial, Elena.",
                parts = new[] {
                    new Part { prompt = "Saludo", options = new[] { "Estimada doña Elena:", "¡Hola, Elena!", "Querida abuela:" }, right = 0 },
                    new Part { prompt = "¿Cómo está?", options = new[] { "Estoy muy bien, gracias. ¿Y usted?", "Estoy muy bien, gracias. ¿Y tú?", "Soy muy bien, gracias." }, right = 0 },
                    new Part { prompt = "¿Le gusta el pueblo?", options = new[] { "Sí, me gusta mucho vivir aquí.", "Sí, me gustan mucho vivir aquí.", "Sí, le gusta mucho vivir aquí." }, right = 0 },
                    new Part { prompt = "Despedida", options = new[] { "Un saludo cordial,", "¡Besitos, guapa!", "Venga, chao," }, right = 0 } } },
        };

        Text letter, reply, feedback, info;
        Transform options;
        PenPal pal;
        int palIndex, part, right;
        readonly List<string> written = new List<string>();
        bool done;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -4), new Vector2(620, 340), "La carta", "The Letter");
            info = UIFactory.Label("Info", W, new Vector2(0, 126), new Vector2(580, 14), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            UIFactory.Box("Paper", W, new Vector2(-150, 30), new Vector2(280, 170), new Color32(250, 246, 230, 255));
            letter = UIFactory.Label("Letter", W, new Vector2(-150, 30), new Vector2(264, 160), "", UIFactory.Ink, TextAnchor.UpperLeft, 12);
            UIFactory.Box("ReplyPaper", W, new Vector2(150, 30), new Vector2(280, 170), new Color32(236, 244, 250, 255));
            reply = UIFactory.Label("Reply", W, new Vector2(150, 30), new Vector2(264, 160), "", UIFactory.Ink, TextAnchor.UpperLeft, 12);
            options = UIFactory.Rect("Options", W, new Vector2(0, -88), Vector2.zero);
            feedback = UIFactory.Label("Feedback", W, new Vector2(0, -136), new Vector2(480, 16), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(260, -146), new Vector2(80, 20), "Salir", "Leave", UIFactory.Red, Close);
            UIFactory.ListenButton(W, new Vector2(-30, 104), () => pal == null ? "" : pal.letter, "es");
        }

        public void Begin()
        {
            palIndex = 0;
            while (palIndex < Pals.Length && GameState.Data.lettersAnswered.Contains(palIndex)) palIndex++;
            if (palIndex >= Pals.Length) palIndex = Random.Range(0, Pals.Length);
            pal = Pals[palIndex];
            part = right = 0; done = false;
            written.Clear();
            OpenWindow();
            info.text = "Carta de " + pal.name + (pal.formal ? "   ·   una persona mayor: usa usted" : "   ·   un amigo: usa tú");
            letter.text = pal.letter;
            reply.text = "";
            feedback.text = "";
            Show();
        }

        void Show()
        {
            foreach (Transform c in options) Destroy(c.gameObject);
            if (part >= pal.parts.Length) { Send(); return; }
            var p = pal.parts[part];
            var order = Enumerable.Range(0, p.options.Length).ToList();
            Pick.Shuffle(order);
            UIFactory.Label("Prompt", options, new Vector2(0, 26), new Vector2(560, 14), (part + 1) + ". " + p.prompt, UIFactory.Purple, TextAnchor.MiddleCenter, 12);
            for (int i = 0; i < order.Count; i++)
            {
                int o = order[i];
                UIFactory.Btn("Opt", options, new Vector2(-196 + i * 196, 4), new Vector2(190, 26), p.options[o], UIFactory.Teal, () => Choose(o));
            }
        }

        void Choose(int o)
        {
            if (done) return;
            var p = pal.parts[part];
            bool ok = o == p.right;
            if (ok) right++;
            written.Add(p.options[p.right]);
            reply.text = string.Join("\n", written);
            feedback.color = ok ? Pick.Good : UIFactory.Red;
            feedback.text = ok ? "Bien escrito." : "Mejor: «" + p.options[p.right] + "» (" + (pal.formal ? "usted" : "tú") + ", y concordancia)";
            part++;
            Show();
        }

        void Send()
        {
            done = true;
            written.Add(pal.formal ? "Su vecino del pueblo" : "Tu amigo del pueblo");
            reply.text = string.Join("\n", written);
            bool first = !GameState.Data.lettersAnswered.Contains(palIndex);
            if (first) GameState.Data.lettersAnswered.Add(palIndex);
            info.text = "¡Carta enviada! " + right + "/" + pal.parts.Length + " partes perfectas";
            GameState.Reward(first ? 25 : 8, right);
            if (first && right == pal.parts.Length) GameState.AddItem("chocolate", 2);
            GameState.AddXp(SkillType.Conversation, Lessons.Xp(right * 6));
            GameState.AddXp(SkillType.Spelling, Lessons.Xp(right * 2));
            Quests.Count("letter");
            Quests.Score("letter", right);
            GameState.Save();
        }
    }

    // ===================================================================================== furniture
    /// <summary>
    /// Mi casa (the carpenter's workbench): the carpenter reads out where each piece goes ("Pon la mesa en el
    /// centro", "La silla va a la izquierda de la mesa", "La lámpara está encima de la cama"). Click the
    /// square in the room plan. Each order is generated, so it's new every time. Trains prepositions of place.
    /// XP: Crafting + Vocabulary.
    /// </summary>
    public class FurnitureGame : GameWindow
    {
        const int Cols = 5, Rows = 4;
        static readonly string[] Pieces = { "la mesa", "la silla", "la cama", "la lámpara", "el armario", "la alfombra", "el sofá", "la estantería", "el espejo", "la planta" };
        static readonly string[] Short = { "mesa", "silla", "cama", "lámpara", "armario", "alfombra", "sofá", "estantería", "espejo", "planta" };

        Text order, feedback, info;
        readonly Text[,] cells = new Text[Cols, Rows];
        readonly Image[,] backs = new Image[Cols, Rows];
        readonly string[,] room = new string[Cols, Rows];
        readonly List<(int piece, Vector2Int at, string text)> plan = new List<(int, Vector2Int, string)>();
        int step, mistakes;
        bool done;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -4), new Vector2(560, 320), "Mi casa", "My House");
            info = UIFactory.Label("Info", W, new Vector2(0, 118), new Vector2(520, 14), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            order = UIFactory.Label("Order", W, new Vector2(0, 94), new Vector2(520, 24), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            UIFactory.Box("Floor", W, new Vector2(-60, -10), new Vector2(Cols * 64 + 8, Rows * 44 + 8), new Color32(196, 150, 100, 255));
            UIFactory.LLabel("Window", W, new Vector2(-60, Rows * 22 + 2), new Vector2(120, 12), "la ventana", "the window", UIFactory.Blue, TextAnchor.MiddleCenter, 12);
            UIFactory.LLabel("Door", W, new Vector2(-60, -Rows * 22 - 24), new Vector2(120, 12), "la puerta", "the door", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            for (int x = 0; x < Cols; x++)
                for (int y = 0; y < Rows; y++)
                {
                    var at = new Vector2Int(x, y);
                    var b = UIFactory.Btn("Cell", W, new Vector2(-60 - (Cols - 1) * 32 + x * 64, -10 + (Rows - 1) * 22 - y * 44), new Vector2(60, 40), "", new Color32(230, 200, 160, 255), () => Place(at));
                    backs[x, y] = b.GetComponent<Image>();
                    cells[x, y] = UIFactory.Label("T", b.transform, Vector2.zero, new Vector2(58, 38), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
                }
            feedback = UIFactory.Label("Feedback", W, new Vector2(200, 0), new Vector2(140, 120), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(200, -120), new Vector2(100, 20), "Salir", "Leave", UIFactory.Red, Close);
        }

        static string Cap(string s) => char.ToUpper(s[0]) + s.Substring(1);

        public void Begin()
        {
            OpenWindow();
            for (int x = 0; x < Cols; x++) for (int y = 0; y < Rows; y++) { room[x, y] = null; cells[x, y].text = ""; backs[x, y].color = new Color32(230, 200, 160, 255); }
            plan.Clear(); step = mistakes = 0; done = false;
            MakePlan(Lessons.Level >= 3 ? 6 : 5);
            feedback.text = "";
            Show();
        }

        /// <summary>Builds a list of placements where every instruction has exactly one right square.</summary>
        void MakePlan(int count)
        {
            var taken = new Dictionary<Vector2Int, int>();
            var pieces = Enumerable.Range(0, Pieces.Length).ToList();
            Pick.Shuffle(pieces);
            // the first piece is placed against something fixed: the centre, a corner, or under the window
            var anchors = new List<(Vector2Int at, string where)>
            {
                (new Vector2Int(2, 1), "en el centro"), (new Vector2Int(2, 2), "en el centro, cerca de la puerta"), (new Vector2Int(0, 0), "en la esquina de arriba a la izquierda"),
                (new Vector2Int(4, 0), "en la esquina de arriba a la derecha"), (new Vector2Int(0, 3), "en la esquina de abajo a la izquierda"),
                (new Vector2Int(4, 3), "en la esquina de abajo a la derecha"), (new Vector2Int(2, 0), "debajo de la ventana"),
            };
            var first = anchors[Random.Range(0, anchors.Count)];
            Add(pieces[0], first.at, "Pon " + Pieces[pieces[0]] + " " + first.where + ".", taken);
            var dirs = new (Vector2Int d, string es)[] { (Vector2Int.left, "a la izquierda de"), (Vector2Int.right, "a la derecha de"), (Vector2Int.down, "delante de"), (Vector2Int.up, "detrás de") };
            // "detrás de" = towards the window (up the plan), "delante de" = towards the door
            int tries = 0, next = 1;
            while (plan.Count < count && tries++ < 200 && next < pieces.Count)
            {
                var (refPiece, refAt, _) = plan[Random.Range(0, plan.Count)];
                var (d, es) = dirs[Random.Range(0, dirs.Length)];
                var at = refAt + new Vector2Int(d.x, -d.y);
                if (at.x < 0 || at.y < 0 || at.x >= Cols || at.y >= Rows || taken.ContainsKey(at)) continue;
                int p = pieces[next++];
                string verb = Random.value < 0.5f ? "Pon " + Pieces[p] + " " : Cap(Pieces[p]) + " va ";
                Add(p, at, verb + es + " " + Pieces[refPiece] + ".", taken);
            }
        }

        void Add(int piece, Vector2Int at, string text, Dictionary<Vector2Int, int> taken)
        {
            text = text.Replace("de el ", "del ");
            plan.Add((piece, at, text));
            taken[at] = piece;
        }

        void Show()
        {
            if (step >= plan.Count) { Finish(); return; }
            order.text = "«" + plan[step].text + "»";
            Speech.Play(plan[step].text, "es");
            info.text = "Mueble " + (step + 1) + "/" + plan.Count + "   ·   Errores " + mistakes + "   ·   arriba = la ventana, abajo = la puerta";
        }

        void Place(Vector2Int at)
        {
            if (done) return;
            var (piece, target, _) = plan[step];
            if (at != target)
            {
                mistakes++;
                feedback.color = UIFactory.Red;
                feedback.text = "Ahí no queda bien. Lee otra vez.";
                return;
            }
            room[at.x, at.y] = Short[piece];
            cells[at.x, at.y].text = Short[piece];
            backs[at.x, at.y].color = new Color32(160, 210, 160, 255);
            feedback.color = Pick.Good;
            feedback.text = "¡Perfecto!";
            step++;
            Show();
        }

        void Finish()
        {
            done = true;
            order.text = "¡Qué casa tan bonita!";
            info.text = "Errores: " + mistakes;
            GameState.Data.furniture.Add(DateTime.Now.ToString("s"));
            GameState.Reward(Mathf.Max(6, 30 - mistakes * 4), 2);
            GameState.AddXp(SkillType.Crafting, Lessons.Xp(Mathf.Max(5, 24 - mistakes * 3)));
            GameState.AddXp(SkillType.Vocabulary, Lessons.Xp(10));
            Quests.Score("furniture", Mathf.Max(0, plan.Count - mistakes));
            GameState.Save();
        }
    }
}

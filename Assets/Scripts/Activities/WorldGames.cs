using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LLG
{
    /// <summary>A banner at the top of the screen for games played out in the world (no window, you keep walking).</summary>
    public class WorldBanner
    {
        readonly GameObject root;
        readonly Text big, small;

        public WorldBanner(Transform canvas, string name)
        {
            var panel = UIFactory.Panel(name, canvas, new Vector2(0, 116), new Vector2(440, 54));
            panel.raycastTarget = false;
            root = panel.gameObject;
            big = UIFactory.Label("Big", root.transform, new Vector2(0, 8), new Vector2(420, 26), "", UIFactory.Purple, TextAnchor.MiddleCenter, 24, true);
            small = UIFactory.Label("Small", root.transform, new Vector2(0, -14), new Vector2(420, 16), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            root.SetActive(false);
        }

        public void Show(string main, string sub) { root.SetActive(true); root.transform.SetAsLastSibling(); big.text = main; small.text = sub; }
        public void Sub(string sub) => small.text = sub;
        public void Hide() => root.SetActive(false);
        public bool Visible => root.activeSelf;
    }

    /// <summary>
    /// Simón dice (Luna, in the plaza): obey commands with your own controls: jump (Space), crouch (Shift),
    /// look left / right / up / down, walk, run, go to the fountain, keep still. Only when the command starts
    /// with "Simón dice"! Usted forms from lesson level 3, negative commands from level 4.
    /// Trains commands (the imperative) and listening. XP: Listening + Grammar.
    /// </summary>
    public class SimonGame : MonoBehaviour
    {
        enum Act { Jump, Crouch, Face, Still, Move, Run, Fountain, NoJump }

        static readonly (string tu, string usted, string en, Act act, int face)[] Commands =
        {
            ("¡Salta!", "¡Salte!", "Jump!", Act.Jump, 0), ("¡Agáchate!", "¡Agáchese!", "Crouch!", Act.Crouch, 0),
            ("¡Mira a la izquierda!", "¡Mire a la izquierda!", "Look left!", Act.Face, 3), ("¡Mira a la derecha!", "¡Mire a la derecha!", "Look right!", Act.Face, 1),
            ("¡Mira hacia arriba!", "¡Mire hacia arriba!", "Look up!", Act.Face, 2), ("¡Mira hacia abajo!", "¡Mire hacia abajo!", "Look down!", Act.Face, 0),
            ("¡No te muevas!", "¡No se mueva!", "Don't move!", Act.Still, 0), ("¡Camina!", "¡Camine!", "Walk!", Act.Move, 0),
            ("¡Corre!", "¡Corra!", "Run!", Act.Run, 0), ("¡Ve a la fuente!", "¡Vaya a la fuente!", "Go to the fountain!", Act.Fountain, 0),
            ("¡No saltes!", "¡No salte!", "Don't jump!", Act.NoJump, 0),
        };

        VillageController v;
        WorldBanner banner;
        int round, lives, score, current, startFacing;
        bool simon, jumped, crouched, ran, playing;
        float timer, window, startFountain, moved;
        Vector2 lastPos, fountain;
        public bool Playing => playing;

        public void Build(Transform canvas, VillageController owner)
        {
            v = owner;
            banner = new WorldBanner(canvas, "SimonBanner");
        }

        public void Begin()
        {
            var f = v.Map.Find('R');
            fountain = f.Count > 0 ? VillageMap.Center(f[0]) + new Vector2(1, 0) : Vector2.zero;
            round = score = 0;
            lives = 3;
            playing = true;
            NextRound();
        }

        void NextRound()
        {
            if (round >= 12 || lives <= 0) { Finish(); return; }
            round++;
            int level = Lessons.Level;
            var pool = new List<int>();
            for (int i = 0; i < Commands.Length; i++)
            {
                if (Commands[i].act == Act.NoJump && level < 4) continue;
                if (Commands[i].act == Act.Face && Commands[i].face == v.PlayerSprite.Facing) continue;   // already looking that way
                pool.Add(i);
            }
            current = pool[Random.Range(0, pool.Count)];
            var c = Commands[current];
            simon = Random.value < 0.7f || c.act == Act.Still || c.act == Act.NoJump;
            bool usted = level >= 3 && Random.value < 0.5f;
            string order = (simon ? "Simón dice: " : "") + (usted ? c.usted : c.tu);
            window = Mathf.Max(1.9f, 3.8f - round * 0.15f);
            timer = window;
            jumped = crouched = ran = false;
            moved = 0;
            startFacing = v.PlayerSprite.Facing;
            lastPos = v.PlayerPosition;
            startFountain = Vector2.Distance(lastPos, fountain);
            banner.Show(order, "Ronda " + round + "/12   ·   Puntos " + score + "   ·   Vidas " + new string('♥', lives));
            Speech.Play(order, "es");
        }

        bool Did()
        {
            var c = Commands[current];
            switch (c.act)
            {
                case Act.Jump: return jumped;
                case Act.NoJump: return !jumped;
                case Act.Crouch: return crouched;
                case Act.Face: return v.PlayerSprite.Facing == c.face;
                case Act.Still: return moved < 0.2f && !jumped;
                case Act.Move: return moved > 0.8f;
                case Act.Run: return ran;
                default: return Vector2.Distance(v.PlayerPosition, fountain) < Mathf.Max(2.5f, startFountain - 2f);
            }
        }

        void Judge()
        {
            bool did = Did();
            bool right = simon ? did : !did;
            var c = Commands[current];
            if (right) score++;
            else lives--;
            GameState.Say((right ? "✔ " : "✘ ") + (simon ? "" : "¡Simón no lo dijo! ") + c.tu + " = " + c.en);
            NextRound();
        }

        void Finish()
        {
            playing = false;
            banner.Show(lives > 0 ? "¡Muy bien! " + score + "/12" : "¡Eliminado! " + score + " puntos", "Simón dice: ¡se acabó!");
            Invoke(nameof(HideBanner), 2.5f);
            GameState.Reward(score * 3, 1 + score / 4);
            GameState.AddXp(SkillType.Listening, Lessons.Xp(score * 2));
            GameState.AddXp(SkillType.Grammar, Lessons.Xp(score));
            Quests.Score("simon", score);
            GameState.Save();
        }

        void HideBanner() { if (!playing) banner.Hide(); }

        void Update()
        {
            if (!playing) return;
            if (Keybinds.Down(GameAction.Jump)) jumped = true;
            if (v.PlayerSprite.Crouching) crouched = true;
            var pos = v.PlayerPosition;
            float step = Vector2.Distance(pos, lastPos);
            moved += step;
            if (v.PlayerSprite.Running && step > 0) ran = true;
            lastPos = pos;
            timer -= Time.deltaTime;
            if (timer <= 0) Judge();
        }
    }

    /// <summary>
    /// El escondite (Luna): Luna hides somewhere in the village and says where, using words of place:
    /// "Estoy detrás del pozo", "Estoy entre la taberna y la tienda de mascotas"... Walk there to find her.
    /// Three rounds, 60 seconds each. Trains prepositions of place. XP: Exploration + Vocabulary.
    /// </summary>
    public class HideGame : MonoBehaviour
    {
        // anchor letter on the map (its first tile), offset in tiles, and the clue
        static readonly (char anchor, int dx, int dy, string es, string en)[] Spots =
        {
            ('l', 0, -1, "Estoy detrás del pozo.", "I'm behind the well."),
            ('l', 2, 0, "Estoy a la derecha del pozo.", "I'm to the right of the well."),
            ('I', 0, 1, "Estoy delante de la iglesia.", "I'm in front of the church."),
            ('B', 0, 1, "Estoy en la puerta de la panadería.", "I'm at the bakery's door."),
            ('R', -3, 0, "Estoy a la izquierda de la fuente.", "I'm to the left of the fountain."),
            ('R', 1, 3, "Estoy debajo de la fuente, cerca de las escaleras.", "I'm below the fountain, near the stairs."),
            ('y', 1, 3, "Estoy al lado del molino.", "I'm next to the windmill."),
            ('c', 0, 2, "Estoy cerca del carro, al oeste del pueblo.", "I'm near the cart, west of the village."),
            ('Œ', 0, 1, "Estoy enfrente de la tienda de pesca.", "I'm opposite the fishing shop."),
            ('Λ', 0, 1, "Estoy delante de la academia.", "I'm in front of the academy."),
            ('Ŭ', 3, 1, "Estoy al lado de la mina.", "I'm next to the mine."),
            ('<', 0, 1, "Estoy en la puerta del ayuntamiento.", "I'm at the town hall's door."),
            ('2', 0, -1, "Estoy detrás del pescador, en el muelle.", "I'm behind the fisherman, on the dock."),
            ('ч', -1, 2, "Estoy debajo de la torre del reloj.", "I'm under the clock tower."),
            ('Ж', 0, 1, "Estoy delante de la biblioteca.", "I'm in front of the library."),
            ('H', 0, 1, "Estoy en la puerta de tu casa.", "I'm at your house's door."),
        };

        VillageController v;
        WorldBanner banner;
        int round, found, spot;
        float timer;
        bool playing;
        Vector2 target;
        public bool Playing => playing;

        public void Build(Transform canvas, VillageController owner)
        {
            v = owner;
            banner = new WorldBanner(canvas, "HideBanner");
        }

        public void Begin()
        {
            round = found = 0;
            playing = true;
            NextRound();
        }

        void NextRound()
        {
            if (round >= 3) { Finish(); return; }
            round++;
            for (int tries = 0; tries < 20; tries++)
            {
                spot = Random.Range(0, Spots.Length);
                var tiles = v.Map.Find(Spots[spot].anchor);
                if (tiles.Count == 0) continue;
                var tile = v.NearestWalkable(tiles[0] + new Vector2Int(Spots[spot].dx, Spots[spot].dy));
                target = VillageMap.Center(tile);
                if (Vector2.Distance(target, v.PlayerPosition) > 8) break;      // somewhere you have to walk to
            }
            var luna = v.VillagerSprite('3');
            if (luna != null) { luna.transform.position = target; luna.gameObject.SetActive(false); }
            timer = 60;
            banner.Show("Luna: «" + Spots[spot].es + "»", "Ronda " + round + "/3   ·   ¡Encuéntrala!   ·   60 s");
            Speech.Play(Spots[spot].es, "es");
        }

        void Finish()
        {
            playing = false;
            var luna = v.VillagerSprite('3');
            if (luna != null) { luna.transform.position = v.VillagerHome('3'); luna.gameObject.SetActive(true); }
            banner.Show(found == 3 ? "¡Me encontraste siempre!" : "Encontrada " + found + " de 3", "El escondite: ¡se acabó!");
            Invoke(nameof(HideBanner), 2.5f);
            GameState.Reward(found * 8, found);
            if (found > 0) GameState.AddItem("candy", found);
            GameState.AddXp(SkillType.Exploration, Lessons.Xp(found * 6));
            GameState.AddXp(SkillType.Vocabulary, Lessons.Xp(found * 3));
            Quests.Score("hide", found);
            GameState.Save();
        }

        void HideBanner() { if (!playing) banner.Hide(); }

        void Update()
        {
            if (!playing) return;
            timer -= Time.deltaTime;
            banner.Sub("Ronda " + round + "/3   ·   ¡Encuéntrala!   ·   " + Mathf.CeilToInt(timer) + " s   (" + Spots[spot].en + ")");
            if (Vector2.Distance(v.PlayerPosition, target) < 1.6f)
            {
                found++;
                var luna = v.VillagerSprite('3');
                if (luna != null) luna.gameObject.SetActive(true);
                GameState.Say("¡Me encontraste!");
                NextRound();
            }
            else if (timer <= 0)
            {
                GameState.Say("¡Se acabó el tiempo! Estaba aquí: " + Spots[spot].es);
                NextRound();
            }
        }
    }

    /// <summary>
    /// El cartero (Doña Carta, in the post office): deliver five letters around the village in 150 seconds.
    /// Each address is written as directions or a description, not a name. Walk up to the right door or
    /// person and the letter is delivered. Trains places, prepositions and directions. XP: Exploration + Reading.
    /// </summary>
    public class PostGame : MonoBehaviour
    {
        int spokenLetter = -1, spokenCount;
        static readonly (char target, string es, string en)[] Addresses =
        {
            ('B', "La puerta al lado de la tienda de música, en la calle del norte.", "The door next to the music shop, on the north street."),
            ('<', "El edificio grande a la derecha de la iglesia.", "The big building to the right of the church."),
            ('C', "La tienda de dulces, a la izquierda de la escuela de música.", "The sweet shop, to the left of the music school."),
            ('S', "La tienda grande a la izquierda de la plaza.", "The big shop to the left of the plaza."),
            ('W', "A la derecha de la plaza, al lado de la herrería.", "To the right of the plaza, next to the smithy."),
            ('^', "La casa del herrero, a la derecha de la armería.", "The blacksmith's, to the right of the weapon shop."),
            ('M', "En la calle del sur, a la izquierda de la taberna.", "On the south street, to the left of the tavern."),
            ('>', "Entre la tienda de mascotas y la casa del vecino.", "Between the pet shop and the neighbour's house."),
            (']', "La tienda que está a la derecha de tu casa.", "The shop to the right of your house."),
            ('Λ', "Al final de la calle del sur, al lado de correos.", "At the end of the south street, next to the post office."),
            ('Œ', "En el camino que baja al estanque.", "On the road down to the pond."),
            ('Ж', "El primer edificio de la Calle Nueva, al sur del pueblo.", "The first building on the Calle Nueva, south of the village."),
            ('Г', "La botica, entre la biblioteca y la modista.", "The apothecary, between the library and the dressmaker."),
            ('З', "El último edificio de la Calle Nueva.", "The last building on the Calle Nueva."),
            ('%', "Para el leñador que está cerca del puente.", "For the woodcutter near the bridge."),
            ('2', "Para el pescador del muelle del estanque.", "For the fisherman on the pond's dock."),
            ('&', "Para la granjera, al lado de la granja.", "For the farmer, beside the farm."),
            ('5', "Para la sabia, junto a la fuente.", "For the wise woman, beside the fountain."),
            ('1', "Para la abuela de la calle del norte.", "For the grandmother on the north street."),
            ('ĥ', "Para el minero, delante de la mina.", "For the miner, in front of the mine."),
        };

        VillageController v;
        WorldBanner banner;
        readonly List<int> letters = new List<int>();
        readonly List<Vector2> targets = new List<Vector2>();
        int delivered;
        float timer;
        bool playing;
        public bool Playing => playing;

        public void Build(Transform canvas, VillageController owner)
        {
            v = owner;
            banner = new WorldBanner(canvas, "PostBanner");
        }

        public void Begin()
        {
            letters.Clear();
            targets.Clear();
            var pool = new List<int>();
            for (int i = 0; i < Addresses.Length; i++) pool.Add(i);
            while (letters.Count < 5 && pool.Count > 0)
            {
                int k = pool[Random.Range(0, pool.Count)];
                pool.Remove(k);
                var tiles = v.Map.Find(Addresses[k].target);
                if (tiles.Count == 0) continue;
                letters.Add(k);
                targets.Add(VillageMap.Center(tiles[0]) + (char.IsLetterOrDigit(Addresses[k].target) && "B<CSW^M>]ΛŒЖГЗ".IndexOf(Addresses[k].target) >= 0 ? new Vector2(0, -1) : Vector2.zero));
            }
            delivered = 0;
            spokenLetter = -1;
            timer = 150;
            playing = true;
            Show();
        }

        void Show()
        {
            if (letters.Count == 0) return;
            if (spokenLetter != letters[0] || letters.Count != spokenCount) { spokenLetter = letters[0]; spokenCount = letters.Count; Speech.Play(Addresses[letters[0]].es, "es"); }
            banner.Show("✉ " + Addresses[letters[0]].es, "Cartas " + delivered + "/5   ·   " + Mathf.CeilToInt(timer) + " s   ·   (" + Addresses[letters[0]].en + ")");
        }

        void Finish(bool allDone)
        {
            playing = false;
            banner.Show(allDone ? "¡Todas entregadas!" : "Entregaste " + delivered + " de 5", "El reparto ha terminado. Vuelve a correos cuando quieras.");
            Invoke(nameof(HideBanner), 3f);
            int tip = allDone ? Mathf.RoundToInt(timer / 3) : 0;
            GameState.Reward(delivered * 10 + tip, delivered);
            GameState.AddXp(SkillType.Exploration, Lessons.Xp(delivered * 6));
            GameState.AddXp(SkillType.Reading, Lessons.Xp(delivered * 4));
            Quests.Score("post", delivered);
            GameState.Save();
        }

        void HideBanner() { if (!playing) banner.Hide(); }

        void Update()
        {
            if (!playing) return;
            timer -= Time.deltaTime;
            if (timer <= 0) { Finish(false); return; }
            // a letter is delivered by walking up to its door or person (any letter you're carrying)
            for (int i = 0; i < letters.Count; i++)
            {
                if (Vector2.Distance(v.PlayerPosition, targets[i]) > 1.4f) continue;
                GameState.Say("✉ ¡Entregada! " + Addresses[letters[i]].es);
                letters.RemoveAt(i);
                targets.RemoveAt(i);
                delivered++;
                if (letters.Count == 0) { Finish(true); return; }
                break;
            }
            Show();
        }
    }

    /// <summary>
    /// El pregonero (the town crier in the plaza): he cries the news once, out loud (the Windows Spanish voice)
    /// and on screen for a few seconds. Then three villagers ask what he said: pick the right detail.
    /// The news is made up fresh each time. Trains listening and reading for detail. XP: Listening.
    /// </summary>
    public class CrierGame : GameWindow
    {
        static readonly (string es, string en)[] Days = { ("hoy", "today"), ("mañana", "tomorrow"), ("el sábado", "on Saturday"), ("el domingo", "on Sunday"), ("el lunes", "on Monday") };
        static readonly (string es, string en)[] Places = { ("en la plaza", "in the square"), ("en la iglesia", "at the church"), ("junto al estanque", "by the pond"), ("en la taberna", "at the tavern"), ("en la academia", "at the academy") };
        static readonly (string es, string en)[] Events = { ("un mercado", "a market"), ("una fiesta", "a party"), ("un concierto", "a concert"), ("una carrera", "a race"), ("una boda", "a wedding") };
        static readonly (string es, string en)[] Goods = { ("las manzanas", "apples"), ("los peces", "fish"), ("el pan", "bread"), ("los quesos", "cheeses"), ("las flores", "flowers") };

        Text news, ask, feedback;
        Transform options;
        int day, place, ev, good, price, q, right;
        float showTimer;
        string spoken;
        readonly List<(string ask, string[] opts, int answer)> questions = new List<(string, string[], int)>();

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -6), new Vector2(540, 280), "El pregonero", "The Town Crier");
            news = UIFactory.Label("News", W, new Vector2(0, 52), new Vector2(500, 70), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            ask = UIFactory.Label("Ask", W, new Vector2(0, 24), new Vector2(500, 22), "", UIFactory.Ink);
            options = UIFactory.Rect("Options", W, new Vector2(0, -24), Vector2.zero);
            feedback = UIFactory.Label("Feedback", W, new Vector2(0, -84), new Vector2(500, 20), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(0, -114), new Vector2(140, 24), "Salir", "Leave", UIFactory.Red, Close);
        }

        public void Begin()
        {
            OpenWindow();
            day = Random.Range(0, Days.Length); place = Random.Range(0, Places.Length); ev = Random.Range(0, Events.Length);
            good = Random.Range(0, Goods.Length); price = Random.Range(2, Lessons.Level >= 3 ? 99 : 30);
            string text = "¡Oíd, oíd! " + Cap(Days[day].es) + " hay " + Events[ev].es + " " + Places[place].es + ". ¡" + Cap(Goods[good].es) + " a " + BingoGame.Words(price) + " monedas!";
            spoken = text;
            news.text = "«" + text + "»";
            Speech.Play(text, "es");
            ask.text = "Escucha bien... (" + (Lessons.Level >= 4 ? 5 : 8) + " s)";
            foreach (Transform c in options) Destroy(c.gameObject);
            feedback.text = "";
            showTimer = Lessons.Level >= 4 ? 5 : 8;
            questions.Clear();
            questions.Add(("Juana: «¿Cuándo es?»", Pick(Days, day), 0));
            questions.Add(("Mateo: «¿Dónde es?»", Pick(Places, place), 0));
            questions.Add(("Carmen: «¿Qué hay?»", Pick(Events, ev), 0));
            var prices = new List<int> { price };
            while (prices.Count < 4) { int p = Mathf.Clamp(price + Random.Range(-12, 13), 1, 99); if (!prices.Contains(p)) prices.Add(p); }
            questions.Add(("Paco: «¿A cuánto están " + Goods[good].es + "?»", prices.ConvertAll(p => p + " monedas").ToArray(), 0));
            for (int i = 0; i < questions.Count; i++)
            {
                var x = questions[i];
                var opts = new List<string>(x.opts);
                string correct = opts[0];
                for (int k = opts.Count - 1; k > 0; k--) { int j = Random.Range(0, k + 1); (opts[k], opts[j]) = (opts[j], opts[k]); }
                questions[i] = (x.ask, opts.ToArray(), opts.IndexOf(correct));
            }
            q = right = 0;
        }

        static string Cap(string s) => char.ToUpper(s[0]) + s.Substring(1);

        static string[] Pick((string es, string en)[] list, int correct)
        {
            var o = new List<string> { list[correct].es };
            while (o.Count < 4) { var c = list[Random.Range(0, list.Length)].es; if (!o.Contains(c)) o.Add(c); }
            return o.ToArray();
        }

        void Ask()
        {
            foreach (Transform c in options) Destroy(c.gameObject);
            if (q >= questions.Count) { Finish(); return; }
            var x = questions[q];
            ask.text = x.ask;
            for (int i = 0; i < x.opts.Length; i++)
            {
                int index = i;
                UIFactory.Btn("Opt", options, new Vector2(-124 + (i % 2) * 248, 14 - (i / 2) * 34), new Vector2(236, 28), x.opts[i], UIFactory.Teal, () =>
                {
                    bool ok = index == x.answer;
                    if (ok) right++;
                    feedback.color = ok ? (Color)new Color32(40, 140, 60, 255) : UIFactory.Red;
                    feedback.text = ok ? "✔ ¡Eso es!" : "✘ No... era: " + x.opts[x.answer];
                    q++;
                    Ask();
                });
            }
        }

        void Finish()
        {
            news.text = "«" + spoken + "»";
            ask.text = "Respuestas correctas: " + right + "/" + questions.Count;
            GameState.Reward(right * 6, right);
            GameState.AddXp(SkillType.Listening, Lessons.Xp(right * 5));
            Quests.Score("crier", right);
            GameState.Save();
        }

        protected override void Update()
        {
            base.Update();
            if (!Open || showTimer < 0) return;
            showTimer -= Time.deltaTime;
            if (showTimer < 0)
            {
                news.text = "(El pregonero ya se ha ido...)";
                Ask();
            }
        }
    }
}

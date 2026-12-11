using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace LLG
{
    // ===================================================================================== liar's dice
    /// <summary>
    /// Los dados mentirosos (Paquita's table in the tavern): you and two regulars each roll five hidden dice.
    /// On your turn, raise the bid ("Hay tres cincos" = there are at least three fives on the whole table) or
    /// call the last bid a lie ("¡No te creo!"). The dice are shown; whoever was wrong loses a die. Last one
    /// with dice wins. Bids are read and built in Spanish. Trains numbers, plurals, "hay" and "creo".
    /// The opponents count their own dice, guess the rest and bluff at their own rate (plan section 9).
    /// XP: Listening + Conversation.
    /// </summary>
    public class DiceGame : GameWindow
    {
        static readonly string[] Faces = { "", "unos", "doses", "treses", "cuatros", "cincos", "seises" };
        static readonly string[] Face1 = { "", "uno", "dos", "tres", "cuatro", "cinco", "seis" };

        class Player { public string name; public List<int> dice = new List<int>(); public float bluff, caution; public Text label; public Transform cups; }

        readonly List<Player> players = new List<Player>();
        Text bidText, log, info;
        Transform myDice, countButtons, faceButtons;
        int bidCount, bidFace, bidder = -1, turn, pickCount = 1, pickFace = 2;
        bool myTurn, over, reveal;
        readonly List<string> lines = new List<string>();

        static string Bid(int count, int face) => "Hay " + (count == 1 ? "un " + Face1[face] : Numbers.Words(count) + " " + Faces[face]);

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -4), new Vector2(620, 340), "Los dados mentirosos", "Liar's Dice");
            info = UIFactory.Label("Info", W, new Vector2(0, 126), new Vector2(580, 14), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            players.Add(new Player { name = "Tú" });
            players.Add(new Player { name = "Paquita", bluff = 0.25f, caution = 1.0f });
            players.Add(new Player { name = "El tío Ramón", bluff = 0.08f, caution = 0.5f });
            for (int i = 1; i < 3; i++)
            {
                var p = players[i];
                float x = i == 1 ? -170 : 170;
                p.label = UIFactory.Label("Name", W, new Vector2(x, 100), new Vector2(240, 16), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
                p.cups = UIFactory.Rect("Cups", W, new Vector2(x, 76), Vector2.zero);
            }
            players[0].label = UIFactory.Label("Me", W, new Vector2(-170, -36), new Vector2(240, 16), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            myDice = UIFactory.Rect("MyDice", W, new Vector2(-170, -60), Vector2.zero);
            bidText = UIFactory.Label("Bid", W, new Vector2(0, 40), new Vector2(560, 24), "", UIFactory.Ink, TextAnchor.MiddleCenter, 24, true);
            log = UIFactory.Label("Log", W, new Vector2(0, 6), new Vector2(560, 36), "", UIFactory.Faded, TextAnchor.UpperCenter, 12);
            countButtons = UIFactory.Rect("Counts", W, new Vector2(150, -40), Vector2.zero);
            faceButtons = UIFactory.Rect("Faces", W, new Vector2(150, -76), Vector2.zero);
            UIFactory.LBtn("Raise", W, new Vector2(90, -112), new Vector2(130, 24), "Apostar", "Bid", UIFactory.Green, Raise);
            UIFactory.LBtn("Call", W, new Vector2(230, -112), new Vector2(130, 24), "¡No te creo!", "I don't believe you!", UIFactory.Red, () => { if (myTurn) Call(0); });
            UIFactory.LBtn("Leave", W, new Vector2(-260, -144), new Vector2(80, 18), "Salir", "Leave", UIFactory.Faded, Close);
        }

        public void Begin()
        {
            OpenWindow();
            foreach (var p in players) { p.dice.Clear(); for (int i = 0; i < 5; i++) p.dice.Add(0); }
            over = false;
            lines.Clear();
            turn = 0;
            NewRound(0);
        }

        void NewRound(int starter)
        {
            foreach (var p in players) for (int i = 0; i < p.dice.Count; i++) p.dice[i] = Random.Range(1, 7);
            bidCount = 0; bidFace = 0; bidder = -1; reveal = false;
            pickCount = 1; pickFace = 2;
            turn = starter;
            while (players[turn].dice.Count == 0) turn = (turn + 1) % 3;
            Say("Nueva ronda. " + players[turn].name + " empieza.");
            Draw();
            Next();
        }

        void Say(string s)
        {
            lines.Add(s);
            while (lines.Count > 2) lines.RemoveAt(0);
            log.text = string.Join("\n", lines);
        }

        int TotalDice => players.Sum(p => p.dice.Count);

        void Draw()
        {
            info.text = "Dados en la mesa: " + TotalDice + "   ·   Una apuesta dice cuántos dados hay de una cara en TODA la mesa";
            bidText.text = bidder < 0 ? "Aún no hay apuesta" : players[bidder].name + ": «" + Bid(bidCount, bidFace) + "»";
            for (int i = 0; i < 3; i++)
            {
                var p = players[i];
                p.label.text = p.name + "  (" + p.dice.Count + " dados)";
                Transform row = i == 0 ? myDice : p.cups;
                foreach (Transform c in row) Destroy(c.gameObject);
                for (int d = 0; d < p.dice.Count; d++)
                {
                    bool show = i == 0 || reveal;
                    var die = UIFactory.Box("Die", row, new Vector2(-56 + d * 28, 0), new Vector2(24, 24), show ? Color.white : new Color32(120, 80, 60, 255));
                    if (show) UIFactory.Label("N", die.transform, Vector2.zero, new Vector2(24, 24), p.dice[d].ToString(), reveal && p.dice[d] == bidFace ? UIFactory.Red : UIFactory.Ink, TextAnchor.MiddleCenter, 16, true);
                }
            }
            DrawPicker();
        }

        void DrawPicker()
        {
            foreach (Transform c in countButtons) Destroy(c.gameObject);
            foreach (Transform c in faceButtons) Destroy(c.gameObject);
            if (!myTurn || over) return;
            int low = Mathf.Max(1, bidCount);
            for (int i = 0; i < 6; i++)
            {
                int n = low + i;
                if (n > TotalDice) break;
                UIFactory.Btn("Count", countButtons, new Vector2(-120 + i * 48, 0), new Vector2(46, 22), n == 1 ? "un" : Numbers.Words(n), n == pickCount ? UIFactory.Gold : UIFactory.Teal, () => { pickCount = n; DrawPicker(); });
            }
            for (int f = 1; f <= 6; f++)
            {
                int face = f;
                UIFactory.Btn("Face", faceButtons, new Vector2(-120 + (f - 1) * 48, 0), new Vector2(46, 22), pickCount == 1 ? Face1[f] : Faces[f], f == pickFace ? UIFactory.Gold : UIFactory.Blue, () => { pickFace = face; DrawPicker(); });
            }
            UIFactory.Label("Preview", countButtons, new Vector2(0, 18), new Vector2(300, 14), "«" + Bid(pickCount, pickFace) + "»", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
        }

        static bool Higher(int c, int f, int bc, int bf) => c > bc || (c == bc && f > bf);

        void Raise()
        {
            if (!myTurn || over) return;
            if (!Higher(pickCount, pickFace, bidCount, bidFace)) { Say("Tienes que subir: más dados, o los mismos con una cara más alta."); return; }
            MakeBid(0, pickCount, pickFace);
        }

        void MakeBid(int who, int count, int face)
        {
            bidCount = count; bidFace = face; bidder = who;
            Say(players[who].name + " dice: «" + Bid(count, face) + "».");
            if (who != 0) Speech.Play(Bid(count, face), "es");
            turn = NextAlive(who);
            Draw();
            Next();
        }

        int NextAlive(int from)
        {
            int t = from;
            do t = (t + 1) % 3; while (players[t].dice.Count == 0);
            return t;
        }

        void Next()
        {
            if (over) return;
            myTurn = turn == 0;
            DrawPicker();
            if (!myTurn) StartCoroutine(Think(turn));
        }

        IEnumerator Think(int who)
        {
            yield return new WaitForSeconds(1.2f);
            if (over || !Open) yield break;
            var me = players[who];
            int unseen = TotalDice - me.dice.Count;
            if (bidder >= 0)
            {
                float expected = me.dice.Count(d => d == bidFace) + unseen / 6f;
                if (bidCount > expected + me.caution) { Call(who); yield break; }
            }
            // raise on the face it holds most of, or bluff on a random face
            int face = Enumerable.Range(1, 6).OrderByDescending(f => me.dice.Count(d => d == f)).ThenBy(_ => Random.value).First();
            if (Random.value < me.bluff) face = Random.Range(1, 7);
            int count = Mathf.Max(1, bidCount);
            if (!Higher(count, face, bidCount, bidFace)) count++;
            if (count > TotalDice) { Call(who); yield break; }
            MakeBid(who, count, face);
        }

        void Call(int caller)
        {
            if (bidder < 0) { if (caller == 0) Say("Todavía no hay nada que no creer."); return; }
            myTurn = false;
            reveal = true;
            int real = players.Sum(p => p.dice.Count(d => d == bidFace));
            if (caller != 0) Speech.Play("¡No te creo!", "es");
            Say(players[caller].name + ": «¡No te creo!»  Hay " + Numbers.Words(real) + " " + (real == 1 ? Face1[bidFace] : Faces[bidFace]) + ".");
            int loser = real >= bidCount ? caller : bidder;
            players[loser].dice.RemoveAt(0);
            Say((loser == 0 ? "Pierdes" : players[loser].name + " pierde") + " un dado.");
            Draw();
            StartCoroutine(AfterReveal(loser));
        }

        IEnumerator AfterReveal(int loser)
        {
            yield return new WaitForSeconds(2.4f);
            if (!Open) yield break;
            if (players[0].dice.Count == 0) { End(false); yield break; }
            if (players[1].dice.Count == 0 && players[2].dice.Count == 0) { End(true); yield break; }
            NewRound(players[loser].dice.Count > 0 ? loser : NextAlive(loser));
        }

        void End(bool won)
        {
            over = true;
            myTurn = false;
            DrawPicker();
            bidText.text = won ? "¡Has ganado la partida!" : "Te has quedado sin dados.";
            if (won) { GameState.Data.diceWins++; GameState.Reward(40, 3); Quests.Count("dicewin"); }
            GameState.AddXp(SkillType.Listening, Lessons.Xp(won ? 30 : 10));
            GameState.AddXp(SkillType.Conversation, Lessons.Xp(won ? 20 : 8));
            Quests.Score("dice", won ? 1 : 0);
            GameState.Save();
        }

        protected override void OnClosed() => StopAllCoroutines();
    }

    // ===================================================================================== rune cards
    /// <summary>
    /// Baraja de runas (Don Naipe's table in the tavern): a card duel made of words. Nouns are creatures,
    /// adjectives boost a noun (but only in the form that agrees with it: lobo feroz / lobos feroces), verbs
    /// are actions (in the form that matches the noun doing it: el gato ataca / los gatos atacan). A wrong form
    /// fizzles. Bring the other player's 20 rune stones to 0. Rules and opponent AI follow plan section 9.
    /// Trains agreement and verb forms. XP: Grammar.
    /// </summary>
    public class CardGame : GameWindow
    {
        enum Kind { Noun, Adjective, Verb }

        class Card
        {
            public Kind kind;
            public string word, en;               // nouns: with article ("los lobos"); adjectives/verbs: the base form
            public bool fem, plural;               // nouns
            public int cost, atk, hp, boostAtk, boostHp;
            public string[] forms;                 // adjectives: m, f, mp, fp; verbs: singular, plural
            public string verb;                    // verbs: atacar, curar, proteger, robar
        }

        class Unit { public Card card; public int atk, hp; public bool ready; }

        class Side
        {
            public int stones = 20, energy;
            public List<Card> deck = new List<Card>(), hand = new List<Card>();
            public List<Unit> board = new List<Unit>();
        }

        class Opponent { public string name, topic; public float skill, aggression; }

        static readonly Opponent[] Opponents =
        {
            new Opponent { name = "Don Naipe", topic = "", skill = 0.55f, aggression = 1f },
            new Opponent { name = "Paquita", topic = "animal", skill = 0.65f, aggression = 1.3f },
            new Opponent { name = "Carmen", topic = "food", skill = 0.75f, aggression = 0.9f },
            new Opponent { name = "El cazador", topic = "animal", skill = 0.9f, aggression = 1.5f },
        };

        static readonly (string m, string f, string mp, string fp, string en, int atk, int hp, int cost)[] Adjectives =
        {
            ("feroz", "feroz", "feroces", "feroces", "fierce", 3, 0, 2), ("fuerte", "fuerte", "fuertes", "fuertes", "strong", 2, 1, 2),
            ("grande", "grande", "grandes", "grandes", "big", 0, 3, 2), ("rápido", "rápida", "rápidos", "rápidas", "fast", 2, 0, 1),
            ("valiente", "valiente", "valientes", "valientes", "brave", 1, 2, 2), ("rojo", "roja", "rojos", "rojas", "red", 1, 1, 1),
            ("enorme", "enorme", "enormes", "enormes", "huge", 2, 3, 3), ("mágico", "mágica", "mágicos", "mágicas", "magic", 2, 2, 3),
        };
        static readonly (string verb, string sg, string pl, string en, int cost)[] Verbs =
        {
            ("atacar", "ataca", "atacan", "attacks (hits now)", 2), ("curar", "cura", "curan", "heals 4 stones", 2),
            ("proteger", "protege", "protegen", "protects (+3 health)", 1), ("robar", "roba", "roban", "draws 2 cards", 2),
        };

        Side me, them;
        Opponent foe;
        int turnNumber;
        bool myTurn, over;
        Card selected;
        Unit attacker;
        Text info, log, stonesMe, stonesThem, energyMe, title;
        Transform myBoard, theirBoard, hand, chooser;
        readonly List<string> lines = new List<string>();

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -4), new Vector2(660, 360), "Baraja de runas", "Rune Cards");
            title = UIFactory.Label("Foe", W, new Vector2(-150, 140), new Vector2(300, 16), "", UIFactory.Purple, TextAnchor.MiddleLeft, 16);
            info = UIFactory.Label("Info", W, new Vector2(140, 140), new Vector2(340, 14), "", UIFactory.Faded, TextAnchor.MiddleRight, 12);
            var foeStones = UIFactory.Btn("TheirStones", W, new Vector2(-270, 84), new Vector2(90, 40), "", new Color32(120, 100, 150, 255), () => AttackStones());
            stonesThem = UIFactory.Label("T", foeStones.transform, Vector2.zero, new Vector2(88, 38), "", Color.white, TextAnchor.MiddleCenter, 16);
            stonesMe = UIFactory.Label("MyStones", W, new Vector2(-270, -8), new Vector2(90, 40), "", UIFactory.Ink, TextAnchor.MiddleCenter, 16);
            energyMe = UIFactory.Label("Energy", W, new Vector2(-270, -40), new Vector2(90, 20), "", UIFactory.Blue, TextAnchor.MiddleCenter, 12);
            theirBoard = UIFactory.Rect("TheirBoard", W, new Vector2(0, 84), Vector2.zero);
            myBoard = UIFactory.Rect("MyBoard", W, new Vector2(0, -8), Vector2.zero);
            hand = UIFactory.Rect("Hand", W, new Vector2(0, -104), Vector2.zero);
            log = UIFactory.Label("Log", W, new Vector2(250, 38), new Vector2(140, 100), "", UIFactory.Ink, TextAnchor.UpperLeft, 12);
            UIFactory.LBtn("End", W, new Vector2(270, -40), new Vector2(100, 24), "Fin del turno", "End turn", UIFactory.Gold, () => { if (myTurn && !over) EndMyTurn(); });
            UIFactory.LBtn("Leave", W, new Vector2(270, -150), new Vector2(80, 18), "Salir", "Leave", UIFactory.Red, Close);
            chooser = UIFactory.Rect("Chooser", W, new Vector2(0, 40), Vector2.zero);
        }

        // ---------------------------------------------------------------- cards from the word bank
        static int Hash(string s) { unchecked { int h = 17; foreach (char c in s) h = h * 31 + c; return Mathf.Abs(h); } }

        static string Plural(string noun)
        {
            if ("aeiouáéó".IndexOf(noun[noun.Length - 1]) >= 0) return noun + "s";
            if (noun.EndsWith("z")) return noun.Substring(0, noun.Length - 1) + "ces";
            if (noun.EndsWith("ón")) return noun.Substring(0, noun.Length - 2) + "ones";
            return noun + "es";
        }

        static Card NounCard(VocabEntry w, bool plural)
        {
            bool fem = w.word.StartsWith("la ");
            string bare = w.word.Substring(3);
            int cost = Mathf.Clamp(1 + Hash(w.word) % 4, 1, 4);
            int total = cost * 3, atk = 1 + Hash(bare) % (total - 1);
            return new Card
            {
                kind = Kind.Noun, fem = fem, plural = plural, cost = cost, atk = atk, hp = total - atk,
                word = plural ? (fem ? "las " : "los ") + Plural(bare) : w.word, en = w.english + (plural ? "s" : ""),
            };
        }

        static List<Card> MakeDeck(string topic)
        {
            var words = GameState.Pack.words.Where(w => (w.word.StartsWith("el ") || w.word.StartsWith("la ")) && w.word.IndexOf(' ', 3) < 0
                && w.tier <= Mathf.Max(2, Lessons.Level) && (topic == "" ? w.category != "imported" : w.category == topic)).ToList();
            if (words.Count < 12) words = GameState.Pack.words.Where(w => (w.word.StartsWith("el ") || w.word.StartsWith("la ")) && w.word.IndexOf(' ', 3) < 0 && w.tier <= 2).ToList();
            Pick.Shuffle(words);
            var deck = new List<Card>();
            for (int i = 0; i < 12 && i < words.Count; i++) deck.Add(NounCard(words[i], Random.value < 0.35f));
            for (int i = 0; i < 5; i++)
            {
                var a = Adjectives[Random.Range(0, Adjectives.Length)];
                deck.Add(new Card { kind = Kind.Adjective, word = a.m, en = a.en, forms = new[] { a.m, a.f, a.mp, a.fp }, boostAtk = a.atk, boostHp = a.hp, cost = a.cost });
            }
            for (int i = 0; i < 5; i++)
            {
                var v = Verbs[Random.Range(0, Verbs.Length)];
                deck.Add(new Card { kind = Kind.Verb, word = v.verb, verb = v.verb, en = v.en, forms = new[] { v.sg, v.pl }, cost = v.cost });
            }
            Pick.Shuffle(deck);
            return deck;
        }

        static string RightForm(Card c, Unit u)
        {
            if (c.kind == Kind.Adjective) return c.forms[(u.card.plural ? 2 : 0) + (u.card.fem ? 1 : 0)];
            return c.forms[u.card.plural ? 1 : 0];
        }

        // ---------------------------------------------------------------- game flow
        public void Begin()
        {
            foe = Opponents[GameState.Data.cardWins % Opponents.Length];
            me = new Side { deck = MakeDeck("") };
            them = new Side { deck = MakeDeck(foe.topic) };
            for (int i = 0; i < 4; i++) { DrawCard(me); DrawCard(them); }
            turnNumber = 0; over = false; lines.Clear();
            OpenWindow();
            title.text = "Rival: " + foe.name;
            Say("¡A jugar! Empiezas tú.");
            StartMyTurn();
        }

        static void DrawCard(Side s)
        {
            if (s.deck.Count == 0) { s.stones -= 1; return; }    // an empty deck costs a stone
            if (s.hand.Count < 7) s.hand.Add(s.deck[0]);
            s.deck.RemoveAt(0);
        }

        void Say(string s)
        {
            lines.Add(s);
            while (lines.Count > 7) lines.RemoveAt(0);
            log.text = string.Join("\n", lines);
        }

        void StartMyTurn()
        {
            turnNumber++;
            myTurn = true;
            me.energy = Mathf.Min(6, turnNumber);
            DrawCard(me);
            foreach (var u in me.board) u.ready = true;
            selected = null; attacker = null;
            Redraw();
        }

        void EndMyTurn()
        {
            myTurn = false;
            selected = null; attacker = null;
            ClearChooser();
            Redraw();
            if (!CheckEnd()) StartCoroutine(TheirTurn());
        }

        bool CheckEnd()
        {
            if (over) return true;
            if (them.stones > 0 && me.stones > 0) return false;
            over = true;
            myTurn = false;
            bool won = them.stones <= 0;
            Say(won ? "¡HAS GANADO!" : "Has perdido...");
            info.text = won ? "¡Victoria contra " + foe.name + "!" : foe.name + " gana esta vez.";
            if (won)
            {
                GameState.Data.cardWins++;
                GameState.Reward(30 + 15 * Array.IndexOf(Opponents, foe), 3);
                Quests.Count("cardwin");
            }
            GameState.AddXp(SkillType.Grammar, Lessons.Xp(won ? 40 : 12));
            GameState.AddXp(SkillType.Magic, Lessons.Xp(won ? 20 : 6));       // rune cards
            Quests.Score("cards", won ? Mathf.Max(1, me.stones) : 0);
            GameState.Save();
            Redraw();
            return true;
        }

        // ---------------------------------------------------------------- drawing
        void Redraw()
        {
            stonesThem.text = "Runas\n" + Mathf.Max(0, them.stones);
            stonesMe.text = "Tus runas\n" + Mathf.Max(0, me.stones);
            energyMe.text = "Energía " + me.energy + "/" + Mathf.Min(6, Mathf.Max(1, turnNumber));
            if (!over) info.text = myTurn ? (attacker != null ? "Elige a quién ataca " + attacker.card.word : selected != null ? "Elige un sustantivo tuyo para «" + selected.word + "»" : "Juega cartas o ataca con un sustantivo listo")
                : "Turno de " + foe.name + "...";
            DrawBoard(theirBoard, them, false);
            DrawBoard(myBoard, me, true);
            foreach (Transform c in hand) Destroy(c.gameObject);
            for (int i = 0; i < me.hand.Count; i++)
            {
                var card = me.hand[i];
                bool afford = card.cost <= me.energy && myTurn;
                var b = UIFactory.Btn("Card", hand, new Vector2(-222 + i * 74, 0), new Vector2(70, 52), "", card == selected ? UIFactory.Gold : afford ? KindColour(card.kind) : new Color32(170, 160, 160, 255), () => ClickHand(card));
                CardFace(b.transform, card, null);
            }
        }

        static Color KindColour(Kind k) => k == Kind.Noun ? new Color32(240, 226, 196, 255) : k == Kind.Adjective ? new Color32(206, 230, 250, 255) : new Color32(250, 210, 206, 255);

        static void CardFace(Transform t, Card c, Unit u)
        {
            UIFactory.Label("Cost", t, new Vector2(-26, 18), new Vector2(16, 14), c.cost.ToString(), UIFactory.Blue, TextAnchor.MiddleCenter, 12, true);
            UIFactory.Label("Word", t, new Vector2(0, 4), new Vector2(66, 26), c.word, UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            string stats = c.kind == Kind.Noun ? (u != null ? u.atk + " ⚔  " + u.hp + " ♥" : c.atk + " ⚔  " + c.hp + " ♥")
                : c.kind == Kind.Adjective ? (c.boostAtk > 0 ? "+" + c.boostAtk + "⚔ " : "") + (c.boostHp > 0 ? "+" + c.boostHp + "♥" : "") : c.en;
            UIFactory.Label("Stats", t, new Vector2(0, -18), new Vector2(66, 14), stats, UIFactory.Faded, TextAnchor.MiddleCenter, 12);
        }

        void DrawBoard(Transform row, Side side, bool mine)
        {
            foreach (Transform c in row) Destroy(c.gameObject);
            for (int i = 0; i < side.board.Count; i++)
            {
                var u = side.board[i];
                var colour = mine ? (u == attacker ? UIFactory.Gold : u.ready && myTurn ? (Color)new Color32(200, 240, 200, 255) : (Color)new Color32(240, 226, 196, 255)) : (Color)new Color32(240, 210, 200, 255);
                var b = UIFactory.Btn("Unit", row, new Vector2(-120 + i * 80, 0), new Vector2(74, 58), "", colour, () => { if (mine) ClickMine(u); else ClickTheirs(u); });
                CardFace(b.transform, u.card, u);
            }
        }

        // ---------------------------------------------------------------- your moves
        void ClickHand(Card c)
        {
            if (!myTurn || over) return;
            attacker = null;
            ClearChooser();
            if (c.cost > me.energy) { Say("No tienes energía."); return; }
            if (c.kind == Kind.Noun)
            {
                if (me.board.Count >= 4) { Say("La mesa está llena."); return; }
                Pay(me, c);
                me.board.Add(new Unit { card = c, atk = c.atk, hp = c.hp });
                Say("Juegas " + c.word + ".");
                selected = null;
            }
            else
            {
                if (me.board.Count == 0) { Say("Primero necesitas un sustantivo en la mesa."); return; }
                selected = c == selected ? null : c;
            }
            Redraw();
        }

        static void Pay(Side s, Card c) { s.energy -= c.cost; s.hand.Remove(c); }

        void ClickMine(Unit u)
        {
            if (!myTurn || over) return;
            if (selected != null) { ShowForms(selected, u); return; }
            attacker = u.ready ? (attacker == u ? null : u) : null;
            if (!u.ready) Say(u.card.word + " ya atacó (o acaba de llegar).");
            Redraw();
        }

        void ClickTheirs(Unit target)
        {
            if (!myTurn || over || attacker == null) return;
            Fight(attacker, target, me, them);
            attacker.ready = false;
            attacker = null;
            Redraw();
            CheckEnd();
        }

        void AttackStones()
        {
            if (!myTurn || over || attacker == null) return;
            if (them.board.Count > 0) { Say("Primero tienes que vencer a sus sustantivos."); return; }
            them.stones -= attacker.atk;
            Say(attacker.card.word + " golpea las runas: -" + attacker.atk);
            attacker.ready = false;
            attacker = null;
            Redraw();
            CheckEnd();
        }

        void ShowForms(Card c, Unit u)
        {
            ClearChooser();
            var options = new List<string>(c.forms.Distinct());
            if (c.kind == Kind.Verb) options.Add(c.verb);              // the infinitive is always wrong
            Pick.Shuffle(options);
            UIFactory.Box("Back", chooser, Vector2.zero, new Vector2(110 * options.Count + 20, 70), new Color32(60, 50, 70, 240));
            UIFactory.Label("Q", chooser, new Vector2(0, 20), new Vector2(110 * options.Count, 16),
                c.kind == Kind.Adjective ? u.card.word + " ...?" : u.card.word + " ...? (" + c.en + ")", Color.white, TextAnchor.MiddleCenter, 12);
            for (int i = 0; i < options.Count; i++)
            {
                string form = options[i];
                UIFactory.Btn("Form", chooser, new Vector2((i - (options.Count - 1) / 2f) * 110, -10), new Vector2(104, 26), c.kind == Kind.Adjective ? u.card.word + " " + form : form, UIFactory.Teal, () => Play(c, u, form));
            }
        }

        void ClearChooser() { foreach (Transform t in chooser) Destroy(t.gameObject); }

        void Play(Card c, Unit u, string form)
        {
            ClearChooser();
            if (!me.hand.Contains(c)) return;
            Pay(me, c);
            selected = null;
            Resolve(c, u, form, me, them);
            Redraw();
            CheckEnd();
        }

        // ---------------------------------------------------------------- shared rules
        void Resolve(Card c, Unit u, string form, Side own, Side other)
        {
            string right = RightForm(c, u);
            string phrase = c.kind == Kind.Adjective ? u.card.word + " " + form : Capital(u.card.word) + " " + form;
            if (form != right)
            {
                Say("«" + phrase + "»: ¡falla! (es «" + (c.kind == Kind.Adjective ? u.card.word + " " + right : right) + "»)");
                return;
            }
            if (c.kind == Kind.Adjective)
            {
                u.atk += c.boostAtk; u.hp += c.boostHp;
                Say("«" + phrase + "»: +" + c.boostAtk + "⚔ +" + c.boostHp + "♥");
                return;
            }
            switch (c.verb)
            {
                case "atacar":
                    var target = other.board.OrderByDescending(x => x.atk).FirstOrDefault();
                    if (target != null)
                    {
                        target.hp -= u.atk;
                        Say("«" + phrase + "»: " + target.card.word + " -" + u.atk);
                        if (target.hp <= 0) { other.board.Remove(target); Say(Capital(target.card.word) + " cae."); }
                    }
                    else { other.stones -= u.atk; Say("«" + phrase + "»: runas -" + u.atk); }
                    break;
                case "curar": own.stones = Mathf.Min(20, own.stones + 4); Say("«" + phrase + "»: +4 runas"); break;
                case "proteger": u.hp += 3; Say("«" + phrase + "»: +3♥"); break;
                case "robar": DrawCard(own); DrawCard(own); Say("«" + phrase + "»: dos cartas"); break;
            }
        }

        static string Capital(string s) => char.ToUpper(s[0]) + s.Substring(1);

        void Fight(Unit a, Unit d, Side aSide, Side dSide)
        {
            d.hp -= a.atk;
            a.hp -= d.atk;
            Say(Capital(a.card.word) + " ⚔ " + d.card.word);
            if (d.hp <= 0) { dSide.board.Remove(d); Say(Capital(d.card.word) + " cae."); }
            if (a.hp <= 0) { aSide.board.Remove(a); Say(Capital(a.card.word) + " cae."); }
        }

        // ---------------------------------------------------------------- the opponent (plan section 9)
        IEnumerator TheirTurn()
        {
            them.energy = Mathf.Min(6, turnNumber);
            DrawCard(them);
            foreach (var u in them.board) u.ready = true;
            yield return new WaitForSeconds(0.8f);
            for (int safety = 0; safety < 10 && !over; safety++)
            {
                var plays = new List<(float score, Card card, Unit unit)>();
                foreach (var c in them.hand.Where(c => c.cost <= them.energy))
                {
                    if (c.kind == Kind.Noun) { if (them.board.Count < 4) plays.Add((c.atk + c.hp, c, null)); continue; }
                    foreach (var u in them.board) plays.Add((ScorePlay(c, u), c, u));
                }
                plays.RemoveAll(p => p.score <= 0);
                if (plays.Count == 0) break;
                var pick = Random.value > foe.skill ? plays[Random.Range(0, plays.Count)] : plays.OrderByDescending(p => p.score).First();
                Pay(them, pick.card);
                if (pick.card.kind == Kind.Noun)
                {
                    them.board.Add(new Unit { card = pick.card, atk = pick.card.atk, hp = pick.card.hp });
                    Say(foe.name + " juega " + pick.card.word + ".");
                }
                else
                {
                    string form = RightForm(pick.card, pick.unit);
                    if (Random.value > foe.skill)                                  // a beginner's mistake you can learn from
                    {
                        var wrong = pick.card.forms.Where(f => f != form).ToList();
                        if (wrong.Count > 0) form = wrong[Random.Range(0, wrong.Count)];
                    }
                    Resolve(pick.card, pick.unit, form, them, me);
                }
                Redraw();
                if (CheckEnd()) yield break;
                yield return new WaitForSeconds(0.9f);
            }
            // attacks
            foreach (var u in them.board.ToList())
            {
                if (over || !them.board.Contains(u) || !u.ready) continue;
                if (me.board.Count == 0)
                {
                    me.stones -= u.atk;
                    Say(Capital(u.card.word) + " golpea tus runas: -" + u.atk);
                }
                else
                {
                    var best = me.board.OrderByDescending(d => (d.hp <= u.atk ? 10 + d.atk : 0) - (u.hp <= d.atk ? u.atk : 0)).First();
                    float value = (best.hp <= u.atk ? 10 + best.atk : 0) - (u.hp <= best.atk ? u.atk : 0);
                    if (value <= 0 && Random.value < foe.skill) continue;            // a bad trade: hold back
                    Fight(u, best, them, me);
                }
                u.ready = false;
                Redraw();
                if (CheckEnd()) yield break;
                yield return new WaitForSeconds(0.8f);
            }
            if (!over) StartMyTurn();
        }

        float ScorePlay(Card c, Unit u)
        {
            if (c.kind == Kind.Adjective) return (c.boostAtk + c.boostHp) * (u.ready ? 2 : 1);
            switch (c.verb)
            {
                case "atacar":
                    var target = me.board.OrderByDescending(x => x.atk).FirstOrDefault();
                    if (target != null) return target.hp <= u.atk ? 10 + target.atk : u.atk;
                    return u.atk * foe.aggression * (me.stones <= u.atk ? 3 : 1);
                case "curar": return them.stones < 10 ? 4 : 0;
                case "proteger": return 3;
                case "robar": return them.hand.Count < 3 ? 4 : 2;
            }
            return 0;
        }

        protected override void OnClosed() => StopAllCoroutines();
    }
}

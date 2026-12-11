using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LLG
{
    /// <summary>
    /// Runs the world of Valdeluz: the village, the farm, the river and wolf forest, and the inside of
    /// the shops and your house. It draws everything, creates the people, animals and monsters, and
    /// handles the controls:
    ///   E (use)        talk, go through doors, fish... whatever you are facing
    ///   B / U / L      bag / profile / lessons
    ///   Left click     read: shows the Spanish name of whatever you click (the menu board opens the shop)
    ///   Right click    attack an animal or chop a tree (the cursor becomes a fist); on a door: go in
    ///   Mouse wheel    zoom in and out
    ///   Esc            menu
    /// Like the start screen, everything is created from code when the game runs.
    /// </summary>
    public class VillageController : MonoBehaviour
    {
        class Villager
        {
            public string Name, Role, RoleEnglish;
            public List<Line> Lines;
            public CharacterSprite Sprite;
        }

        public static VillageController Instance { get; private set; }
        public VillageMap Map { get; private set; }
        public List<Mob> Mobs { get; } = new List<Mob>();
        public Vector2 PlayerPosition => player.transform.position;
        public bool PlayerInVillage => area == null || !area.interior;

        PlayerController player;
        CharacterSprite playerSprite;
        PetFollower pet;
        string petShown = "";
        Camera cam;
        Hud hud;
        DialogueBox dialogue;
        ShopWindow shop;
        BagWindow bag;
        ProfileWindow profile;
        ControlsWindow controls;
        LessonsWindow lessons;
        MapWindow mapWindow;
        MusicGame music;
        DungeonWindow dungeon;
        BattleWindow battle;
        WateringWindow watering;
        Farm farm;
        IntrusoGame intruso;
        ArcheryGame archery;
        FishingGame fishing;
        GameMenu menu;
        OptionsWindow options;
        Trees trees;
        Image fade;
        readonly SpriteRenderer[] curtains = new SpriteRenderer[4];
        VillageLayout layout;
        Dictionary<char, string[]> words;
        List<ClickableObject> clickable;
        readonly Dictionary<Vector2Int, Portal> portals = new Dictionary<Vector2Int, Portal>();
        readonly Dictionary<char, Villager> villagers = new Dictionary<char, Villager>();
        readonly HashSet<string> wordsRead = new HashSet<string>();
        readonly Dictionary<Vector2Int, float> fruitTimers = new Dictionary<Vector2Int, float>();
        Area area;
        Vector2 spawnPoint;
        Portal pendingPortal;
        int closedFrame = -1;
        float hungerTimer, manaTimer, attackCooldown, autosaveTimer, fadeTimer = -1, portalCooldown, eggTimer;
        bool fistCursor;
        bool shieldUp;                                   // Escudo de luz: the next bite is blocked
        bool sitting;                                    // on a bench
        Vector2 standSpot;
        float invulnerableUntil;                         // a moment after a bite when nothing else can hurt you
        readonly Dictionary<string, float> spellReady = new Dictionary<string, float>();
        SpellbookWindow spellbook;
        ChatBox chat;
        MiningGame mining;
        ForgeGame forge;
        SerEstarGame serEstar;
        CourtesyGame courtesy;
        ArticleGame articles;
        BingoGame bingo;
        PairsGame pairs;
        HarvestGame harvest;
        ReplyWindow reply;
        QuestOffer questOffer;
        QuestLog questLog;
        ChoiceWindow choice;
        // expansion activities: played in the world (you keep walking)...
        SimonGame simon;
        HideGame hide;
        PostGame post;
        // ...and in windows
        CrierGame crier;
        ClockGame clock;
        KitchenGame kitchen;
        ApothecaryGame apothecary;
        TailorGame tailor;
        MuralGame mural;
        HaggleGame haggle;
        GymGame gym;
        DetectiveGame detective;
        LibraryGame library;
        WordleGame wordle;
        LunaDayGame lunaDay;
        LetterGame letter;
        FurnitureGame furniture;
        AlphabetGame alphabet;
        DiceGame dice;
        CardGame cards;
        GameWindow[] expansionWindows;

        /// <summary>A game played out in the world is running (Simón dice, hide and seek, the postman).</summary>
        public bool WorldGameRunning => simon.Playing || hide.Playing || post.Playing;
        float markerTimer, placeTimer;
        readonly Dictionary<char, SpriteRenderer> questMarks = new Dictionary<char, SpriteRenderer>();
        MineRocks rocks;
        CastWindow cast;
        EnchantWindow enchant;
        Texture2D cursorNormal, cursorFist;

        /// <summary>True while a window that needs your full attention is open (talking, shopping,
        /// a minigame, the menu). The bag, profile, lessons and controls windows let you keep walking.</summary>
        public bool Busy => dialogue.Open || shop.Open || archery.Open || fishing.Open || intruso.Open || menu.Open
                            || music.Open || watering.Open || dungeon.Open || battle.Open || cast.Open || enchant.Open || chat.Typing || mining.Open
                            || forge.Open || serEstar.Open || courtesy.Open || articles.Open || bingo.Open || pairs.Open || harvest.Open || reply.Open || questOffer.Open
                            || choice.Open || ExpansionOpen || fadeTimer >= 0 || closedFrame == Time.frameCount;

        bool ExpansionOpen
        {
            get
            {
                if (expansionWindows == null) return false;
                foreach (var w in expansionWindows) if (w.Open) return true;
                return false;
            }
        }

        /// <summary>Windows call this when they close, so the key that closed them does not also trigger something.</summary>
        public void NoteWindowClosed() => closedFrame = Time.frameCount;

        void Awake()
        {
            Instance = this;
            GameState.Load();
            Map = VillageMap.Load();
            layout = VillageLayout.Load();
            if (!string.IsNullOrEmpty(layout.walkable)) Map.WalkableLetters = layout.walkable;
            words = layout.WordTable();
            if (layout.portals != null)
                foreach (var p in layout.portals) portals[new Vector2Int(p.x, p.y)] = p;

            cam = Camera.main;
            cam.orthographic = true;
            cam.orthographicSize = 5.625f;
            cam.backgroundColor = Color.black;
            cursorNormal = Resources.Load<Texture2D>("Art/Cursor/cursor");
            cursorFist = Resources.Load<Texture2D>("Art/Cursor/cursor_fist");

            var world = new GameObject("World").transform;
            world.SetParent(transform, false);
            clickable = layout.Spawn(world);
            trees = gameObject.AddComponent<Trees>();
            trees.Build(this, clickable);
            rocks = gameObject.AddComponent<MineRocks>();
            rocks.Build(clickable);

            SpawnPlayer();
            SpawnPeople();
            SpawnCreatures(world);
            SpawnBosses(world);

            var canvas = UIFactory.Canvas("VillageCanvas", 0);
            canvas.SetParent(transform, false);
            hud = gameObject.AddComponent<Hud>();
            hud.Build(canvas, OpenMenu, () => controls.Toggle());
            hud.BuildActionBar(canvas, CastSlot, SpellCooldown);
            var village = layout.areas != null && layout.areas.Length > 0 ? layout.areas[0] : new Area { w = 112, h = 72 };
            var places = MapPlaces();
            hud.BuildMinimap(canvas, Map, village.w, village.h, player.transform, playerSprite, places, () => mapWindow.Toggle());
            dialogue = Add<DialogueBox>(); dialogue.Build(canvas, this);
            shop = Add<ShopWindow>(); shop.Build(canvas, this);
            bag = Add<BagWindow>(); bag.Build(canvas, this);
            profile = Add<ProfileWindow>(); profile.Build(canvas, this);
            controls = Add<ControlsWindow>(); controls.Build(canvas, this);
            lessons = Add<LessonsWindow>(); lessons.Build(canvas, this);
            mapWindow = Add<MapWindow>(); mapWindow.Build(canvas, this, Map, village.w, village.h, player.transform, playerSprite, places);
            intruso = Add<IntrusoGame>(); intruso.Build(canvas, this);
            archery = Add<ArcheryGame>(); archery.Build(canvas, this);
            fishing = Add<FishingGame>(); fishing.Build(canvas, this);
            mining = Add<MiningGame>(); mining.Build(canvas, this);
            music = Add<MusicGame>(); music.Build(canvas, this);
            battle = Add<BattleWindow>(); battle.Build(canvas, this);
            dungeon = Add<DungeonWindow>(); dungeon.Build(canvas, this, battle);
            watering = Add<WateringWindow>(); watering.Build(canvas, this);
            cast = Add<CastWindow>(); cast.Build(canvas, this);
            chat = Add<ChatBox>(); chat.Build(canvas, this, player.transform);
            spellbook = Add<SpellbookWindow>(); spellbook.Build(canvas, this, cast);
            enchant = Add<EnchantWindow>(); enchant.Build(canvas, this);
            forge = Add<ForgeGame>(); forge.Build(canvas, this);
            serEstar = Add<SerEstarGame>(); serEstar.Build(canvas, this);
            courtesy = Add<CourtesyGame>(); courtesy.Build(canvas, this);
            articles = Add<ArticleGame>(); articles.Build(canvas, this);
            bingo = Add<BingoGame>(); bingo.Build(canvas, this);
            pairs = Add<PairsGame>(); pairs.Build(canvas, this);
            harvest = Add<HarvestGame>(); harvest.Build(canvas, this);
            reply = Add<ReplyWindow>(); reply.Build(canvas, this);
            questOffer = Add<QuestOffer>(); questOffer.Build(canvas, this);
            questLog = Add<QuestLog>(); questLog.Build(canvas, this);
            gameObject.AddComponent<QuestTracker>().Build(canvas);
            choice = Add<ChoiceWindow>(); choice.Build(canvas, this);
            simon = Add<SimonGame>(); simon.Build(canvas, this);
            hide = Add<HideGame>(); hide.Build(canvas, this);
            post = Add<PostGame>(); post.Build(canvas, this);
            crier = Add<CrierGame>(); crier.Build(canvas, this);
            clock = Add<ClockGame>(); clock.Build(canvas, this);
            kitchen = Add<KitchenGame>(); kitchen.Build(canvas, this);
            apothecary = Add<ApothecaryGame>(); apothecary.Build(canvas, this);
            tailor = Add<TailorGame>(); tailor.Build(canvas, this);
            mural = Add<MuralGame>(); mural.Build(canvas, this);
            haggle = Add<HaggleGame>(); haggle.Build(canvas, this);
            gym = Add<GymGame>(); gym.Build(canvas, this);
            detective = Add<DetectiveGame>(); detective.Build(canvas, this);
            library = Add<LibraryGame>(); library.Build(canvas, this);
            wordle = Add<WordleGame>(); wordle.Build(canvas, this);
            lunaDay = Add<LunaDayGame>(); lunaDay.Build(canvas, this);
            letter = Add<LetterGame>(); letter.Build(canvas, this);
            furniture = Add<FurnitureGame>(); furniture.Build(canvas, this);
            alphabet = Add<AlphabetGame>(); alphabet.Build(canvas, this);
            dice = Add<DiceGame>(); dice.Build(canvas, this);
            cards = Add<CardGame>(); cards.Build(canvas, this);
            expansionWindows = new GameWindow[] { crier, clock, kitchen, apothecary, tailor, mural, haggle, gym, detective, library, wordle, lunaDay, letter, furniture, dice, cards, alphabet };
            farm = Add<Farm>(); farm.Build(Map, world, watering);
            options = Add<OptionsWindow>(); options.Build(canvas);
            menu = Add<GameMenu>(); menu.Build(canvas, this, options);
            fade = UIFactory.Img("Fade", canvas, Vector2.zero, new Vector2(2000, 2000), new Color(0, 0, 0, 0));

            GameState.InventoryChanged += RefreshPlayerLook;
            RefreshPlayerLook();
            UpdateArea(true);
            FollowPlayer();
            string playerName = PlayerProfile.Current.playerName;
            dialogue.Show("", "¡Hola, " + playerName + "! Bienvenido a " + GameConfig.TownName + ".",
                "Hello, " + playerName + "! Welcome to " + GameConfig.TownName + ".");
            Quests.Migrate();                   // old saves: the redone early quests are offered again
            Quests.StartAutomatic();            // the first quest begins when you arrive
        }

        T Add<T>() where T : Component => gameObject.AddComponent<T>();

        void OnDestroy()
        {
            GameState.InventoryChanged -= RefreshPlayerLook;
            if (cursorNormal != null) Cursor.SetCursor(cursorNormal, new Vector2(1, 1), CursorMode.Auto);
        }

        // ------------------------------------------------------------ setup

        void SpawnPlayer()
        {
            var start = Map.Find('P');
            var tile = start.Count > 0 ? start[0] : new Vector2Int(Map.Width / 2, Map.Height / 2);
            Map.Set(tile, ':');
            spawnPoint = VillageMap.Center(tile);

            var go = new GameObject("Player");
            go.transform.SetParent(transform, false);
            go.transform.position = spawnPoint;
            playerSprite = go.AddComponent<CharacterSprite>();
            playerSprite.Build(PlayerProfile.Current.appearance, CharacterLayers.FromEquipment());
            player = go.AddComponent<PlayerController>();
            player.Init(this, playerSprite);

            // continue from where you were when you last saved
            var data = GameState.Data;
            var saved = new Vector2(data.posX, data.posY);
            if (data.hasPosition && player.Free(saved))
            {
                go.transform.position = saved;
                playerSprite.Face(Mathf.Clamp(data.facing, 0, 3));
            }
        }

        /// <summary>Hat/cloak you wear appear on your character, and your chosen pet follows you.</summary>
        void RefreshPlayerLook()
        {
            if (playerSprite == null) return;
            playerSprite.SetAccessories(CharacterLayers.FromEquipment());
            if (hud != null) hud.RefreshPortrait();
            string wanted = GameState.Has(GameState.Data.pet) ? GameState.Data.pet : "";
            if (wanted == petShown) return;
            if (pet != null) Destroy(pet.gameObject);
            pet = string.IsNullOrEmpty(wanted) ? null : PetFollower.Spawn(transform, player.transform, wanted);
            petShown = wanted;
        }

        void SpawnCreatures(Transform parent)
        {
            if (layout.spawns == null) return;
            foreach (var s in layout.spawns)
            {
                var at = VillageMap.Center(new Vector2Int(s.x, s.y));
                if (s.kind == "wolf" || s.kind == "wilddog") Mobs.Add(Mob.Spawn(this, parent, s.kind, at, s.level));
                else Wanderer.Spawn(this, parent, s.kind, at, s.room ? 1.5f : s.kind == "chicken" ? 1.8f : 3f);
            }
        }

        static CharacterAppearance Look(int skin, int hairStyle, int hairColor, int shirt, int pants)
        {
            return new CharacterAppearance { skin = skin, hairStyle = hairStyle, hairColor = hairColor, shirt = shirt, pants = pants };
        }

        static Accessory Acc(string kind, byte r, byte g, byte b) => new Accessory(kind, new Color32(r, g, b, 255));

        static Line L(string who, string es, string en) => new Line(who, es, en);

        void SpawnPeople()
        {
            string money = GameConfig.CurrencyName;
            AddVillager('1', "Abuela Rosa", "la abuela", "Grandmother", Look(2, 5, 5, 7, 2), new[] { Acc("shawl", 176, 40, 50), Acc("skirt", 52, 46, 54) },
                L("Abuela Rosa", "¡Hola, cariño! Bienvenido a Valdeluz.", "Hello, dear! Welcome to Valdeluz."),
                L("Abuela Rosa", "Puedes entrar en las tiendas. ¡Prueba la panadería!", "You can go inside the shops. Try the bakery!"),
                L("Abuela Rosa", "Si tienes hambre, come algo de tu mochila.", "If you are hungry, eat something from your bag."));
            AddVillager('2', "Mateo", "el pescador", "Fisherman", Look(3, 0, 0, 1, 1), new[] { Acc("hat", 200, 168, 108), Acc("beard", 74, 50, 36) },
                L("Mateo", "Buenos días. Soy Mateo, el pescador.", "Good morning. I am Mateo, the fisherman."),
                L("Mateo", "Necesitas una caña de pescar para pescar.", "You need a fishing rod to fish."),
                L("Mateo", "Compra una en la tienda de pesca de Marina, al norte del estanque.", "Buy one at Marina's fishing shop, north of the pond."),
                L("Mateo", "Cuando el corcho se hunda, ¡tira rápido!", "When the bobber sinks, strike fast!"));
            AddVillager('3', "Luna", "la niña", "Girl", Look(0, 3, 3, 4, 0), new[] { Acc("skirt", 196, 60, 76) },
                L("Luna", "¡Me encantan los caramelos!", "I love sweets!"),
                L("Luna", "¿Has visto los gatos del pueblo? ¡Son muy simpáticos!", "Have you seen the village cats? They are very friendly!"),
                L("Luna", "¿Jugamos a las parejas?", "Shall we play pairs?"));
            AddVillager('4', "Don Felipe", "el arquero", "Archer", Look(4, 4, 4, 2, 1), new[] { Acc("cloak", 60, 100, 64), Acc("beard", 172, 172, 178), Acc("hat", 50, 46, 52) },
                L("Don Felipe", "Soy Don Felipe, el maestro de tiro con arco.", "I am Don Felipe, the archery master."),
                L("Don Felipe", "Dispara a la palabra correcta.", "Shoot the correct word."));
            AddVillager('5', "Sabia", "la sabia", "Wise Woman", Look(1, 1, 5, 5, 5), new[] { Acc("cloak", 90, 50, 140), Acc("skirt", 110, 70, 160) },
                L("Sabia", "Las runas de la fuente guardan el poder de las palabras.", "The fountain's runes hold the power of words."),
                L("Sabia", "Mira el tablón de lecciones para elegir qué aprender.", "Look at the lesson board to choose what to learn."),
                L("Sabia", "Aprende palabras y ganarás " + money + ".", "Learn words and you will earn " + money + "."));
            AddVillager('%', "Tomás", "el leñador", "Woodcutter", Look(3, 0, 3, 0, 1), new[] { Acc("beard", 150, 70, 40) },
                L("Tomás", "Soy Tomás, el leñador. Corto madera en el bosque.", "I'm Tomás, the woodcutter. I cut wood in the forest."),
                L("Tomás", "Con un hacha cortas los árboles mucho más rápido.", "With an axe you cut trees much faster."),
                L("Tomás", "¡Cuidado! Hay lobos al otro lado del río.", "Careful! There are wolves across the river."),
                L("Tomás", "¿Jugamos a El intruso? Busca la palabra que no pertenece.", "Shall we play The Odd One Out? Find the word that doesn't belong."));
            AddVillager('&', "Juana", "la granjera", "Farmer", Look(1, 1, 2, 3, 3), new[] { Acc("hat", 200, 168, 108), Acc("skirt", 110, 80, 60) },
                L("Juana", "Esta es mi granja. Cultivo trigo, coles y tomates.", "This is my farm. I grow wheat, cabbages and tomatoes."),
                L("Juana", "Las gallinas ponen huevos. ¡Busca en el gallinero!", "The hens lay eggs. Look in the chicken coop!"));
            // shopkeepers, inside their shops
            AddVillager('6', "Carmen", "la panadera", "Baker", Look(1, 5, 1, 4, 3), new[] { Acc("apron", 240, 236, 226) },
                L("Carmen", "¡Buenos días! Tenemos pan recién hecho.", "Good morning! We have freshly baked bread."));
            AddVillager('7', "Paco", "el dulcero", "Sweet Seller", Look(2, 0, 2, 0, 0), new[] { Acc("apron", 240, 170, 200) },
                L("Paco", "¡Hola! ¿Te gustan los dulces?", "Hi! Do you like sweets?"));
            AddVillager('8', "Doña Elena", "la tendera", "Shopkeeper", Look(0, 1, 4, 5, 5), new[] { Acc("shawl", 70, 110, 170), Acc("skirt", 60, 54, 70) },
                L("Doña Elena", "Bienvenido a la tienda. Tenemos de todo.", "Welcome to the shop. We have a bit of everything."));
            AddVillager('9', "Rodrigo", "el armero", "Weaponsmith", Look(3, 4, 0, 7, 2), new[] { Acc("apron", 120, 80, 50), Acc("beard", 50, 36, 30) },
                L("Rodrigo", "Aquí tienes las mejores armas del pueblo.", "Here are the best weapons in the village."));
            AddVillager('@', "Bruno", "el herrero", "Blacksmith", Look(4, 4, 0, 7, 1), new[] { Acc("apron", 90, 60, 40), Acc("beard", 40, 30, 26) },
                L("Bruno", "Soy el herrero. Hago armaduras de hierro.", "I am the blacksmith. I make iron armour."));
            AddVillager('$', "Lucía", "la cuidadora", "Animal Keeper", Look(2, 3, 1, 2, 1), new Accessory[0],
                L("Lucía", "¡Hola! Todos estos animales buscan un hogar.", "Hello! All these animals are looking for a home."));
            AddVillager('*', "Don Ramón", "el semillero", "Seed Seller", Look(4, 4, 5, 2, 1), new[] { Acc("hat", 200, 168, 108), Acc("apron", 110, 150, 70) },
                L("Don Ramón", "Planta las semillas en tu huerto y riégalas.", "Plant the seeds in your patch and water them."),
                L("Don Ramón", "La aceituna tarda mucho, pero se vende muy cara.", "Olives take a long time, but they sell for a lot."));
            AddVillager('/', "Marta", "la vendedora de música", "Music Seller", Look(1, 1, 6, 5, 2), new[] { Acc("skirt", 90, 60, 120) },
                L("Marta", "¿Buscas un instrumento? ¡Tenemos de todo!", "Looking for an instrument? We have everything!"));
            AddVillager('!', "Profesora Isabel", "la profesora de música", "Music Teacher", Look(0, 5, 1, 1, 2), new[] { Acc("shawl", 60, 80, 150), Acc("skirt", 50, 50, 70) },
                L("Profesora Isabel", "¡Bienvenido a la escuela de música!", "Welcome to the music school!"),
                L("Profesora Isabel", "Forma el verso con las palabras y la música sonará.", "Build the verse with the words and the music will play."));
            AddVillager('ĥ', "Don Ernesto", "el minero", "Miner", Look(3, 4, 4, 7, 2), new[] { Acc("hat", 230, 190, 60), Acc("beard", 90, 80, 76) },
                L("Don Ernesto", "¡Buenas! Esta es la mina. Dentro hay rocas, minerales y gemas.", "Hello! This is the mine. Inside there are rocks, ores and gems."),
                L("Don Ernesto", "Para picar, deletrea las palabras. ¡Y a veces se encuentran reliquias antiguas!", "To mine, spell the words. And sometimes you find ancient relics!"),
                L("Don Ernesto", "¿Quieres un pico?", "Want a pickaxe?"));
            AddVillager('μ', "Sera y Estela", "las gemelas", "The Twins", Look(1, 3, 2, 1, 0), new[] { Acc("skirt", 70, 120, 200) },
                L("Sera", "Yo soy Sera: digo cómo SON las cosas.", "I am Sera: I say what things ARE."),
                L("Sera", "Mi gemela Estela dice cómo ESTÁN. ¿Sabes cuál usar?", "My twin Estela says how they are right now. Do you know which to use?"));
            AddVillager('ν', "Don Cortés", "el maestro de cortesía", "Master of Manners", Look(0, 0, 5, 7, 2), new[] { Acc("hat", 40, 40, 50), Acc("beard", 220, 220, 226), Acc("cloak", 110, 40, 50) },
                L("Don Cortés", "Con los amigos, tú. Con los mayores, usted.", "With friends, tú. With elders, usted."),
                L("Don Cortés", "Llegan diez visitas. ¡Salúdalas bien!", "Ten visitors are coming. Greet them properly!"));
            AddVillager('ο', "Doña Lola", "la tabernera", "Tavern Keeper", Look(2, 5, 3, 0, 5), new[] { Acc("apron", 240, 236, 226), Acc("skirt", 120, 50, 60) },
                L("Doña Lola", "¡Bienvenido a la taberna! Hoy hay bingo.", "Welcome to the tavern! There's bingo today."),
                L("Doña Lola", "Yo canto los números. Tú los marcas en tu cartón.", "I call the numbers. You mark them on your card."));
            foreach (var spec in Specialists.All)
            {
                var worn = new List<Accessory>();
                foreach (var (kind, r, g, b) in spec.worn) worn.Add(Acc(kind, r, g, b));
                AddVillager(spec.marker, spec.name, spec.roleEs, spec.roleEn, Look(spec.skin, spec.hairStyle, spec.hairColor, spec.shirt, spec.pants),
                    worn.ToArray(), L(spec.name, spec.greetEs, spec.greetEn));
            }
            AddVillager('§', "Marina", "la pescadera", "Fishmonger", Look(2, 1, 1, 1, 0), new[] { Acc("hat", 150, 160, 106), Acc("apron", 70, 120, 160) },
                L("Marina", "¡Hola! Tengo cañas, cebos y pescado fresco.", "Hello! I have rods, bait and fresh fish."),
                L("Marina", "Con mejor caña y mejor cebo, pescas peces más raros.", "With a better rod and better bait you catch rarer fish."));
            AddVillager('Ø', "Doña Runa", "la encantadora", "Enchantress", Look(1, 1, 7, 5, 2), new[] { Acc("cloak", 50, 70, 140), Acc("hat", 40, 50, 110), Acc("skirt", 60, 60, 120) },
                L("Doña Runa", "Bienvenido a la torre rúnica.", "Welcome to the Rune Tower."),
                L("Doña Runa", "Con Lexa, las runas encantan tus armas y armaduras.", "With Lexa, the runes enchant your weapons and armour."));

            // ---- the expansion: new buildings and the people in them
            AddVillager('κ', "Maese Segundo", "el relojero", "Clockmaker", Look(4, 0, 5, 7, 2), new[] { Acc("beard", 210, 210, 216), Acc("apron", 90, 70, 60) },
                L("Maese Segundo", "Tic, tac... ¡Hola! Cuido el reloj de la plaza.", "Tick, tock... Hello! I look after the plaza clock."),
                L("Maese Segundo", "Te digo una hora y tú mueves las agujas. ¿Vale?", "I say a time and you move the hands. OK?"));
            AddVillager('τ', "Don Pregón", "el pregonero", "Town Crier", Look(3, 0, 1, 5, 1), new[] { Acc("hat", 160, 40, 50), Acc("cloak", 160, 40, 50) },
                L("Don Pregón", "¡Oíd, oíd! ¡Noticias del pueblo!", "Hear ye, hear ye! Village news!"),
                L("Don Pregón", "Escucha bien, porque solo lo digo una vez.", "Listen carefully, because I only say it once."));
            AddVillager('π', "Tío Trapos", "el buhonero", "Pedlar", Look(2, 4, 0, 0, 2), new[] { Acc("hat", 110, 80, 50), Acc("beard", 60, 44, 36) },
                L("Tío Trapos", "¡Cosas raras, cosas únicas! Pero aquí se regatea.", "Rare things, unique things! But here we haggle."));
            AddVillager('ω', "Maestro Pincel", "el pintor", "Painter", Look(1, 2, 3, 6, 4), new[] { Acc("hat", 200, 60, 70), Acc("apron", 230, 220, 200) },
                L("Maestro Pincel", "Este muro necesita color. ¿Me ayudas a pintarlo?", "This wall needs colour. Will you help me paint it?"));
            AddVillager('ϒ', "Doña Carta", "la cartera", "Postmistress", Look(0, 1, 2, 2, 1), new[] { Acc("hat", 60, 90, 160), Acc("skirt", 60, 90, 160) },
                L("Doña Carta", "Correos, ¡buenos días! Siempre hay cartas que repartir.", "Post office, good morning! There are always letters to deliver."));
            AddVillager('ϕ', "Don Remedio", "el boticario", "Apothecary", Look(0, 4, 4, 1, 2), new[] { Acc("apron", 240, 240, 236), Acc("beard", 150, 150, 156) },
                L("Don Remedio", "¿Qué le duele? Aquí tenemos remedio para todo.", "What hurts? We have a remedy for everything here."));
            AddVillager('ϖ', "Doña Aguja", "la modista", "Dressmaker", Look(1, 5, 0, 4, 5), new[] { Acc("shawl", 200, 120, 160), Acc("skirt", 90, 60, 110) },
                L("Doña Aguja", "Cada cliente quiere un color. ¡Y el color tiene que concordar!", "Every customer wants a colour. And the colour has to agree!"));
            AddVillager('ϗ', "Doña Flora", "la bibliotecaria", "Librarian", Look(2, 1, 5, 3, 5), new[] { Acc("shawl", 120, 150, 90), Acc("skirt", 70, 90, 60) },
                L("Doña Flora", "Shhh... Aquí están todos los cuentos del valle.", "Shhh... Every tale of the valley is here."));
            AddVillager('ϙ', "Sargento Músculo", "el entrenador", "Trainer", Look(3, 0, 0, 6, 1), new Accessory[0],
                L("Sargento Músculo", "¡Uno, dos! ¡Uno, dos! ¿Vienes a entrenar?", "One, two! One, two! Here to train?"),
                L("Sargento Músculo", "Escucha la orden y reacciona. ¡Rápido!", "Hear the order and react. Fast!"));
            AddVillager('ϛ', "Inspectora Pista", "la detective", "Detective", Look(0, 2, 1, 7, 2), new[] { Acc("hat", 140, 104, 70), Acc("cloak", 140, 104, 70) },
                L("Inspectora Pista", "Tengo un caso nuevo. Pregunta a todos y busca la mentira.", "I have a new case. Question everyone and find the lie."));
            AddVillager('ϝ', "Doña Clara", "la alcaldesa", "Mayor", Look(1, 1, 5, 5, 5), new[] { Acc("shawl", 230, 190, 60), Acc("skirt", 110, 40, 50) },
                L("Doña Clara", "Bienvenido al ayuntamiento. Mira el tablón: siempre hay trabajo.", "Welcome to the town hall. Look at the board: there's always work."));
            AddVillager('ϟ', "Doña Sol", "la madre de Luna", "Luna's Mother", Look(0, 3, 3, 3, 5), new[] { Acc("apron", 240, 200, 210) },
                L("Doña Sol", "¡Hola! Luna habla mucho de ti.", "Hello! Luna talks about you a lot."),
                L("Doña Sol", "¿Me ayudas a ordenar el día de Luna en el calendario?", "Will you help me put Luna's day in order on the calendar?"));
            AddVillager('ρ', "Paquita", "la jugadora de dados", "Dice Player", Look(2, 3, 2, 2, 0), new[] { Acc("shawl", 200, 150, 60) },
                L("Paquita", "¿Una partida de dados mentirosos? ¡Yo nunca miento! Bueno... casi nunca.", "A game of liar's dice? I never lie! Well... almost never."));
            AddVillager('σ', "Don Naipe", "el jugador de cartas", "Card Player", Look(4, 4, 4, 5, 2), new[] { Acc("hat", 40, 40, 50), Acc("beard", 60, 50, 46) },
                L("Don Naipe", "Las palabras son cartas. Las cartas son poder. ¿Jugamos?", "Words are cards. Cards are power. Shall we play?"));
            AddVillager('ψ', "Don Serrucho", "el carpintero", "Carpenter", Look(3, 4, 2, 0, 1), new[] { Acc("apron", 160, 120, 70), Acc("beard", 120, 80, 50) },
                L("Don Serrucho", "Madera buena, muebles buenos. ¿Qué necesitas?", "Good wood, good furniture. What do you need?"));
        }

        // ------------------------------------------------------------ the expansion's activities

        void Choose(char who, params (string es, string en, System.Action act)[] options) => choice.Show(NameOf(who), options);

        /// <summary>Starts an expansion activity for a villager or object. Returns false if this letter has none.</summary>
        bool StartActivity(char what, Villager villager)
        {
            void Then(System.Action act) { if (villager != null) dialogue.Show(villager.Lines, act); else act(); }
            if (WorldGameRunning && "3ϒ".IndexOf(what) >= 0) { GameState.Say("Ya estás jugando. ¡Termina primero!"); return true; }
            switch (what)
            {
                case '1':
                    Then(() => Choose('1', ("El abecedario y los sonidos", "The alphabet and its sounds", alphabet.Begin)));
                    return true;
                case '3':
                    Then(() => Choose('3', ("Las parejas", "Pairs", pairs.Begin), ("Simón dice", "Simon Says", simon.Begin), ("El escondite", "Hide and Seek", hide.Begin)));
                    return true;
                case '6':
                    Then(() => Choose('6', ("Comprar pan", "Buy bread", () => OpenRoomShop(false)), ("Cocinar conmigo", "Cook with me", kitchen.Begin)));
                    return true;
                case 'E':
                    if (area != null && area.key == "bakery") kitchen.Begin();
                    else dialogue.Show("", "¡Qué calor hace aquí!", "It's so hot in here!");
                    return true;
                case 'κ': case 'ч': Then(clock.Begin); return true;
                case 'τ': Then(crier.Begin); return true;
                case 'π': Then(haggle.Begin); return true;
                case 'ω': case 'ш': Then(mural.Begin); return true;
                case 'ϒ':
                    Then(() => Choose('ϒ', ("Repartir cartas", "Deliver letters", post.Begin), ("Contestar una carta", "Answer a letter", letter.Begin)));
                    return true;
                case 'П': letter.Begin(); return true;
                case 'ϕ':
                    Then(() => Choose('ϕ', ("Atender pacientes", "See patients", apothecary.Begin),
                        ("Comprar pociones", "Buy potions", () => shop.Show("La botica", "The Apothecary", ItemDatabase.Apothecary, null))));
                    return true;
                case 'ϖ': case 'Ф': Then(tailor.Begin); return true;
                case 'ϗ':
                    Then(() => Choose('ϗ', ("Leer un cuento", "Read a tale", library.Begin), ("La palabra del día", "Word of the day", wordle.Begin)));
                    return true;
                case 'Э': wordle.Begin(); return true;
                case 'ϙ': case 'Я': Then(gym.Begin); return true;
                case 'ϛ': Then(detective.Begin); return true;
                case 'ϝ': case 'Ю': Then(ShowBoard); return true;
                case 'ϟ': case 'Щ': Then(lunaDay.Begin); return true;
                case 'ρ': Then(dice.Begin); return true;
                case 'σ': Then(cards.Begin); return true;
                case 'Ш':
                    Choose('Ш', ("Dados mentirosos (Paquita)", "Liar's dice (Paquita)", dice.Begin), ("Baraja de runas (Don Naipe)", "Rune cards (Don Naipe)", cards.Begin));
                    return true;
                case 'ψ':
                    Then(() => Choose('ψ', ("Amueblar la casa", "Furnish the house", furniture.Begin), ("Comprar herramientas", "Buy tools", () => OpenRoomShop(false))));
                    return true;
                case 'Ц': furniture.Begin(); return true;
            }
            return false;
        }

        /// <summary>The town hall board: today's daily quests.</summary>
        void ShowBoard()
        {
            var daily = Quests.Dailies();
            var options = new List<(string, string, System.Action)>();
            foreach (var q in daily)
            {
                var quest = q;
                bool done = GameState.Data.dailyDone.Contains(q.id);
                bool active = Quests.Active(q.id) != null;
                string state = done ? "  ✔" : active ? "  (en curso)" : "";
                options.Add((q.es + state, q.en, () => { if (!done && !active) questOffer.Show(quest, false); }));
            }
            choice.Show("El tablón: misiones de hoy", options.ToArray());
        }

        void AddVillager(char marker, string villagerName, string role, string roleEnglish, CharacterAppearance look,
            Accessory[] worn, params Line[] lines)
        {
            var tiles = Map.Find(marker);
            if (tiles.Count == 0) return;
            var go = new GameObject(villagerName);
            go.transform.SetParent(transform, false);
            go.transform.position = VillageMap.Center(tiles[0]) + new Vector2(0, -0.2f);
            var sprite = go.AddComponent<CharacterSprite>();
            sprite.Build(look, new List<Accessory>(worn));
            villagers[marker] = new Villager { Name = villagerName, Role = role, RoleEnglish = roleEnglish, Lines = new List<Line>(lines), Sprite = sprite };
        }

        int VillageWidth => layout.areas != null && layout.areas.Length > 0 ? layout.areas[0].w : 112;

        /// <summary>Icons on the minimap: shops, the pond, the archery range, the fountain, wolves, villagers.</summary>
        List<(Vector2Int, string)> MapPlaces()
        {
            var icons = new Dictionary<char, string>
            {
                { 'B', "Art/Icons/food_bread" }, { 'C', "Art/Icons/food_candy" }, { 'S', "Art/Icons/item_rod" },
                { 'W', "Art/Icons/item_sword" }, { 'M', "Art/Icons/pet_dog" }, { 'H', "Art/UI/hp_heart" },
                { '^', "Art/Icons/gear_helmet" }, { 'n', "Art/UI/page" }, { 'o', "Art/Icons/food_egg" },
                { 'Ð', "Art/Bosses/guardian" }, { ']', "Art/Icons/seed_tomato" }, { ')', "Art/Icons/item_guitar" }, { '\'', "Art/Icons/item_flute" }, { 'Þ', "Art/Icons/spell_lightning" }, { 'Œ', "Art/Icons/item_rod" }, { 'Ŭ', "Art/Icons/item_pickaxe" }, { 'Λ', "Art/Icons/item_book" }, { 'Ψ', "Art/Icons/crop_wheat" },
            };
            var list = new List<(Vector2Int, string)>();
            foreach (var kv in icons)
            {
                var found = Map.Find(kv.Key);
                if (found.Count > 0 && found[0].x < VillageWidth) list.Add((found[0], kv.Value));
            }
            var fountain = Map.Find('R');
            if (fountain.Count > 0) list.Add((fountain[0] + new Vector2Int(1, 0), "Art/UI/mana_drop"));
            var targets = Map.Find('A');
            if (targets.Count > 0) list.Add((targets[targets.Count / 2] + new Vector2Int(0, 2), "Art/UI/target"));
            var water = Map.Find('F');
            if (water.Count > 0) list.Add((water[water.Count / 2], "Art/Icons/food_fish"));
            if (layout.spawns != null)
                foreach (var s in layout.spawns)
                    if (s.kind == "wolf") list.Add((new Vector2Int(s.x, s.y), "Art/Mobs/wolf_0"));
            foreach (var marker in villagers.Keys)
            {
                var t = Map.Find(marker)[0];
                if (t.x < VillageWidth) list.Add((t, "Art/UI/map_dot"));
            }
            return list;
        }

        // ------------------------------------------------------------ every frame

        // ------------------------------------------------------------ the dotted quest path on the maps

        /// <summary>Village tiles from you to where your newest quest wants you to go (empty = nowhere to show).
        /// Drawn as a dotted line on the minimap and the big map. <see cref="QuestRouteVersion"/> changes when it does.</summary>
        public List<Vector2Int> QuestRoute { get; } = new List<Vector2Int>();
        public int QuestRouteVersion { get; private set; }
        /// <summary>People with a quest for you (!) or one to hand in (?), as village tiles (a building's door if they're inside).</summary>
        public List<(Vector2Int tile, char mark)> QuestMarkers { get; } = new List<(Vector2Int, char)>();
        float routeTimer;
        Vector2Int routeFrom = new Vector2Int(-1, -1), routeTo = new Vector2Int(-1, -1);
        readonly Dictionary<char, List<Vector2Int>> findCache = new Dictionary<char, List<Vector2Int>>();

        // which person or thing (map letters / villager markers) runs each activity
        static readonly Dictionary<string, string> ActivityAt = new Dictionary<string, string>
        {
            { "archery", "4A" }, { "forge", "U" }, { "articles", "x" }, { "harvestgame", "Ψ" }, { "pairs", "3" }, { "simon", "3" },
            { "hide", "3" }, { "serestar", "μ" }, { "serestarstreak", "μ" }, { "courtesy", "ν" }, { "bingo", "ο" }, { "intruso", "%" },
            { "music", "!ñ" }, { "clock", "κч" }, { "crier", "τ" }, { "haggle", "π" }, { "mural", "ωш" }, { "post", "ϒ" },
            { "letter", "ϒП" }, { "apothecary", "ϕ" }, { "tailor", "ϖФ" }, { "library", "ϗ" }, { "wordle", "ϗЭ" }, { "gym", "ϙЯ" },
            { "detective", "ϛ" }, { "lunaday", "ϟЩ" }, { "dice", "ρШ" }, { "cards", "σШ" }, { "furniture", "ψЦ" }, { "kitchen", "6E" },
            { "fishing", "Œ" }, { "mining", "Ŭ" },
        };

        void UpdateQuestRoute()
        {
            routeTimer -= Time.unscaledDeltaTime;
            if (routeTimer > 0) return;
            routeTimer = 0.4f;
            QuestMarkers.Clear();
            foreach (var kv in villagers)
            {
                char m = Quests.Marker(kv.Key);
                if ((m != '!' && m != '?') || kv.Value.Sprite == null || !kv.Value.Sprite.gameObject.activeInHierarchy) continue;
                var at = ToVillage(VillageMap.TileAt(kv.Value.Sprite.transform.position));
                if (at != null) QuestMarkers.Add((at.Value, m));
            }
            var from = ToVillage(VillageMap.TileAt(player.transform.position));
            var to = from == null ? null : QuestTarget(from.Value);
            if (from == null || to == null || Vector2Int.Distance(from.Value, to.Value) < 2.5f)
            {
                if (QuestRoute.Count > 0) { QuestRoute.Clear(); QuestRouteVersion++; }
                routeFrom = routeTo = new Vector2Int(-1, -1);
                return;
            }
            if (from.Value == routeFrom && to.Value == routeTo) return;
            routeFrom = from.Value;
            routeTo = to.Value;
            FindRoute(routeFrom, routeTo, QuestRoute);
            QuestRouteVersion++;
        }

        /// <summary>The newest quest that has somewhere to go: hand-in person when it's done, otherwise
        /// the next objective's person / building / place. Objectives with no place (read 5 things) have no line.</summary>
        Vector2Int? QuestTarget(Vector2Int from)
        {
            var list = GameState.Data.quests;
            for (int k = list.Count - 1; k >= 0; k--)
            {
                var st = list[k];
                var q = Quests.Get(st.id);
                if (q == null) continue;
                if (Quests.Complete(q))
                {
                    if (q.turnIn == '\0') continue;
                    var hand = Nearest(q.turnIn.ToString(), from);
                    if (hand != null) return hand;
                    continue;
                }
                for (int i = 0; i < q.objectives.Length; i++)
                {
                    var o = q.objectives[i];
                    if ((i < st.progress.Count ? st.progress[i] : 0) >= o.count) continue;
                    if (o.type == "go" && Quests.Places.TryGetValue(o.arg, out var place)) return new Vector2Int(place.x, place.y);
                    if (o.type == "enter" && layout.areas != null)
                    {
                        var a = System.Array.Find(layout.areas, x => x.key == o.arg);
                        if (a != null) { var door = ToVillage(new Vector2Int(a.x + a.w / 2, a.y + a.h / 2)); if (door != null) return door; }
                        continue;
                    }
                    var at = Nearest(WhereIs(o), from);
                    if (at != null) return at;
                }
            }
            // nothing to do yet: lead to the nearest person with a new quest (!)
            Vector2Int? best = null;
            foreach (var (tile, mark) in QuestMarkers)
                if (mark == '!' && (best == null || (tile - from).sqrMagnitude < (best.Value - from).sqrMagnitude)) best = tile;
            return best;
        }

        static string WhereIs(Quests.Objective o)
        {
            switch (o.type)
            {
                case "score": case "play": case "win": return ActivityAt.TryGetValue(o.arg, out var s) ? s : null;
                case "touch": case "convo": case "talk": return string.IsNullOrEmpty(o.arg) || o.arg == "*" ? null : o.arg;
                case "tale": return "ϗ";
                case "wordle": return "ϗЭ";
                case "letter": return "ϒП";
                case "case": return "ϛ";
                case "cook": return "6E";
                case "dicewin": return "ρШ";
                case "cardwin": return "σШ";
                case "mine": return "Ŭ";
                case "catch": case "catchrarity": return "Œ";
                case "boss": return "Ð";
                case "lessonpick": return "n";
                case "enchant": return "ø";
                case "buy":
                    if (o.arg.StartsWith("bread")) return "B";
                    if (o.arg.StartsWith("pet")) return "M";
                    if (o.arg.StartsWith("pickaxe")) return "Ŭ";
                    if (o.arg.StartsWith("rod")) return "Œ";
                    if (o.arg.StartsWith("seed")) return "]";
                    return null;
                default: return null;
            }
        }

        /// <summary>The closest village tile (from where you are) of any of these villagers / map letters.</summary>
        Vector2Int? Nearest(string letters, Vector2Int from)
        {
            if (string.IsNullOrEmpty(letters)) return null;
            Vector2Int? best = null;
            float bestD = float.MaxValue;
            void Try(Vector2Int tile)
            {
                var v = ToVillage(tile);
                if (v == null) return;
                float d = (v.Value - from).sqrMagnitude;
                if (d < bestD) { bestD = d; best = v; }
            }
            foreach (char c in letters)
            {
                if (villagers.TryGetValue(c, out var person) && person.Sprite != null && person.Sprite.gameObject.activeInHierarchy)
                    Try(VillageMap.TileAt(person.Sprite.transform.position));
                if (!findCache.TryGetValue(c, out var tiles)) findCache[c] = tiles = Map.Find(c);
                foreach (var t in tiles) Try(t);
            }
            return best;
        }

        /// <summary>A tile in the village stays as it is; a tile inside a building becomes that building's door.</summary>
        Vector2Int? ToVillage(Vector2Int tile)
        {
            if (layout.areas == null || layout.areas.Length == 0) return tile;
            var village = layout.areas[0];
            for (int hop = 0; hop < 5; hop++)
            {
                if (village.Contains(tile)) return tile;
                Area inside = null;
                foreach (var a in layout.areas) if (a != village && a.Contains(tile)) { inside = a; break; }
                if (inside == null || layout.portals == null) return null;
                Portal way = null;
                foreach (var p in layout.portals)
                    if (inside.Contains(new Vector2Int(p.tx, p.ty)) && !inside.Contains(new Vector2Int(p.x, p.y))) { way = p; break; }
                if (way == null) return null;
                tile = new Vector2Int(way.x, way.y);
            }
            return null;
        }

        /// <summary>A walking route (breadth-first over walkable tiles). If there is none, a straight line.</summary>
        void FindRoute(Vector2Int from, Vector2Int to, List<Vector2Int> route)
        {
            route.Clear();
            var village = layout.areas != null && layout.areas.Length > 0 ? layout.areas[0] : new Area { w = Map.Width, h = Map.Height };
            var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(from);
            cameFrom[from] = from;
            Vector2Int[] steps = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };
            bool found = false;
            Vector2Int end = from;
            while (queue.Count > 0 && cameFrom.Count < 30000)
            {
                var c = queue.Dequeue();
                if (Mathf.Abs(c.x - to.x) + Mathf.Abs(c.y - to.y) <= 1) { found = true; end = c; break; }
                foreach (var s in steps)
                {
                    var n = c + s;
                    if (cameFrom.ContainsKey(n) || !village.Contains(n) || !Map.Walkable(n)) continue;
                    cameFrom[n] = c;
                    queue.Enqueue(n);
                }
            }
            if (!found) { route.Add(from); route.Add(to); return; }
            route.Add(to);
            for (var c = end; ; c = cameFrom[c]) { route.Add(c); if (c == from) break; }
            route.Reverse();
        }

        void Update()
        {
            var stats = GameState.Data.stats;
            UpdateQuestRoute();

            hungerTimer += Time.deltaTime * (player.Running ? 2f : 1f);     // running makes you hungry faster
            if (hungerTimer >= 8f) { hungerTimer = 0; stats.GetHungrier(1); }
            manaTimer += Time.deltaTime;
            if (manaTimer >= 20f) { manaTimer = 0; stats.RestoreMana(1); }
            attackCooldown -= Time.deltaTime;
            portalCooldown -= Time.deltaTime;
            eggTimer -= Time.deltaTime;
            autosaveTimer += Time.unscaledDeltaTime;
            if (autosaveTimer >= 30f) { autosaveTimer = 0; SaveProgress(); }
            UpdateFade();
            UpdateArea(false);

            UpdateQuestMarkers();
            if (Busy)
            {
                hud.SetPrompt(null);
                SetFist(false);
                return;
            }

            if (stats.IsDown)
            {
                Faint();
                return;
            }

            // zoom with the mouse wheel
            float scroll = Input.mouseScrollDelta.y;
            if (scroll != 0 && !PointerOverUI()) cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - scroll * 0.6f, 3f, 9f);

            // stepping onto a doormat takes you outside
            var feetTile = VillageMap.TileAt(player.transform.position);
            if (Map.At(feetTile) == 'X' && portals.TryGetValue(feetTile, out var exit) && portalCooldown <= 0)
            {
                Teleport(exit);
                return;
            }

            Vector2 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
            bool overUI = PointerOverUI();
            SetFist(!overUI && (MobAt(mouse) != null || TreeAt(mouse) != null));

            char facing = Map.At(player.FacingTile);
            hud.SetPrompt(sitting ? "Levantarse" : Describe(facing));

            for (int i = 0; i < 6; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i)) { CastSlot(i); return; }

            if (Input.GetKeyDown(KeyCode.Escape))
                OpenMenu();
            else if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                chat.Open();
            else if (Keybinds.Down(GameAction.Use))
                Interact(facing, player.FacingTile);
            else if (Keybinds.Down(GameAction.Backpack) && !bag.Open)
                bag.Toggle();
            else if (Keybinds.Down(GameAction.Profile) && !profile.Open)
                profile.Toggle();
            else if (Keybinds.Down(GameAction.Lessons) && !lessons.Open)
                lessons.Toggle();
            else if (Keybinds.Down(GameAction.Map) && !mapWindow.Open)
                mapWindow.Toggle();
            else if (Keybinds.Down(GameAction.Quests) && !questLog.Open)
                questLog.Toggle();
            else if (Keybinds.Down(GameAction.Spells) && !spellbook.Open)
                spellbook.Toggle();
            else if (Input.GetMouseButtonDown(1) && !overUI)
                RightClick(mouse);
            else if (Input.GetMouseButtonDown(0) && !overUI)
            {
                // a quick click does nothing; holding the button a moment shows what it is
                holding = true;
                holdStart = Time.unscaledTime;
                holdAt = mouse;
            }
            UpdateHoldToRead(mouse);
        }

        const float HoldToRead = 0.25f;     // seconds the left button must be held to read something
        bool holding;
        float holdStart;
        Vector2 holdAt;

        void UpdateHoldToRead(Vector2 mouse)
        {
            if (!holding) return;
            if (!Input.GetMouseButton(0))
            {
                holding = false;
                hud.HideWordLabel();         // a short click clears the old label
                return;
            }
            if (Vector2.Distance(mouse, holdAt) > 0.6f) { holding = false; return; }   // dragged away
            if (Time.unscaledTime - holdStart >= HoldToRead)
            {
                holding = false;
                Read(holdAt);
            }
        }

        void OpenMenu()
        {
            if (Busy) return;
            hud.HideWordLabel();
            bag.Close();
            profile.Close();
            controls.Close();
            lessons.Close();
            mapWindow.Close();
            closedFrame = -1;
            menu.Show();
        }

        void SetFist(bool on)
        {
            if (on == fistCursor) return;
            fistCursor = on;
            var tex = on ? cursorFist : cursorNormal;
            if (tex != null) Cursor.SetCursor(tex, on ? new Vector2(12, 12) : new Vector2(1, 1), CursorMode.Auto);
        }

        static bool PointerOverUI() => EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        void LateUpdate() => FollowPlayer();

        /// <summary>The camera follows you but never shows past the edge of the area you are in.</summary>
        void FollowPlayer()
        {
            float halfH = cam.orthographicSize, halfW = halfH * cam.aspect;
            var a = area ?? new Area { w = Map.Width, h = Map.Height };
            float x0 = a.x, x1 = a.x + a.w, y0 = -(a.y + a.h), y1 = -a.y;
            var p = player.transform.position;
            float x = x1 - x0 <= halfW * 2 ? (x0 + x1) / 2 : Mathf.Clamp(p.x, x0 + halfW, x1 - halfW);
            float y = y1 - y0 <= halfH * 2 ? (y0 + y1) / 2 : Mathf.Clamp(p.y + 0.8f, y0 + halfH, y1 - halfH);
            cam.transform.position = new Vector3(x, y, -10);
        }

        void UpdateArea(bool force)
        {
            if (layout.areas == null) return;
            var tile = VillageMap.TileAt(player.transform.position);
            if (!force && area != null && area.Contains(tile)) return;
            foreach (var a in layout.areas)
            {
                if (!a.Contains(tile)) continue;
                area = a;
                Quests.Count("enter", a.key);
                if (a.interior) Discover("area:" + a.key, a.es);
                hud?.SetArea(a);
                PlaceCurtains(a);
                return;
            }
        }

        /// <summary>Inside a building, black curtains hide everything around the room.</summary>
        void PlaceCurtains(Area a)
        {
            for (int i = 0; i < 4; i++)
            {
                if (curtains[i] == null)
                {
                    curtains[i] = new GameObject("Curtain").AddComponent<SpriteRenderer>();
                    curtains[i].transform.SetParent(transform, false);
                    curtains[i].sprite = WorldFx.Square;
                    curtains[i].color = Color.black;
                    curtains[i].sortingOrder = 29990;
                }
                curtains[i].enabled = a.interior;
            }
            if (!a.interior) return;
            const float big = 60;
            float x0 = a.x, x1 = a.x + a.w, y0 = -(a.y + a.h), y1 = -a.y, cx = (x0 + x1) / 2, cy = (y0 + y1) / 2;
            SetCurtain(curtains[0], new Vector2(x0 - big / 2, cy), new Vector2(big, big * 2));
            SetCurtain(curtains[1], new Vector2(x1 + big / 2, cy), new Vector2(big, big * 2));
            SetCurtain(curtains[2], new Vector2(cx, y1 + big / 2), new Vector2(a.w, big));
            SetCurtain(curtains[3], new Vector2(cx, y0 - big / 2), new Vector2(a.w, big));
        }

        static void SetCurtain(SpriteRenderer r, Vector2 pos, Vector2 size)
        {
            r.transform.position = pos;
            r.transform.localScale = new Vector3(size.x, size.y, 1);
        }

        // ------------------------------------------------------------ doors

        void Teleport(Portal p)
        {
            pendingPortal = p;
            fadeTimer = 0;
            portalCooldown = 0.8f;
            hud.HideWordLabel();
        }

        void UpdateFade()
        {
            if (fadeTimer < 0) return;
            fadeTimer += Time.unscaledDeltaTime;
            const float half = 0.18f;
            if (pendingPortal != null && fadeTimer >= half)
            {
                player.transform.position = VillageMap.Center(new Vector2Int(pendingPortal.tx, pendingPortal.ty));
                playerSprite.Face(pendingPortal.face);
                if (pet != null) pet.transform.position = player.transform.position + new Vector3(-0.8f, 0.45f, 0);
                pendingPortal = null;
                UpdateArea(true);
                FollowPlayer();
            }
            fade.color = new Color(0, 0, 0, fadeTimer < half ? fadeTimer / half : Mathf.Clamp01(2 - fadeTimer / half));
            if (fadeTimer >= half * 2)
            {
                fadeTimer = -1;
                fade.color = new Color(0, 0, 0, 0);
            }
        }

        void Faint()
        {
            var stats = GameState.Data.stats;
            int lost = stats.gold / 10;
            stats.AddGold(-lost);
            stats.Heal(stats.maxHp / 2);
            player.transform.position = spawnPoint;
            foreach (var m in Mobs) m.Calm();
            UpdateArea(true);
            dialogue.Show("", "Te desmayaste... Despiertas en la plaza. (-" + lost + " " + GameConfig.GoldName + ")",
                "You fainted and woke up in the town square.");
            GameState.Save();
        }

        // ------------------------------------------------------------ E: use

        string Describe(char what)
        {
            switch (what)
            {
                case 'B': return "Entrar en la panadería";
                case 'C': return "Entrar en la dulcería";
                case 'S': return "Entrar en la tienda";
                case 'W': return "Entrar en la armería";
                case '^': return "Entrar en la herrería";
                case 'M': return "Entrar en la tienda de mascotas";
                case 'H': return "Entrar en tu casa";
                case ']': return "Entrar en la semillería";
                case ')': return "Entrar en la tienda de música";
                case '\'': return "Entrar en la escuela de música";
                case 'ñ': return "Tocar el piano";
                case 'Ð': return "Entrar en la Ciudadela del Sol";
                case 'Þ': return "Entrar en la torre rúnica";
                case 'Œ': return "Entrar en la tienda de pesca";
                case 'Ŭ': return "Entrar en la mina";
                case 'ŕ': case 'Ř': case 'ř': return rocks.IsBroken(player.FacingTile, what) ? null : "Picar " + Mine.RockEs[(int)Mine.KindOf(what)];
                case 'ĉ': return "Mirar la vagoneta";
                case 'e': return "Sentarse en el banco";
                case 'U': return "Forjar verbos en el yunque";
                case 'x': return "Ordenar el puesto: ¿el o la?";
                case 'Ψ': return "Cosechar palabras";
                case 'ø': return "Encantar (el altar rúnico)";
                case 'ç': return "Abrir la puerta";
                case 'Ç': return "Cerrar la puerta";
                case '+': return farm.Describe(player.FacingTile);
                case 'D': return portals.ContainsKey(player.FacingTile) ? "Entrar en la casa de Luna" : "Llamar a la puerta";
                case '<': return "Entrar en el ayuntamiento";
                case 'I': return "Abrir la puerta";
                case 'Б': return "Entrar en correos";
                case 'Г': return "Entrar en la botica";
                case 'Д': return "Entrar en la modista";
                case 'Ж': return "Entrar en la biblioteca";
                case 'З': return "Entrar en el gimnasio";
                case 'И': return "Entrar en la carpintería";
                case 'ч': return "Mirar el reloj de la plaza";
                case 'ш': return "Pintar el mural";
                case 'П': return "Abrir el buzón";
                case 'Ф': return "Vestir el maniquí";
                case 'Э': return "La palabra del día";
                case 'Я': return "Entrenar con el saco";
                case 'Ю': return "Mirar el tablón de misiones";
                case 'Щ': return "Mirar el calendario de Luna";
                case 'Ш': return "Sentarse a jugar";
                case 'Ц': return "Usar el banco de trabajo";
                case 'E': return area != null && area.key == "bakery" ? "Cocinar en el horno" : "Mirar el horno";
                case '>': return "Entrar en la taberna";
                case 'Λ': return "Entrar en la academia";
                case 'Ω': return FloorNumber() > 0 ? "Desafiar a " + DungeonData.Floors[FloorNumber() - 1].es : null;
                case 'Ξ': return "Subir al siguiente piso";
                case 'A': return "Tiro con arco";
                case 'F': case 'V': return "Pescar";
                case 'R': return "Tocar la fuente rúnica";
                case 'K': case 'Q': return "Comprar";
                case 'J': return "Dormir";
                case 'n': return "Mirar las lecciones";
                case 'o': return "Buscar huevos";
                case 'g': return "Leer el letrero";
            }
            return villagers.TryGetValue(what, out var villager) ? "Hablar con " + villager.Name : null;
        }

        /// <summary>Opens the shop of the room you are in (after the shopkeeper says hello).</summary>
        void OpenRoomShop(bool greet)
        {
            if (area == null || string.IsNullOrEmpty(area.shop)) return;
            void open() => shop.Show(GameState.Capital(area.es), area.en, ItemDatabase.ForShop(area.shop), ItemDatabase.Sections(area.shop));
            if (greet && !string.IsNullOrEmpty(area.keeper) && villagers.TryGetValue(area.keeper[0], out var keeper))
            {
                keeper.Sprite.Face(0);
                dialogue.Show(keeper.Lines, open);
            }
            else open();
        }

        /// <summary>Does whatever the given map letter stands for. Public so tools/tests can trigger it.</summary>
        public void Interact(char what, Vector2Int tile)
        {
            if (sitting) { StandUp(); return; }
            Quests.Count("touch", what.ToString());
            // a villager with a quest to offer or hand in talks about that first
            if (villagers.ContainsKey(what) && TalkQuest(what)) return;
            if (what == 'Ω') { FightBoss(); return; }
            if (what == 'Ξ')
            {
                int n = FloorNumber();
                if (n > 0 && GameState.Data.dungeonFloor >= n && portals.TryGetValue(tile, out var up)) Teleport(up);
                else if (n > 0) dialogue.Show("", "La escalera está cerrada. Vence a " + DungeonData.Floors[n - 1].es + " para subir.",
                    "The stairs are sealed. Defeat " + DungeonData.Floors[n - 1].en + " to go up.");
                return;
            }
            if (portals.TryGetValue(tile, out var door) && "BCSWM^H])'ÞŒŬΛ>ÐБГДЖЗИ<D".IndexOf(what) >= 0)
            {
                Teleport(door);
                return;
            }
            switch (what)
            {
                case 'D': dialogue.Show("", "No hay nadie en casa.", "Nobody is home."); break;
                case 'I': dialogue.Show("", "La iglesia está cerrada hoy.", "The church is closed today."); break;
                case '<': dialogue.Show("", "El ayuntamiento está cerrado. Vuelve mañana.", "The town hall is closed. Come back tomorrow."); break;
                case '>': dialogue.Show("", "La taberna abre por la noche.", "The tavern opens at night."); break;
                case 'A': archery.Begin(); break;
                case 'F':
                case 'V':
                    if (Fishery.HasRod()) fishing.Begin(what == 'V');
                    else dialogue.Show("", "Necesitas una caña de pescar. Cómprala en la tienda de pesca, junto al estanque.",
                        "You need a fishing rod. Buy one at the fishing shop by the pond.");
                    break;
                case 'R':
                    var stats = GameState.Data.stats;
                    stats.RestoreMana(stats.maxMana);
                    dialogue.Show("", "Las runas brillan. Tu maná vuelve.", "The runes glow. Your mana returns.");
                    break;
                case 'K': OpenRoomShop(true); break;
                case 'Q': OpenRoomShop(false); break;
                case 'J':
                    var s = GameState.Data.stats;
                    s.Heal(s.maxHp);
                    s.RestoreMana(s.maxMana);
                    SaveProgress();
                    dialogue.Show("", "Duermes un rato... ¡Te sientes como nuevo!", "You sleep for a while... You feel brand new!");
                    break;
                case 'G': dialogue.Show("", "La chimenea calienta la casa.", "The fireplace warms the house."); break;
                case 'E': case 'ч': case 'ш': case 'П': case 'Ф': case 'Э': case 'Я': case 'Ю': case 'Щ': case 'Ш': case 'Ц':
                    StartActivity(what, null); break;
                case 'n': lessons.Toggle(); break;
                case '+': farm.Use(tile); break;
                case 'ñ': music.Begin(true); break;
                case 'Ð': dungeon.Toggle(); break;
                case 'ø': enchant.Begin(); break;
                case 'e': SitOn(tile); break;
                case 'U': forge.Begin(); break;
                case 'x': articles.Begin(); break;
                case 'Ψ': harvest.Begin(); break;
                case 'ŕ': case 'Ř': case 'ř': MineRock(what, tile); break;
                case 'ĉ': dialogue.Show("", "La vagoneta está llena de piedras.", "The mine cart is full of stones."); break;
                case 'ç':
                case 'Ç': ToggleGate(tile); break;
                case 'g': dialogue.Show("", "Al este: el bosque. ¡Cuidado con los lobos!", "East: the forest. Beware of the wolves!"); break;
                case 'l': dialogue.Show("", "El agua del pozo está muy fría.", "The water in the well is very cold."); break;
                case 'y': dialogue.Show("", "El molino muele el trigo para hacer harina.", "The windmill grinds wheat into flour."); break;
                case '{': dialogue.Show("", "Las uvas todavía no están maduras.", "The grapes aren't ripe yet."); break;
                case 'o':
                    if (eggTimer > 0) GameState.Say("No hay más huevos. Vuelve más tarde.");
                    else if (GameState.AddItem("egg")) { eggTimer = 60; GameState.Say("¡Un huevo! Está en tu mochila."); }
                    break;
                default:
                    if (villagers.TryGetValue(what, out var villager))
                    {
                        villager.Sprite.Face((playerSprite.Facing + 2) % 4);     // turn to face the player
                        MetVillager(what);
                        var specialist = Specialists.Find(what);
                        if (StartActivity(what, villager)) { }
                        else if (what == '4') dialogue.Show(villager.Lines, archery.Begin);
                        else if (specialist != null) dialogue.Show(villager.Lines, () => reply.Begin(specialist));
                        else if (what == '3') dialogue.Show(villager.Lines, pairs.Begin);
                        else if (what == 'μ') dialogue.Show(villager.Lines, serEstar.Begin);
                        else if (what == 'ν') dialogue.Show(villager.Lines, courtesy.Begin);
                        else if (what == 'ο') dialogue.Show(villager.Lines, bingo.Begin);
                        else if (what == '%') dialogue.Show(villager.Lines, StartIntruso);
                        else if (what == '!') dialogue.Show(villager.Lines, () => music.Begin(false));
                        else if (what == 'ĥ') dialogue.Show(villager.Lines, () => shop.Show("La mina", "The Mine", ItemDatabase.MineShop, null));
                        else if (what == 'Ø') dialogue.Show(villager.Lines, enchant.Begin);
                        else if (area != null && area.interior && area.keeper == what.ToString()) OpenRoomShop(true);
                        else dialogue.Show(villager.Lines);
                    }
                    break;
            }
        }

        /// <summary>The first time you reach a place or go into a building: Exploración (Exploration) XP.</summary>
        void Discover(string key, string es)
        {
            var seen = GameState.Data.placesSeen;
            if (seen.Contains(key)) return;
            seen.Add(key);
            GameState.AddXp(SkillType.Exploration, 15);
            GameState.Say("¡Lugar nuevo: " + es + "!  +Exploración");
        }

        public void StartIntruso() => intruso.Begin();
        public void StartAlphabet() => alphabet.Begin();

        public bool Sitting => sitting;

        // ------------------------------------------------------------ quests

        public CharacterSprite PlayerSprite => playerSprite;
        public Transform PlayerTransform => player.transform;

        /// <summary>A villager's figure (for games that move people around, like hide and seek).</summary>
        public CharacterSprite VillagerSprite(char marker) => villagers.TryGetValue(marker, out var v) ? v.Sprite : null;

        /// <summary>Where a villager normally stands.</summary>
        public Vector2 VillagerHome(char marker)
        {
            var tiles = Map.Find(marker);
            return tiles.Count > 0 ? VillageMap.Center(tiles[0]) + new Vector2(0, -0.2f) : Vector2.zero;
        }

        /// <summary>The nearest walkable tile to this one (searching outwards).</summary>
        public Vector2Int NearestWalkable(Vector2Int t)
        {
            for (int r = 0; r < 6; r++)
                for (int dx = -r; dx <= r; dx++)
                    for (int dy = -r; dy <= r; dy++)
                    {
                        var c = new Vector2Int(t.x + dx, t.y + dy);
                        if (Map.Walkable(c)) return c;
                    }
            return t;
        }

        /// <summary>A villager's name for quest text ("Abuela Rosa").</summary>
        public string NameOf(char marker) => villagers.TryGetValue(marker, out var v) ? v.Name : "?";

        void MetVillager(char what)
        {
            string id = what.ToString();
            if (!GameState.Data.peopleMet.Contains(id)) { GameState.Data.peopleMet.Add(id); }
            Quests.Count("talkn", unique: "met:" + id);
            Quests.Count("talk", id);
        }

        /// <summary>If this villager has a quest to hand in or offer, show it (after their greeting) and return true.</summary>
        bool TalkQuest(char what)
        {
            var (q, handIn) = Quests.For(what);
            if (q == null) return false;
            var v = villagers[what];
            v.Sprite.Face((playerSprite.Facing + 2) % 4);
            MetVillager(what);
            var greet = new List<Line> { v.Lines[0] };
            dialogue.Show(greet, () => questOffer.Show(q, handIn));
            return true;
        }

        /// <summary>Floating ! and ? over the heads of people with quests (grey ! = come back at a higher level).</summary>
        void UpdateQuestMarkers()
        {
            markerTimer -= Time.deltaTime;
            if (markerTimer > 0) return;
            markerTimer = 0.5f;
            foreach (var kv in villagers)
            {
                char m = Quests.Marker(kv.Key);
                if (!questMarks.TryGetValue(kv.Key, out var r))
                {
                    r = new GameObject("QuestMark").AddComponent<SpriteRenderer>();
                    r.transform.SetParent(kv.Value.Sprite.transform, false);
                    r.transform.localPosition = new Vector3(0, 2.45f, 0);
                    r.sortingOrder = 30500;
                    questMarks[kv.Key] = r;
                }
                r.enabled = m != '\0';
                if (m == '\0') continue;
                r.sprite = UIFactory.LoadSprite(m == '?' ? "Art/UI/quest_turnin" : "Art/UI/quest_bang");
                r.color = m == '·' ? new Color(0.6f, 0.6f, 0.6f, 0.8f) : Color.white;
            }
            // and the places that "go" objectives point to
            placeTimer -= 0.5f;
            if (placeTimer <= 0)
            {
                placeTimer = 1f;
                var tile = VillageMap.TileAt(player.transform.position);
                foreach (var kv in Quests.Places)
                    if (Vector2.Distance(tile, new Vector2(kv.Value.x, kv.Value.y)) <= kv.Value.r) { Quests.Count("go", kv.Key); Discover("place:" + kv.Key, Quests.PlaceNames.TryGetValue(kv.Key, out var n) ? n : kv.Key); }
            }
        }

        /// <summary>Which floor of the citadel you are standing on (0 = not in the citadel).</summary>
        int FloorNumber() => area != null && area.key.StartsWith("floor") && int.TryParse(area.key.Substring(5), out int n) ? n : 0;

        /// <summary>E in front of a boss: it taunts you, then the fight (a unit test) begins. Beaten bosses can be fought again.</summary>
        void FightBoss()
        {
            int n = FloorNumber();
            if (n <= 0) return;
            var floor = DungeonData.Floors[n - 1];
            if (GameState.Data.level < floor.level)
            {
                dialogue.Show(floor.es, "Eres demasiado débil. Vuelve cuando tengas el nivel " + floor.level + ".",
                    "You are too weak. Come back at level " + floor.level + ".");
                return;
            }
            // a boss is a test: it only fights you once you've practised what it tests
            var missing = DungeonData.Missing(n);
            if (missing.Count > 0)
            {
                dialogue.Show(floor.es, "Aún no estás preparado. Antes, practica: " + string.Join(", ", missing) + ".",
                    "You aren't ready yet. First practise: " + string.Join(", ", missing) + ".");
                return;
            }
            bool again = GameState.Data.dungeonFloor >= n;
            dialogue.Show(floor.es, again ? "¿Otra vez tú? Esta vez no será tan fácil. (" + floor.testEs + ")" : "¡Nadie pasa de aquí! Prepárate: " + floor.testEs + ".",
                again ? "You again? It won't be so easy this time." : "No one gets past me! Get ready: " + floor.en + ".", () => battle.Begin(floor));
        }

        /// <summary>The bosses stand in their halls: one figure per floor, on the tiles marked for it.</summary>
        void SpawnBosses(Transform parent)
        {
            if (layout.areas == null) return;
            var marks = Map.Find('Ω');
            foreach (var a in layout.areas)
            {
                if (!a.key.StartsWith("floor") || !int.TryParse(a.key.Substring(5), out int n) || n < 1 || n > DungeonData.Floors.Length) continue;
                var mine = marks.FindAll(t => a.Contains(t));
                if (mine.Count == 0) continue;
                Vector2 at = Vector2.zero;
                foreach (var t in mine) at += VillageMap.Center(t);
                BossFigure.Spawn(parent, DungeonData.Floors[n - 1], at / mine.Count);
            }
        }

        // ------------------------------------------------------------ the spell bar (keys 1-6)

        /// <summary>Casts the spell in a slot of the action bar (0-5).</summary>
        public void CastSlot(int slot)
        {
            if (Busy) return;
            var slots = GameState.Data.spellSlots;
            string id = slot >= 0 && slot < slots.Count ? slots[slot] : "";
            var spell = Magic.GetSpell(id);
            if (spell == null || Magic.Rank(id) == 0)
            {
                GameState.Say("Ranura " + (slot + 1) + " vacía. Pon un hechizo desde el libro (" + Keybinds.KeyName(GameAction.Spells) + ").");
                return;
            }
            CastInWorld(spell);
        }

        /// <summary>Seconds until a spell can be cast again (0 = ready).</summary>
        public float SpellCooldown(string id) => spellReady.TryGetValue(id, out float ready) ? Mathf.Max(0, ready - Time.time) : 0;

        /// <summary>E on a rock in the mine: needs a pickaxe strong enough for it.</summary>
        void MineRock(char what, Vector2Int tile)
        {
            var kind = Mine.KindOf(what);
            var pick = Mine.BestPick();
            if (rocks.IsBroken(tile, what)) { GameState.Say("Ya está picada. Vuelve en un rato. (Already mined - it comes back soon.)"); return; }
            if (pick == null)
            {
                dialogue.Show("", "Necesitas un pico. Don Ernesto los vende en la entrada de la mina.",
                    "You need a pickaxe. Don Ernesto sells them at the mine entrance.");
                return;
            }
            if (pick.tier < Mine.TierNeeded(kind))
            {
                string need = ItemDatabase.Get(Mine.Picks[Mine.TierNeeded(kind) - 1]).spanish;
                dialogue.Show("", "Esta roca es muy dura. Necesitas " + need + ".", "This rock is too hard. You need a better pickaxe.");
                return;
            }
            mining.Begin(kind, tile, t => rocks.Break(t, what));
        }

        /// <summary>Sit down on a bench (benches are two tiles wide): E or any movement key gets you up.</summary>
        void SitOn(Vector2Int tile)
        {
            var left = Map.At(tile + Vector2Int.left) == 'e' ? tile + Vector2Int.left : tile;
            var center = VillageMap.Center(left) + new Vector2(0.5f, 0);
            standSpot = player.transform.position;
            player.transform.position = center + new Vector2(0, -0.42f);     // just in front of the seat, so you sit on it
            playerSprite.Face(0);
            playerSprite.Sitting = true;
            sitting = true;
            GameState.Data.stats.Heal(1);
            GameState.Say("Te sientas en el banco. ¡Qué tranquilo!");
        }

        public void StandUp()
        {
            if (!sitting) return;
            sitting = false;
            playerSprite.Sitting = false;
            player.transform.position = standSpot;
        }

        /// <summary>Opens or closes a fence gate (like a Minecraft fence gate). It won't close on you.</summary>
        void ToggleGate(Vector2Int tile)
        {
            bool open = Map.At(tile) == 'ç';
            if (!open && VillageMap.TileAt(player.transform.position) == tile) return;
            Map.Set(tile, open ? 'Ç' : 'ç');
            foreach (var c in clickable)
            {
                if (c.Tile != tile || (c.letter != 'ç' && c.letter != 'Ç')) continue;
                c.letter = open ? 'Ç' : 'ç';
                c.renderer.sprite = UIFactory.LoadSprite("Art/World/Objects/" + (open ? "gate_open" : "gate_closed"));
            }
            GameState.Say(open ? "Abres la puerta." : "Cierras la puerta.");
        }

        /// <summary>Shows a one-line message from someone (or from the game when "who" is empty).</summary>
        public void SayLine(string who, string spanish, string english) => dialogue.Show(who, spanish, english);

        // ------------------------------------------------------------ left click: read

        /// <summary>Shows the Spanish name of whatever is at this world position (people first, then the
        /// object drawn on top there, then the ground). Reading a word for the first time gives Reading XP.
        /// Clicking a shop's menu board opens the shop.</summary>
        public void Read(Vector2 world)
        {
            string word = null, english = null, speak = null;
            Vector3 anchor = world;

            var feet = (Vector2)player.transform.position;
            if (Mathf.Abs(world.x - feet.x) < 0.5f && world.y > feet.y - 0.2f && world.y < feet.y + 1.9f)
            {
                word = PlayerProfile.Current.playerName;
                english = "You";
                anchor = feet + new Vector2(0, 2f);
            }
            if (word == null)
            {
                foreach (var v in villagers.Values)
                {
                    var p = (Vector2)v.Sprite.transform.position;
                    if (Mathf.Abs(world.x - p.x) < 0.5f && world.y > p.y - 0.2f && world.y < p.y + 1.9f)
                    {
                        word = v.Name + " - " + v.Role;
                        english = v.RoleEnglish;
                        speak = v.Role;
                        anchor = p + new Vector2(0, 2f);
                        break;
                    }
                }
            }
            var mob = word == null ? MobAt(world) : null;
            if (mob != null)
            {
                word = mob.spanish + "  ·  Nv " + mob.level;
                english = mob.english + "  ·  level " + mob.level;
                anchor = mob.Position + new Vector2(0, 1f);
            }
            if (word == null)
            {
                // cats, dogs, chickens, the pet-shop animals and your own pet
                string kind = null;
                Vector2 at = Vector2.zero;
                foreach (var a in Wanderer.All)
                    if (a.Covers(world)) { kind = a.kind; at = a.transform.position; break; }
                var pet = PetFollower.Current;
                if (kind == null && pet != null && pet.isActiveAndEnabled && Vector2.Distance(world, pet.transform.position) < 0.6f)
                {
                    kind = pet.petId;
                    at = pet.transform.position;
                }
                if (kind != null)
                {
                    var item = ItemDatabase.Get(kind);
                    word = kind == "chicken" ? "la gallina" : item != null ? item.spanish : kind;
                    english = kind == "chicken" ? "hen" : item != null ? item.english : kind;
                    if (pet != null && kind == pet.petId && at == (Vector2)pet.transform.position) english += " (your pet)";
                    anchor = at + new Vector2(0, 0.9f);
                }
            }
            if (word == null)
            {
                char letter = ObjectLetterAt(world);
                if (letter == 'Q')
                {
                    OpenRoomShop(false);
                    return;
                }
                if (letter == '\0') letter = Map.At(VillageMap.TileAt(world));
                if (words.TryGetValue(letter, out var w))
                {
                    word = w[0];
                    english = w[1];
                }
            }

            if (word == null) return;
            hud.ShowWordLabel(anchor, word, english, speak);
            if (wordsRead.Add(word)) GameState.AddXp(SkillType.Reading, 2);
            Quests.Count("read", unique: "read:" + word);
        }

        /// <summary>The letter of the object drawn on top at this spot (so clicking a roof reads the building).</summary>
        char ObjectLetterAt(Vector2 world) => ObjectAt(world)?.letter ?? '\0';

        ClickableObject ObjectAt(Vector2 world)
        {
            int best = int.MinValue;
            ClickableObject found = null;
            foreach (var c in clickable)
            {
                if (!c.renderer.enabled) continue;
                var b = c.renderer.bounds;
                float trim = b.extents.x * 0.15f;     // ignore the see-through edges of the picture
                bool inside = world.x > b.min.x + trim && world.x < b.max.x - trim && world.y > b.min.y && world.y < b.max.y;
                if (inside && c.renderer.sortingOrder > best)
                {
                    best = c.renderer.sortingOrder;
                    found = c;
                }
            }
            return found;
        }

        Mob MobAt(Vector2 world)
        {
            foreach (var m in Mobs)
                if (m.Covers(world)) return m;
            return null;
        }

        ClickableObject TreeAt(Vector2 world)
        {
            var o = ObjectAt(world);
            return o != null && "ZOY}".IndexOf(o.letter) >= 0 ? o : null;
        }

        // ------------------------------------------------------------ right click: attack / chop

        void RightClick(Vector2 mouse)
        {
            var weapon = GameState.EquippedWeapon();
            float reach = weapon != null && weapon.ranged ? 8f : 1.8f;
            var feet = (Vector2)player.transform.position;
            var body = feet + new Vector2(0, 0.5f);

            var mob = MobAt(mouse);
            if (mob != null)
            {
                var dir = mob.Position - body;
                playerSprite.FaceTowards(dir);
                if (dir.magnitude <= reach) Attack(dir, mob, null);
                else GameState.Say("Está muy lejos. (Too far away.)");
                return;
            }
            var tree = TreeAt(mouse);
            if (tree != null)
            {
                var dir = tree.basePos + new Vector2(0, 0.4f) - body;
                playerSprite.FaceTowards(dir);
                if (dir.magnitude <= 2.4f) Attack(dir, null, tree);
                else GameState.Say("Acércate al árbol. (Get closer to the tree.)");
                return;
            }
            var tile = player.FacingTile;
            char c = Map.At(tile);
            if (portals.ContainsKey(tile) || "DI<>".IndexOf(c) >= 0)
            {
                Interact(c, tile);       // right-clicking a door opens it
                return;
            }
            Attack(PlayerController.FacingVectors[playerSprite.Facing], null, null);
        }

        /// <summary>Swings the equipped weapon (or punches) along "dir". Bows shoot an arrow instead.
        /// Hits the given mob or tree, or whatever is in front of you.</summary>
        public void Attack(Vector2 dir, Mob target, ClickableObject tree)
        {
            if (attackCooldown > 0) return;
            var weapon = GameState.EquippedWeapon();
            attackCooldown = weapon != null && weapon.ranged ? 0.6f : 0.4f;
            int facing = playerSprite.Facing;
            playerSprite.LockFacing(0.25f);     // walking can't turn you away mid-punch
            int order = Mathf.RoundToInt(-player.transform.position.y * 100) + (facing == 2 ? -1 : 1);
            var feet = (Vector2)player.transform.position;
            int damage = (weapon != null ? weapon.power : 1) + Magic.WeaponBonus();     // Afilado / Fuego runes

            if (weapon != null && weapon.ranged)
            {
                ArrowShot.Spawn(this, feet, dir, damage, UIFactory.LoadSprite("Art/Icons/" + weapon.projectile), order);
                // hold the bow or gun out in front, pointing at the target, drawn over your arms
                AimEffect.Spawn(feet + new Vector2(dir.x > 0.3f ? 0.2f : dir.x < -0.3f ? -0.2f : 0.15f, dir.y > 0.5f ? 1.05f : 0.75f), dir,
                    UIFactory.LoadSprite("Art/Icons/" + weapon.icon), weapon.projectile == "item_bullet",
                    Mathf.RoundToInt(-feet.y * 100) + (dir.y > 0.5f ? -2 : 6), player.transform);
                return;
            }

            // where the hand is for each direction (down, right, up, left)
            // where the fist appears: just outside the body on the side you face (down, right, up = above
            // your head, left), always drawn in front of you
            Vector2[] fistStart = { new Vector2(0.28f, 0.78f), new Vector2(0.55f, 0.85f), new Vector2(0.2f, 1.95f), new Vector2(-0.55f, 0.85f) };
            // weapons start at the shoulder on the side you face (facing north: behind your head)
            Vector2[] weaponStart = { new Vector2(0.3f, 0.7f), new Vector2(0.4f, 0.8f), new Vector2(0.3f, 1.15f), new Vector2(-0.4f, 0.8f) };
            var hand = feet + (weapon == null ? fistStart[facing] : weaponStart[facing]);
            if (weapon == null)
                SwingEffect.Spawn(hand, facing, UIFactory.LoadSprite("Art/Icons/item_fist"), AppearancePalette.Skin[PlayerProfile.Current.appearance.skin], SwingStyle.Jab,
                    Mathf.RoundToInt(-player.transform.position.y * 100) + 5, player.transform);
            else
                SwingEffect.Spawn(hand, facing, UIFactory.LoadSprite("Art/Icons/" + weapon.icon), Color.white,
                    weapon.chop > 1 ? SwingStyle.Chop : SwingStyle.Stab, order, player.transform);

            if (target == null && tree == null)
            {
                // whatever is just in front of you
                var front = feet + new Vector2(0, 0.4f) + dir.normalized * 0.9f;
                foreach (var m in Mobs)
                    if (!m.Dead && Vector2.Distance(m.Position, front) < 0.9f) { target = m; break; }
            }
            if (target != null)
            {
                HitMob(target, damage, feet);
                return;
            }
            var tile = tree != null ? tree.Tile : player.FacingTile;
            Hit(tile, weapon != null ? weapon.chop : 1);
        }

        /// <summary>Something got hit by a swing, punch or arrow: trees get chopped, people complain.</summary>
        public void Hit(Vector2Int tile, int strength)
        {
            char what = Map.At(tile);
            if (villagers.ContainsKey(what))
            {
                GameState.Say("No puedes atacar a la gente.  (You can't attack people.)");
                return;
            }
            if (trees.Chop(tile, strength))
            {
                // orange trees sometimes drop an orange too
                if (what == 'Z' && Random.value < 0.25f) DropItem("orange", VillageMap.Center(tile) + new Vector2(0.5f, -0.5f));
                return;
            }
            if (what == 'A') GameState.Say("¡Diana!");
        }

        public void DropItem(string id, Vector2 at) => Pickup.Spawn(this, id, at);

        /// <summary>Your weapon (or arrow) hits an animal: Hielo runes slow it, Vampiro runes heal you.</summary>
        public void HitMob(Mob mob, int damage, Vector2 from)
        {
            var (dealt, crit) = Combat.PlayerHit(mob.level);      // your level against the monster's
            mob.TakeHit(dealt, from);
            if (crit) GameState.Say("¡Golpe crítico! -" + dealt);
            int ice = Magic.OnWeapon("ice");
            if (ice > 0) mob.Slow(1.5f * ice);
            int vampire = Magic.OnWeapon("vampire");
            if (vampire > 0) GameState.Data.stats.Heal(vampire);
        }

        // ------------------------------------------------------------ spells outside battle

        /// <summary>Casts a spell from the spellbook: spell its word letter by letter, then it goes off.</summary>
        public void CastInWorld(Magic.Spell s)
        {
            var stats = GameState.Data.stats;
            if (spellReady.TryGetValue(s.id, out float ready) && Time.time < ready)
            {
                GameState.Say(s.es + ": espera " + Mathf.CeilToInt(ready - Time.time) + " s.");
                return;
            }
            if (stats.mana < s.mana) { GameState.Say("No tienes maná. (Not enough mana.)"); return; }
            bool needsTarget = s.id != "heal" && s.id != "shield";
            if (needsTarget && NearestMob(s.id == "quake" ? 6 : 8) == null)
            {
                GameState.Say("No hay enemigos cerca. (No enemies nearby.)");
                return;
            }
            cast.Begin(s, () =>
            {
                if (!stats.TrySpendMana(s.mana)) return;
                spellReady[s.id] = Time.time + (s.id == "meteor" ? 60f : 3f);
                CastEffect(s);
                Quests.Count("cast", s.id);
                GameState.AddXp(SkillType.Magic, 5);
            });
        }

        Mob NearestMob(float range)
        {
            Mob best = null;
            float bestDist = range;
            foreach (var m in Mobs)
            {
                if (m.Dead) continue;
                float d = Vector2.Distance(m.Position, PlayerPosition);
                if (d < bestDist) { best = m; bestDist = d; }
            }
            return best;
        }

        void CastEffect(Magic.Spell s)
        {
            int power = Magic.Power(s);
            var me = PlayerPosition;
            int order = Mathf.RoundToInt(-me.y * 100) + 10;
            switch (s.id)
            {
                case "heal":
                    GameState.Data.stats.Heal(power);
                    WorldFx.Burst(me + new Vector2(0, 0.8f), new Color(0.4f, 0.9f, 0.5f), 14, order);
                    GameState.Say("+" + power + " HP");
                    break;
                case "shield":
                    shieldUp = true;
                    WorldFx.Burst(me + new Vector2(0, 0.8f), new Color(1f, 0.95f, 0.6f), 14, order);
                    GameState.Say("Un escudo de luz te protege. (A light shield protects you.)");
                    break;
                case "quake":
                    foreach (var m in Mobs)
                        if (!m.Dead && Vector2.Distance(m.Position, me) < 6)
                        {
                            m.TakeHit(Combat.SpellHit(power, m.level), me);
                            WorldFx.Burst(m.Position, new Color(0.6f, 0.45f, 0.3f), 8, order);
                        }
                    break;
                case "ice":
                    var frozen = NearestMob(8);
                    if (frozen != null) { frozen.Freeze(power); WorldFx.Burst(frozen.Position, new Color(0.7f, 0.9f, 1f), 12, order); }
                    break;
                default:      // chispa, rayo, meteoro
                    var target = NearestMob(8);
                    if (target == null) break;
                    var color = s.id == "spark" ? new Color(1f, 0.6f, 0.2f) : s.id == "lightning" ? new Color(1f, 0.95f, 0.4f) : new Color(0.9f, 0.3f, 0.2f);
                    WorldFx.Burst(target.Position + new Vector2(0, 0.4f), color, s.id == "meteor" ? 24 : 12, order);
                    target.TakeHit(Combat.SpellHit(power, target.level), me);
                    break;
            }
        }

        /// <summary>A monster bit you. Armour (defence) softens the blow; Escudo de luz blocks it.</summary>
        public void DamagePlayer(int raw, Vector2 from)
        {
            if (Time.time < invulnerableUntil) return;     // a pack can't all bite you in the same instant
            invulnerableUntil = Time.time + 0.5f;
            if (sitting) StandUp();
            if (shieldUp)
            {
                shieldUp = false;
                GameState.Say("¡El escudo bloquea el golpe! (The shield blocks the hit!)");
                return;
            }
            int dmg = Mathf.Max(1, raw);      // armour and levels are already worked out by Combat.MobHit
            GameState.Data.stats.Damage(dmg);
            playerSprite.Flash();
            GameState.Say("-" + dmg + " HP");
        }

        // ------------------------------------------------------------ saving

        /// <summary>Saves stats, items, skills and where the player is standing.</summary>
        public void SaveProgress()
        {
            var data = GameState.Data;
            if (data == null || player == null) return;
            data.hasPosition = true;
            data.posX = player.transform.position.x;
            data.posY = player.transform.position.y;
            data.facing = playerSprite.Facing;
            GameState.Save();
        }

        /// <summary>"Exit Game" in the menu: save everything and go back to the title screen.</summary>
        public void ExitToTitle()
        {
            SaveProgress();
            Time.timeScale = 1;
            Instance = null;
            cam.transform.position = new Vector3(0, 0, -10);
            cam.orthographicSize = 5.625f;
            foreach (var leftover in FindObjectsOfType<SwingEffect>()) Destroy(leftover.gameObject);
            foreach (var leftover in FindObjectsOfType<ArrowShot>()) Destroy(leftover.gameObject);
            foreach (var leftover in FindObjectsOfType<Pickup>()) Destroy(leftover.gameObject);
            Destroy(gameObject);
            new GameObject("StartScreen").AddComponent<StartScreenController>();
        }

        void OnApplicationQuit() => SaveProgress();
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace LLG
{
    /// <summary>Numbers to 9,999 in Spanish words (bingo covers 0-99).</summary>
    public static class Numbers
    {
        static readonly string[] Hundreds = { "", "ciento", "doscientos", "trescientos", "cuatrocientos", "quinientos", "seiscientos", "setecientos", "ochocientos", "novecientos" };

        public static string Words(int n)
        {
            if (n < 100) return BingoGame.Words(n);
            if (n == 100) return "cien";
            if (n < 1000) return Hundreds[n / 100] + (n % 100 > 0 ? " " + BingoGame.Words(n % 100) : "");
            int th = n / 1000, rest = n % 1000;
            return (th == 1 ? "mil" : Words(th) + " mil") + (rest > 0 ? " " + Words(rest) : "");
        }

        /// <summary>A time in Spanish: "Son las tres y cuarto", "Es la una menos diez", "Son las doce en punto".</summary>
        public static string Time(int hour, int minute)
        {
            int h = hour % 12 == 0 ? 12 : hour % 12;
            if (minute == 0) return (h == 1 ? "Es la una" : "Son las " + Words(h)) + " en punto";
            if (minute <= 30)
            {
                string m = minute == 15 ? "cuarto" : minute == 30 ? "media" : Words(minute);
                return (h == 1 ? "Es la una" : "Son las " + Words(h)) + " y " + m;
            }
            int next = h % 12 + 1;
            string left = minute == 45 ? "cuarto" : Words(60 - minute);
            return (next == 1 ? "Es la una" : "Son las " + Words(next)) + " menos " + left;
        }
    }

    // ===================================================================================== the clock
    /// <summary>
    /// El reloj de la plaza (Maese Segundo, by the clock tower): he says a time in Spanish; drag the clock's
    /// hands to it and ring the bell. Eight times, harder as you go (en punto and y media at level 1-2,
    /// y / menos cuarto at 3, every five minutes from 4). Trains telling the time. XP: Listening + Vocabulary.
    /// </summary>
    public class ClockGame : GameWindow
    {
        RectTransform face, hourHand, minuteHand;
        Text say, info, feedback;
        int targetHour, targetMinute, hour = 12, minute, round, right;
        bool draggingMinute, dragging, done;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -6), new Vector2(520, 320), "El reloj de la plaza", "The Plaza Clock");
            info = UIFactory.Label("Info", W, new Vector2(0, 112), new Vector2(480, 16), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            say = UIFactory.Label("Say", W, new Vector2(110, 60), new Vector2(240, 60), "", UIFactory.Purple, TextAnchor.MiddleCenter, 24, true);
            feedback = UIFactory.Label("Feedback", W, new Vector2(110, -12), new Vector2(240, 40), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            face = UIFactory.Img("Face", W, new Vector2(-110, -6), new Vector2(200, 200), new Color32(250, 246, 234, 255), UIFactory.LoadSprite("Art/UI/minimap_mask")).rectTransform;
            UIFactory.Img("Rim", W, new Vector2(-110, -6), new Vector2(210, 210), Color.white, UIFactory.LoadSprite("Art/UI/minimap_ring")).transform.SetSiblingIndex(face.GetSiblingIndex());
            for (int i = 1; i <= 12; i++)
            {
                float a = Mathf.Deg2Rad * (90 - i * 30);
                UIFactory.Label("N", face, new Vector2(Mathf.Cos(a) * 80, Mathf.Sin(a) * 80), new Vector2(28, 18), i.ToString(), UIFactory.Ink);
            }
            minuteHand = Hand("Minute", 78, 4, new Color32(40, 40, 60, 255));
            hourHand = Hand("Hour", 52, 7, new Color32(170, 60, 50, 255));
            UIFactory.Img("Pin", face, Vector2.zero, new Vector2(10, 10), new Color32(60, 50, 44, 255), UIFactory.LoadSprite("Art/UI/minimap_mask"));
            UIFactory.LLabel("Help", W, new Vector2(110, 22), new Vector2(240, 30), "Arrastra las agujas con el ratón.", "Drag the hands with the mouse.", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Bell", W, new Vector2(110, -62), new Vector2(200, 30), "¡Tocar la campana!", "Ring the bell!", UIFactory.Gold, Ring);
            UIFactory.LBtn("Leave", W, new Vector2(110, -122), new Vector2(140, 24), "Salir", "Leave", UIFactory.Red, Close);
            UIFactory.ListenButton(W, new Vector2(236, 60), () => Numbers.Time(targetHour, targetMinute), "es");
        }

        RectTransform Hand(string name, float length, float width, Color c)
        {
            var r = UIFactory.Img(name, face, Vector2.zero, new Vector2(width, length), c).rectTransform;
            r.pivot = new Vector2(0.5f, 0.06f);
            r.anchoredPosition = Vector2.zero;
            return r;
        }

        public void Begin()
        {
            OpenWindow();
            round = right = 0;
            done = false;
            Next();
        }

        void Next()
        {
            if (round >= 8) { Finish(); return; }
            round++;
            targetHour = Random.Range(1, 13);
            int level = Lessons.Level;
            int[] mins = level <= 2 ? new[] { 0, 30 } : level == 3 ? new[] { 0, 15, 30, 45 } : new[] { 0, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 55 };
            targetMinute = mins[Random.Range(0, mins.Length)];
            say.text = "«" + Numbers.Time(targetHour, targetMinute) + "»";
            Speech.Play(Numbers.Time(targetHour, targetMinute), "es");
            info.text = "Hora " + round + "/8   ·   Aciertos " + right;
            Draw();
        }

        void Draw()
        {
            minuteHand.localRotation = Quaternion.Euler(0, 0, -minute * 6);
            hourHand.localRotation = Quaternion.Euler(0, 0, -((hour % 12) + minute / 60f) * 30);
        }

        void Ring()
        {
            if (done) return;
            bool ok = hour % 12 == targetHour % 12 && minute == targetMinute;
            if (ok) right++;
            feedback.color = ok ? (Color)new Color32(40, 140, 60, 255) : UIFactory.Red;
            feedback.text = ok ? "¡Ding, dong! ¡Exacto!" : "No... era " + targetHour + ":" + targetMinute.ToString("00");
            Next();
        }

        void Finish()
        {
            done = true;
            say.text = "¡Gracias! " + right + " de 8";
            GameState.Reward(right * 5, 1 + right / 3);
            GameState.AddXp(SkillType.Listening, Lessons.Xp(right * 3));
            GameState.AddXp(SkillType.Vocabulary, Lessons.Xp(right * 2));
            Quests.Score("clock", right);
            GameState.Save();
        }

        protected override void Update()
        {
            base.Update();
            if (!Open || done) return;
            Vector2 local;
            bool inside = RectTransformUtility.ScreenPointToLocalPointInRectangle(face, Input.mousePosition, Camera.main, out local);
            if (Input.GetMouseButtonDown(0) && inside && local.magnitude < 105)
            {
                // grab whichever hand is closer to where you clicked
                float a = Angle(local);
                float mAngle = minute * 6, hAngle = ((hour % 12) + minute / 60f) * 30;
                draggingMinute = Mathf.Abs(Mathf.DeltaAngle(a, mAngle)) < Mathf.Abs(Mathf.DeltaAngle(a, hAngle)) ? local.magnitude > 40 || true : false;
                if (local.magnitude < 45) draggingMinute = false;
                dragging = true;
            }
            if (Input.GetMouseButtonUp(0)) dragging = false;
            if (dragging && inside)
            {
                float a = Angle(local);
                if (draggingMinute) minute = Mathf.RoundToInt(a / 30f) * 5 % 60;
                else { hour = Mathf.RoundToInt(a / 30f - minute / 60f) % 12; if (hour <= 0) hour += 12; }
                Draw();
            }
        }

        static float Angle(Vector2 p) => (Mathf.Atan2(p.x, p.y) * Mathf.Rad2Deg + 360) % 360;      // 0 = 12 o'clock, clockwise
    }

    // ===================================================================================== the kitchen
    /// <summary>
    /// La cocina de Carmen (the bakery oven): cook by following a recipe written as commands. For each step,
    /// click the ingredient, then the tool, as many times as it says ("Corta dos tomates" = tomato, knife,
    /// twice). Three mistakes spoil the dish. Trains commands, food and numbers. XP: Cooking (finally!).
    /// </summary>
    public class KitchenGame : GameWindow
    {
        static readonly string[] Tools = { "el cuchillo", "la sartén", "la olla", "el horno", "el bol", "el fregadero" };
        static readonly string[] ToolVerbs = { "cortar", "freír", "hervir", "hornear", "mezclar / poner / batir", "lavar" };

        class Step { public string es, en, ingredient; public int tool, times; }
        class Recipe { public string es, en, dish; public int level; public Step[] steps; }

        static Step S(string es, string en, string ing, int tool, int times = 1) => new Step { es = es, en = en, ingredient = ing, tool = tool, times = times };

        static readonly Recipe[] Recipes =
        {
            new Recipe { es = "La ensalada", en = "Salad", dish = "dish_salad", level = 1, steps = new[] {
                S("Lava la lechuga.", "Wash the lettuce.", "la lechuga", 5), S("Corta dos tomates.", "Cut two tomatoes.", "el tomate", 0, 2),
                S("Pon la lechuga en el bol.", "Put the lettuce in the bowl.", "la lechuga", 4), S("Pon los tomates en el bol.", "Put the tomatoes in the bowl.", "el tomate", 4),
                S("Añade un poco de aceite.", "Add a little oil.", "el aceite", 4) } },
            new Recipe { es = "Los huevos fritos", en = "Fried eggs", dish = "dish_eggs", level = 1, steps = new[] {
                S("Pon aceite en la sartén.", "Put oil in the pan.", "el aceite", 1), S("Fríe dos huevos.", "Fry two eggs.", "el huevo", 1, 2),
                S("Añade sal.", "Add salt.", "la sal", 1) } },
            new Recipe { es = "La sopa de pescado", en = "Fish soup", dish = "dish_soup", level = 2, steps = new[] {
                S("Lava el pescado.", "Wash the fish.", "el pescado", 5), S("Corta el pescado.", "Cut the fish.", "el pescado", 0),
                S("Hierve agua en la olla.", "Boil water in the pot.", "el agua", 2), S("Pon el pescado en la olla.", "Put the fish in the pot.", "el pescado", 2),
                S("Corta una zanahoria y échala en la olla.", "Cut a carrot and throw it in the pot.", "la zanahoria", 0), S("…y ahora en la olla.", "...and now into the pot.", "la zanahoria", 2),
                S("Añade sal.", "Add salt.", "la sal", 2) } },
            new Recipe { es = "El pan", en = "Bread", dish = "bread", level = 2, steps = new[] {
                S("Pon la harina en el bol.", "Put the flour in the bowl.", "la harina", 4), S("Añade agua.", "Add water.", "el agua", 4),
                S("Añade un poco de sal.", "Add a little salt.", "la sal", 4), S("Hornea la masa.", "Bake the dough.", "la masa", 3) } },
            new Recipe { es = "La tortilla de patatas", en = "Spanish omelette", dish = "dish_tortilla", level = 3, steps = new[] {
                S("Corta tres patatas.", "Cut three potatoes.", "la patata", 0, 3), S("Fríe las patatas.", "Fry the potatoes.", "la patata", 1),
                S("Bate cuatro huevos.", "Beat four eggs.", "el huevo", 4, 4), S("Pon las patatas en el bol.", "Put the potatoes in the bowl.", "la patata", 4),
                S("Fríe la mezcla en la sartén.", "Fry the mixture in the pan.", "la mezcla", 1) } },
            new Recipe { es = "La tarta de manzana", en = "Apple tart", dish = "tart", level = 3, steps = new[] {
                S("Lava cuatro manzanas.", "Wash four apples.", "la manzana", 5), S("Corta las manzanas.", "Cut the apples.", "la manzana", 0, 4),
                S("Mezcla la harina con el azúcar.", "Mix the flour with the sugar.", "la harina", 4), S("…y el azúcar.", "...and the sugar.", "el azúcar", 4),
                S("Pon las manzanas en el bol.", "Put the apples in the bowl.", "la manzana", 4), S("Hornea la tarta.", "Bake the tart.", "la mezcla", 3) } },
            new Recipe { es = "El gazpacho", en = "Gazpacho", dish = "dish_gazpacho", level = 4, steps = new[] {
                S("Lava los tomates y el pepino.", "Wash the tomatoes and the cucumber.", "el tomate", 5), S("…y el pepino.", "...and the cucumber.", "el pepino", 5),
                S("Corta cinco tomates.", "Cut five tomatoes.", "el tomate", 0, 5), S("Corta el pepino en trozos.", "Cut the cucumber into pieces.", "el pepino", 0, 2),
                S("Pon los tomates y el pepino en el bol.", "Put the tomatoes and cucumber in the bowl.", "el tomate", 4), S("…el pepino también.", "...the cucumber too.", "el pepino", 4),
                S("Añade aceite y sal.", "Add oil and salt.", "el aceite", 4), S("…y la sal.", "...and the salt.", "la sal", 4) } },
        };
        static readonly string[] Extras = { "el queso", "el pan", "la cebolla", "el limón", "el ajo", "la leche", "el arroz" };

        Text title, steps, feedback, info;
        Transform ingredients, tools;
        Recipe recipe;
        int step, done, mistakes, spokenStep = -1;
        string held;
        bool finished;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -6), new Vector2(580, 330), "La cocina de Carmen", "Carmen's Kitchen");
            title = UIFactory.Label("Dish", W, new Vector2(-150, 104), new Vector2(240, 20), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            steps = UIFactory.Label("Steps", W, new Vector2(-150, 24), new Vector2(250, 140), "", UIFactory.Ink, TextAnchor.UpperLeft, 12);
            steps.supportRichText = true;
            info = UIFactory.Label("Info", W, new Vector2(140, 104), new Vector2(280, 16), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            ingredients = UIFactory.Rect("Ingredients", W, new Vector2(140, 52), Vector2.zero);
            tools = UIFactory.Rect("Tools", W, new Vector2(140, -40), Vector2.zero);
            feedback = UIFactory.Label("Feedback", W, new Vector2(0, -104), new Vector2(540, 20), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(0, -136), new Vector2(140, 22), "Salir", "Leave", UIFactory.Red, Close);
            for (int i = 0; i < Tools.Length; i++)
            {
                int t = i;
                UIFactory.Btn("Tool", tools, new Vector2(-92 + (i % 3) * 92, 16 - (i / 3) * 34), new Vector2(88, 30), Tools[i], new Color32(120, 110, 120, 255), () => UseTool(t));
            }
        }

        public void Begin()
        {
            var options = Array.FindAll(Recipes, r => r.level <= Mathf.Max(1, Lessons.Level));
            recipe = options[Random.Range(0, options.Length)];
            step = done = mistakes = 0;
            spokenStep = -1;
            held = null;
            finished = false;
            OpenWindow();
            title.text = recipe.es;
            var all = new List<string>();
            foreach (var s in recipe.steps) if (!all.Contains(s.ingredient)) all.Add(s.ingredient);
            while (all.Count < 8) { var e = Extras[Random.Range(0, Extras.Length)]; if (!all.Contains(e)) all.Add(e); }
            for (int i = all.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (all[i], all[j]) = (all[j], all[i]); }
            foreach (Transform c in ingredients) Destroy(c.gameObject);
            for (int i = 0; i < all.Count; i++)
            {
                string ing = all[i];
                UIFactory.Btn("Ing", ingredients, new Vector2(-100 + (i % 3) * 100, 24 - (i / 3) * 28), new Vector2(96, 24), ing, UIFactory.Teal, () =>
                {
                    held = ing;
                    feedback.color = UIFactory.Ink;
                    feedback.text = "Tienes: " + ing + ". Ahora elige un utensilio.";
                });
            }
            feedback.text = "Elige un ingrediente y luego un utensilio.";
            Show();
        }

        void Show()
        {
            var lines = new List<string>();
            for (int i = 0; i < recipe.steps.Length; i++)
            {
                string t = (i + 1) + ". " + recipe.steps[i].es;
                lines.Add(i < step ? "<color=#3c8c3c>✔ " + t + "</color>" : i == step ? "<b>▶ " + t + "</b>" + (recipe.steps[i].times > 1 ? "  (" + done + "/" + recipe.steps[i].times + ")" : "") : t);
            }
            steps.text = string.Join("\n", lines);
            if (step < recipe.steps.Length && step != spokenStep) { spokenStep = step; Speech.Play(recipe.steps[step].es, "es"); }
            info.text = "Errores " + mistakes + "/3   ·   Utensilios: " + string.Join(", ", ToolVerbs);
        }

        void UseTool(int t)
        {
            if (finished) return;
            if (held == null) { feedback.text = "Primero elige un ingrediente."; return; }
            var s = recipe.steps[step];
            if (held != s.ingredient || t != s.tool)
            {
                mistakes++;
                feedback.color = UIFactory.Red;
                feedback.text = "¡Uy! Eso no es lo que dice la receta.";
                if (mistakes >= 3) { Spoiled(); return; }
                Show();
                return;
            }
            done++;
            feedback.color = new Color32(40, 140, 60, 255);
            feedback.text = "¡Bien! (" + s.en + ")";
            if (done >= s.times) { step++; done = 0; held = null; }
            if (step >= recipe.steps.Length) { Cooked(); return; }
            Show();
        }

        void Cooked()
        {
            finished = true;
            Show();
            title.text = "¡" + recipe.es + " está listo!";
            GameState.AddItem(recipe.dish, 1);
            GameState.Reward(10 + recipe.steps.Length * 2, 2);
            GameState.AddXp(SkillType.Cooking, Lessons.Xp(10 + recipe.steps.Length * 3));
            GameState.AddXp(SkillType.Grammar, Lessons.Xp(recipe.steps.Length));
            Quests.Score("kitchen", 3 - mistakes);
            Quests.Count("cook");
            GameState.Save();
        }

        void Spoiled()
        {
            finished = true;
            title.text = "¡Se quemó! Inténtalo otra vez.";
            Quests.Played("kitchen");
            GameState.Save();
        }
    }

    // ===================================================================================== the apothecary
    /// <summary>
    /// La botica (Don Remedio): a patient says what hurts ("Me duele la rodilla", "Tengo tos"). Click that
    /// part of the body, then mix the two herbs the prescription names. Six patients. Trains the body,
    /// "me duele / me duelen", "tengo" and "estoy" + states. Rewards: potions. XP: Vocabulary + Crafting.
    /// </summary>
    public class ApothecaryGame : GameWindow
    {
        static readonly (string part, Vector2 pos)[] Parts =
        {
            ("la cabeza", new Vector2(0, 50)), ("el oído", new Vector2(22, 44)), ("la garganta", new Vector2(0, 26)), ("el brazo", new Vector2(-32, 8)),
            ("la mano", new Vector2(-34, -16)), ("el estómago", new Vector2(0, 0)), ("la rodilla", new Vector2(-10, -34)), ("el pie", new Vector2(-10, -54)),
        };
        static readonly (string complaint, string en, int part, string herbA, string herbB)[] Patients =
        {
            ("Me duele la cabeza.", "My head hurts.", 0, "la lavanda", "la menta"), ("Me duele el oído.", "My ear hurts.", 1, "el ajo", "la manzanilla"),
            ("Me duele la garganta.", "My throat hurts.", 2, "la miel", "el limón"), ("Tengo tos.", "I have a cough.", 2, "la miel", "el jengibre"),
            ("Me duele el brazo.", "My arm hurts.", 3, "el romero", "la lavanda"), ("Me duelen las manos.", "My hands hurt.", 4, "el romero", "la manzanilla"),
            ("Me duele el estómago.", "My stomach hurts.", 5, "la manzanilla", "la menta"), ("Estoy mareado.", "I'm dizzy.", 0, "el jengibre", "la menta"),
            ("Me duele la rodilla.", "My knee hurts.", 6, "el romero", "el jengibre"), ("Me duelen los pies.", "My feet hurt.", 7, "la lavanda", "el romero"),
            ("Tengo fiebre.", "I have a fever.", 0, "el limón", "la miel"), ("Tengo dolor de barriga.", "I have a tummy ache.", 5, "la menta", "el jengibre"),
        };
        static readonly string[] Herbs = { "la manzanilla", "la menta", "la miel", "el limón", "el jengibre", "el romero", "la lavanda", "el ajo" };

        Text patient, prescription, feedback, info;
        Transform body, herbs;
        int current, stage, round, right;
        readonly List<string> chosen = new List<string>();
        bool finished;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -6), new Vector2(560, 320), "La botica", "The Apothecary");
            info = UIFactory.Label("Info", W, new Vector2(0, 112), new Vector2(520, 16), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            UIFactory.Box("BodyBack", W, new Vector2(-150, -6), new Vector2(170, 210), new Color32(236, 226, 206, 255));
            body = UIFactory.Rect("Body", W, new Vector2(-150, -6), Vector2.zero);
            // a simple figure made of shapes, with invisible buttons on each part
            var skin = new Color32(236, 196, 160, 255); var cloth = new Color32(120, 150, 200, 255);
            UIFactory.Img("Head", body, new Vector2(0, 50), new Vector2(30, 30), skin, UIFactory.LoadSprite("Art/UI/minimap_mask"));
            UIFactory.Img("Neck", body, new Vector2(0, 30), new Vector2(10, 10), skin);
            UIFactory.Img("Chest", body, new Vector2(0, 6), new Vector2(40, 40), cloth);
            UIFactory.Img("ArmL", body, new Vector2(-28, 4), new Vector2(12, 38), cloth); UIFactory.Img("ArmR", body, new Vector2(28, 4), new Vector2(12, 38), cloth);
            UIFactory.Img("HandL", body, new Vector2(-30, -20), new Vector2(12, 12), skin); UIFactory.Img("HandR", body, new Vector2(30, -20), new Vector2(12, 12), skin);
            UIFactory.Img("LegL", body, new Vector2(-10, -38), new Vector2(14, 36), new Color32(80, 70, 90, 255)); UIFactory.Img("LegR", body, new Vector2(10, -38), new Vector2(14, 36), new Color32(80, 70, 90, 255));
            UIFactory.Img("FootL", body, new Vector2(-12, -60), new Vector2(18, 8), new Color32(60, 40, 30, 255)); UIFactory.Img("FootR", body, new Vector2(12, -60), new Vector2(18, 8), new Color32(60, 40, 30, 255));
            UIFactory.Img("Ear", body, new Vector2(16, 50), new Vector2(6, 10), skin);
            for (int i = 0; i < Parts.Length; i++)
            {
                int index = i;
                var b = UIFactory.Btn("Zone", body, Parts[i].pos, new Vector2(i == 1 ? 12 : 22, i == 1 ? 14 : 18), "", new Color(1, 1, 1, 0.01f), () => PickPart(index));
            }
            patient = UIFactory.Label("Patient", W, new Vector2(120, 70), new Vector2(300, 40), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            prescription = UIFactory.Label("Rx", W, new Vector2(120, 30), new Vector2(300, 30), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            herbs = UIFactory.Rect("Herbs", W, new Vector2(120, -30), Vector2.zero);
            feedback = UIFactory.Label("Feedback", W, new Vector2(120, -96), new Vector2(300, 30), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(120, -130), new Vector2(140, 22), "Salir", "Leave", UIFactory.Red, Close);
            UIFactory.ListenButton(W, new Vector2(256, 70), () => Patients[current].complaint, "es");
        }

        public void Begin()
        {
            OpenWindow();
            round = right = 0;
            finished = false;
            Next();
        }

        void Next()
        {
            foreach (Transform c in herbs) Destroy(c.gameObject);
            if (round >= 6) { Finish(); return; }
            round++;
            current = Random.Range(0, Patients.Length);
            stage = 0;
            chosen.Clear();
            patient.text = "«" + Patients[current].complaint + "»";
            Speech.Play(Patients[current].complaint, "es");
            prescription.text = "1. Toca dónde le duele.";
            info.text = "Paciente " + round + "/6   ·   Curados " + right;
        }

        void PickPart(int index)
        {
            if (finished || stage != 0) return;
            var p = Patients[current];
            if (index != p.part)
            {
                feedback.color = UIFactory.Red;
                feedback.text = "No... eso es " + Parts[index].part + ". (" + p.en + ")";
                return;
            }
            feedback.color = new Color32(40, 140, 60, 255);
            feedback.text = "¡Sí! " + Parts[index].part + ".";
            stage = 1;
            prescription.text = "2. Receta: mezcla " + p.herbA + " y " + p.herbB + ".";
            for (int i = 0; i < Herbs.Length; i++)
            {
                string h = Herbs[i];
                UIFactory.Btn("Herb", herbs, new Vector2(-108 + (i % 3) * 108, 26 - (i / 3) * 30), new Vector2(102, 26), h, UIFactory.Green, () => PickHerb(h));
            }
        }

        void PickHerb(string h)
        {
            if (stage != 1 || chosen.Contains(h)) return;
            var p = Patients[current];
            if (h != p.herbA && h != p.herbB)
            {
                feedback.color = UIFactory.Red;
                feedback.text = "¡Esa hierba no está en la receta!";
                Next();
                return;
            }
            chosen.Add(h);
            if (chosen.Count < 2) { feedback.text = "Bien. Falta otra."; return; }
            right++;
            feedback.color = new Color32(40, 140, 60, 255);
            feedback.text = "¡El paciente se siente mejor!";
            Next();
        }

        void Finish()
        {
            finished = true;
            patient.text = "¡Gracias, doctor! " + right + "/6";
            prescription.text = "";
            GameState.Reward(right * 6, 1 + right / 2);
            if (right >= 4) GameState.AddItem("potion_heal", 1);
            if (right == 6) GameState.AddItem("potion_mana", 1);
            GameState.AddXp(SkillType.Vocabulary, Lessons.Xp(right * 3));
            GameState.AddXp(SkillType.Crafting, Lessons.Xp(right * 2));
            Quests.Score("apothecary", right);
            GameState.Save();
        }
    }

    // ===================================================================================== the dressmaker
    /// <summary>
    /// La modista (Doña Aguja): dress the mannequin to a customer's order ("Quiero una falda roja y unas
    /// botas negras"). Pick each garment, then the dye pot whose label agrees with it: rojo, roja, rojos or
    /// rojas. Three customers. Trains clothes, colours and adjective agreement. XP: Vocabulary + Crafting.
    /// </summary>
    public class TailorGame : GameWindow
    {
        static readonly (string word, bool fem, bool plural, string en)[] Garments =
        {
            ("la camisa", true, false, "shirt"), ("la falda", true, false, "skirt"), ("el vestido", false, false, "dress"), ("los pantalones", false, true, "trousers"),
            ("el sombrero", false, false, "hat"), ("las botas", true, true, "boots"), ("la bufanda", true, false, "scarf"), ("la chaqueta", true, false, "jacket"),
            ("los guantes", false, true, "gloves"), ("los calcetines", false, true, "socks"),
        };
        static readonly (string m, string f, string mp, string fp, Color32 c)[] Colours =
        {
            ("rojo", "roja", "rojos", "rojas", new Color32(210, 60, 60, 255)), ("negro", "negra", "negros", "negras", new Color32(40, 40, 46, 255)),
            ("blanco", "blanca", "blancos", "blancas", new Color32(244, 244, 240, 255)), ("amarillo", "amarilla", "amarillos", "amarillas", new Color32(240, 210, 70, 255)),
            ("morado", "morada", "morados", "moradas", new Color32(140, 80, 190, 255)), ("azul", "azul", "azules", "azules", new Color32(70, 110, 210, 255)),
            ("verde", "verde", "verdes", "verdes", new Color32(80, 160, 80, 255)), ("gris", "gris", "grises", "grises", new Color32(140, 140, 150, 255)),
        };

        static string Form(int colour, int garment)
        {
            var c = Colours[colour]; var g = Garments[garment];
            return g.plural ? (g.fem ? c.fp : c.mp) : (g.fem ? c.f : c.m);
        }

        Text order, feedback, info;
        Transform rack, pots, worn;
        readonly List<(int garment, int colour)> wanted = new List<(int, int)>();
        readonly List<int> made = new List<int>();
        int picked = -1, round, right, mistakes;
        bool finished;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -6), new Vector2(560, 320), "La modista", "The Dressmaker");
            info = UIFactory.Label("Info", W, new Vector2(0, 112), new Vector2(520, 16), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            order = UIFactory.Label("Order", W, new Vector2(0, 86), new Vector2(520, 36), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            rack = UIFactory.Rect("Rack", W, new Vector2(-130, 10), Vector2.zero);
            pots = UIFactory.Rect("Pots", W, new Vector2(130, 10), Vector2.zero);
            UIFactory.Box("WornBack", W, new Vector2(130, -64), new Vector2(240, 46), new Color32(236, 226, 206, 255));
            worn = UIFactory.Rect("Worn", W, new Vector2(130, -64), Vector2.zero);
            feedback = UIFactory.Label("Feedback", W, new Vector2(-130, -64), new Vector2(240, 40), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(0, -130), new Vector2(140, 22), "Salir", "Leave", UIFactory.Red, Close);
        }

        public void Begin()
        {
            OpenWindow();
            round = right = 0;
            finished = false;
            Next();
        }

        void Next()
        {
            foreach (Transform c in rack) Destroy(c.gameObject);
            foreach (Transform c in pots) Destroy(c.gameObject);
            foreach (Transform c in worn) Destroy(c.gameObject);
            if (round >= 3) { Finish(); return; }
            round++;
            wanted.Clear(); made.Clear(); picked = -1; mistakes = 0;
            int n = Lessons.Level >= 3 ? 3 : 2;
            while (wanted.Count < n)
            {
                int g = Random.Range(0, Garments.Length);
                if (!wanted.Exists(w => w.garment == g)) wanted.Add((g, Random.Range(0, Colours.Length)));
            }
            var parts = wanted.ConvertAll(w => Article(w.garment) + " " + Garments[w.garment].word.Substring(Garments[w.garment].word.IndexOf(' ') + 1) + " " + Form(w.colour, w.garment));
            order.text = "«Quiero " + (parts.Count == 2 ? parts[0] + " y " + parts[1] : parts[0] + ", " + parts[1] + " y " + parts[2]) + ".»";
            info.text = "Cliente " + round + "/3   ·   Bien vestidos " + right;
            Speech.Play(order.text.Trim('«', '»'), "es");
            for (int i = 0; i < Garments.Length; i++)
            {
                int g = i;
                UIFactory.Btn("Garment", rack, new Vector2(-62 + (i % 2) * 124, 66 - (i / 2) * 28), new Vector2(118, 24), Garments[i].word, UIFactory.Teal, () => PickGarment(g));
            }
            feedback.text = "1. Elige una prenda.";
        }

        static string Article(int g) => Garments[g].plural ? (Garments[g].fem ? "unas" : "unos") : (Garments[g].fem ? "una" : "un");

        void PickGarment(int g)
        {
            if (finished) return;
            if (!wanted.Exists(w => w.garment == g)) { mistakes++; feedback.color = UIFactory.Red; feedback.text = "El cliente no pidió " + Garments[g].word + "."; Check(); return; }
            if (made.Contains(g)) return;
            picked = g;
            feedback.color = UIFactory.Ink;
            feedback.text = "2. Elige el tinte para " + Garments[g].word + ".";
            foreach (Transform c in pots) Destroy(c.gameObject);
            int colour = wanted.Find(w => w.garment == g).colour;
            var labels = new List<string> { Colours[colour].m, Colours[colour].f, Colours[colour].mp, Colours[colour].fp };
            labels = new List<string>(new HashSet<string>(labels));
            while (labels.Count < 4) { var other = Colours[Random.Range(0, Colours.Length)]; string l = Garments[g].plural ? other.mp : other.m; if (!labels.Contains(l)) labels.Add(l); }
            for (int i = labels.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (labels[i], labels[j]) = (labels[j], labels[i]); }
            for (int i = 0; i < labels.Count; i++)
            {
                string label = labels[i];
                UIFactory.Btn("Pot", pots, new Vector2(-58 + (i % 2) * 116, 50 - (i / 2) * 34), new Vector2(110, 30), label, new Color32(150, 120, 90, 255), () => Dye(label));
            }
        }

        void Dye(string label)
        {
            if (picked < 0) return;
            var w = wanted.Find(x => x.garment == picked);
            if (label != Form(w.colour, picked))
            {
                mistakes++;
                feedback.color = UIFactory.Red;
                feedback.text = "«" + label + "» no concuerda con " + Garments[picked].word + ".";
                Check();
                return;
            }
            made.Add(picked);
            var chip = UIFactory.Box("Chip", worn, new Vector2(-80 + (made.Count - 1) * 80, 0), new Vector2(74, 30), Colours[w.colour].c);
            UIFactory.Label("T", chip.transform, Vector2.zero, new Vector2(70, 26), Garments[picked].word.Substring(Garments[picked].word.IndexOf(' ') + 1), w.colour == 2 ? UIFactory.Ink : Color.white, TextAnchor.MiddleCenter, 12);
            foreach (Transform c in pots) Destroy(c.gameObject);
            picked = -1;
            feedback.color = new Color32(40, 140, 60, 255);
            feedback.text = "¡Perfecto!";
            if (made.Count == wanted.Count) { right++; Invoke(nameof(Next), 0.8f); }
        }

        void Check()
        {
            if (mistakes >= 3) { feedback.text = "El cliente se va enfadado..."; Invoke(nameof(Next), 1.2f); }
        }

        void Finish()
        {
            finished = true;
            order.text = "¡Qué elegancia! " + right + "/3 clientes contentos";
            GameState.Reward(right * 12, right);
            GameState.AddXp(SkillType.Vocabulary, Lessons.Xp(right * 5));
            GameState.AddXp(SkillType.Crafting, Lessons.Xp(right * 3));
            Quests.Score("tailor", right);
            GameState.Save();
        }
    }

    // ===================================================================================== the mural
    /// <summary>
    /// El mural (Maestro Pincel, at the wall by the post office): paint a village scene by instructions,
    /// "Pinta de verde el árbol que está a la derecha de la casa". The colour buttons only say the colour's
    /// name; the paint shows when it lands. Trains colours and prepositions of place. XP: Reading + Crafting.
    /// </summary>
    public class MuralGame : GameWindow
    {
        class Part { public string id; public Vector2 pos, size; public bool round; }
        static readonly Part[] Scene =
        {
            new Part { id = "sky", pos = new Vector2(0, 50), size = new Vector2(300, 90) },
            new Part { id = "mountain", pos = new Vector2(-70, 28), size = new Vector2(120, 50) },
            new Part { id = "cloud", pos = new Vector2(-70, 76), size = new Vector2(60, 22), round = true },
            new Part { id = "sun", pos = new Vector2(110, 76), size = new Vector2(30, 30), round = true },
            new Part { id = "grass", pos = new Vector2(0, -50), size = new Vector2(300, 60) },
            new Part { id = "house", pos = new Vector2(10, -10), size = new Vector2(70, 50) },
            new Part { id = "roof", pos = new Vector2(10, 22), size = new Vector2(84, 16) },
            new Part { id = "door", pos = new Vector2(10, -24), size = new Vector2(16, 22) },
            new Part { id = "treeL", pos = new Vector2(-90, -16), size = new Vector2(30, 46), round = true },
            new Part { id = "treeR", pos = new Vector2(100, -16), size = new Vector2(30, 46), round = true },
            new Part { id = "river", pos = new Vector2(-40, -66), size = new Vector2(150, 14) },
            new Part { id = "flower", pos = new Vector2(70, -58), size = new Vector2(12, 12), round = true },
        };
        static readonly (string es, string en, string part, int colour)[] Steps =
        {
            ("Pinta el cielo de azul.", "Paint the sky blue.", "sky", 0), ("Pinta de blanco la nube que está encima de la montaña.", "Paint the cloud above the mountain white.", "cloud", 4),
            ("El sol es amarillo.", "The sun is yellow.", "sun", 2), ("Pinta la montaña de gris.", "Paint the mountain grey.", "mountain", 6),
            ("La hierba es verde.", "The grass is green.", "grass", 1), ("Pinta el tejado de rojo.", "Paint the roof red.", "roof", 3),
            ("La casa que está debajo del tejado es blanca.", "The house under the roof is white.", "house", 4), ("Pinta la puerta de marrón.", "Paint the door brown.", "door", 5),
            ("Pinta de verde el árbol que está a la izquierda de la casa.", "Paint the tree to the left of the house green.", "treeL", 1),
            ("El árbol a la derecha de la casa es naranja: ¡es otoño!", "The tree to the right of the house is orange: it's autumn!", "treeR", 7),
            ("El río, debajo de todo, es azul.", "The river, below everything, is blue.", "river", 0), ("La flor que está al lado del río es rosa.", "The flower beside the river is pink.", "flower", 8),
        };
        static readonly (string es, Color32 c)[] Paints =
        {
            ("azul", new Color32(90, 140, 220, 255)), ("verde", new Color32(80, 160, 80, 255)), ("amarillo", new Color32(250, 220, 80, 255)),
            ("rojo", new Color32(200, 60, 50, 255)), ("blanco", new Color32(250, 250, 248, 255)), ("marrón", new Color32(130, 90, 56, 255)),
            ("gris", new Color32(150, 150, 160, 255)), ("naranja", new Color32(240, 140, 50, 255)), ("rosa", new Color32(240, 150, 190, 255)),
        };

        Text instruction, feedback, info;
        readonly Dictionary<string, Image> parts = new Dictionary<string, Image>();
        int step, colour = -1, right;
        bool finished;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -6), new Vector2(600, 330), "El mural", "The Mural");
            info = UIFactory.Label("Info", W, new Vector2(0, 118), new Vector2(540, 16), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            instruction = UIFactory.Label("Instr", W, new Vector2(0, 98), new Vector2(540, 20), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            var canvasRect = UIFactory.Box("Wall", W, new Vector2(-116, -18), new Vector2(310, 190), new Color32(200, 190, 170, 255)).transform;
            foreach (var p in Scene)
            {
                var img = UIFactory.Img(p.id, canvasRect, p.pos, p.size, new Color32(252, 250, 244, 255), p.round ? UIFactory.LoadSprite("Art/UI/minimap_mask") : null);
                var outline = img.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color32(60, 50, 44, 255);
                string id = p.id;
                var b = img.gameObject.AddComponent<Button>();
                img.raycastTarget = true;
                b.onClick.AddListener(() => Paint(id));
                parts[p.id] = img;
            }
            for (int i = 0; i < Paints.Length; i++)
            {
                int c = i;
                UIFactory.Btn("Paint", W, new Vector2(128 + (i % 2) * 96, 66 - (i / 2) * 30), new Vector2(90, 26), Paints[i].es, new Color32(130, 120, 110, 255), () => { colour = c; feedback.text = "Pincel: " + Paints[c].es; });
            }
            feedback = UIFactory.Label("Feedback", W, new Vector2(176, -96), new Vector2(190, 30), "", UIFactory.Ink, TextAnchor.MiddleCenter, 12);
            UIFactory.LBtn("Leave", W, new Vector2(176, -130), new Vector2(140, 22), "Salir", "Leave", UIFactory.Red, Close);
        }

        public void Begin()
        {
            OpenWindow();
            foreach (var kv in parts) kv.Value.color = new Color32(252, 250, 244, 255);
            step = right = 0;
            colour = -1;
            finished = false;
            Show();
        }

        void Show()
        {
            if (step >= Steps.Length) { Finish(); return; }
            instruction.text = Steps[step].es;
            Speech.Play(Steps[step].es, "es");
            info.text = "Paso " + (step + 1) + "/" + Steps.Length + "   ·   Bien " + right + "   ·   Elige un color y luego la parte del dibujo";
        }

        void Paint(string id)
        {
            if (finished || colour < 0) { feedback.text = "Primero elige un color."; return; }
            parts[id].color = Paints[colour].c;
            var s = Steps[step];
            bool ok = id == s.part && colour == s.colour;
            if (ok) right++;
            else parts[s.part].color = Paints[s.colour].c;                 // the master fixes it for you
            feedback.color = ok ? (Color)new Color32(40, 140, 60, 255) : UIFactory.Red;
            feedback.text = ok ? "¡Precioso!" : "Así no... (" + s.en + ")";
            step++;
            Show();
        }

        void Finish()
        {
            finished = true;
            instruction.text = "¡Qué mural tan bonito! " + right + "/" + Steps.Length;
            GameState.Reward(right * 4, 1 + right / 3);
            GameState.AddXp(SkillType.Reading, Lessons.Xp(right * 3));
            GameState.AddXp(SkillType.Crafting, Lessons.Xp(right * 2));
            Quests.Score("mural", right);
            GameState.Save();
        }
    }

    // ===================================================================================== haggling
    /// <summary>
    /// El regateo (the pedlar in the plaza): he sells one rare item, and only by haggling. His prices are
    /// spoken in words ("ochocientos cincuenta"); you set your offer in numbers. His replies tell you how
    /// close you are. Insult him and he packs up. Trains big numbers and reading for meaning. XP: Trading.
    /// </summary>
    public class HaggleGame : GameWindow
    {
        static readonly string[] Wares = { "gem_ruby", "gem_emerald", "pet_parrot", "hat_fishing", "rod_carbon", "relic_coin", "gem_sapphire", "bait_squid" };

        Text item, says, offerText, info;
        string ware;
        int ask, floor, offer, patience;
        bool done;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -6), new Vector2(520, 300), "El buhonero", "The Pedlar");
            item = UIFactory.Label("Item", W, new Vector2(0, 92), new Vector2(480, 20), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            says = UIFactory.Label("Says", W, new Vector2(0, 52), new Vector2(480, 50), "", UIFactory.Ink, TextAnchor.MiddleCenter, 16);
            info = UIFactory.Label("Info", W, new Vector2(0, 112), new Vector2(480, 16), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            offerText = UIFactory.Label("Offer", W, new Vector2(0, 6), new Vector2(200, 30), "", UIFactory.Gold, TextAnchor.MiddleCenter, 24, true);
            int[] steps = { -100, -10, -1, 1, 10, 100 };
            for (int i = 0; i < steps.Length; i++)
            {
                int d = steps[i];
                UIFactory.Btn("Step", W, new Vector2(-200 + i * 80, -30), new Vector2(72, 26), (d > 0 ? "+" : "") + d, d > 0 ? UIFactory.Green : UIFactory.Red, () => { if (!done) { offer = Mathf.Max(1, offer + d); offerText.text = offer + " oro"; } });
            }
            UIFactory.LBtn("Offer", W, new Vector2(-80, -72), new Vector2(150, 28), "Ofrecer", "Make the offer", UIFactory.Gold, Offer);
            UIFactory.LBtn("Leave", W, new Vector2(80, -72), new Vector2(150, 28), "Irse", "Walk away", UIFactory.Red, Close);
        }

        public void Begin()
        {
            OpenWindow();
            ware = Wares[Random.Range(0, Wares.Length)];
            var def = ItemDatabase.Get(ware);
            int value = Mathf.Max(60, def.price > 0 ? def.price : def.sellPrice * 3);
            ask = Mathf.RoundToInt(value * Random.Range(1.3f, 1.8f) / 5) * 5;
            floor = Mathf.RoundToInt(ask * Random.Range(0.55f, 0.72f));
            offer = Mathf.RoundToInt(ask * 0.4f / 10) * 10;
            patience = 5;
            done = false;
            item.text = "Vende: " + def.spanish + " (" + def.english + ")";
            says.text = "«¡Una ganga! Para ti, solo " + Numbers.Words(ask) + " monedas.»";
            Speech.Play(says.text.Trim('«', '»'), "es");
            offerText.text = offer + " oro";
            info.text = "Paciencia " + new string('●', patience);
        }

        void Offer()
        {
            if (done) return;
            if (GameState.Data.stats.gold < offer) { says.text = "«¡Pero si no tienes tanto oro!»"; return; }
            if (offer >= floor)
            {
                done = true;
                GameState.Data.stats.AddGold(-offer);
                GameState.AddItem(ware);
                int saved = ask - offer;
                says.text = "«¡Trato hecho!» (Te ahorraste " + saved + " oro.)";
                GameState.AddXp(SkillType.Trading, Lessons.Xp(10 + saved / 20));
                GameState.AddXp(SkillType.Listening, Lessons.Xp(5));
                Quests.Score("haggle", saved * 100 / Mathf.Max(1, ask));
                GameState.Save();
                return;
            }
            float ratio = offer / (float)floor;
            patience -= ratio < 0.6f ? 2 : 1;
            ask = Mathf.Max(floor, Mathf.RoundToInt((ask + floor) / 2f / 5) * 5);
            says.text = ratio < 0.6f ? "«¡Qué insulto! Mi precio es " + Numbers.Words(ask) + ".»"
                      : ratio < 0.85f ? "«Es muy poco. Te lo dejo en " + Numbers.Words(ask) + ".»"
                      : "«¡Casi! Un poco más... " + Numbers.Words(ask) + ".»";
            info.text = "Paciencia " + new string('●', Mathf.Max(0, patience));
            Speech.Play(says.text.Trim('«', '»', '.'), "es");
            if (patience <= 0)
            {
                done = true;
                says.text = "«¡Me voy! No se puede hablar contigo.»";
                Quests.Played("haggle");
            }
        }
    }

    // ===================================================================================== the gym
    /// <summary>
    /// El gimnasio (Sargento Músculo, at the punching bag): your sparring partner calls what's coming a beat
    /// before it lands: "¡Izquierda!" (A or ←), "¡Derecha!" (D or →), "¡Agáchate!" (S or ↓), "¡Golpea!" (Space).
    /// Trick calls like "¡No te agaches!" mean do nothing. 20 calls. 15+ right gives +1 Fuerza (Strength),
    /// which adds to your fists and weapons. Trains commands and quick reading. XP: Combat.
    /// </summary>
    public class GymGame : GameWindow
    {
        static readonly (string es, int key)[] Calls =
        {
            ("¡Izquierda!", 0), ("¡Derecha!", 1), ("¡Agáchate!", 2), ("¡Golpea!", 3), ("¡Esquiva a la izquierda!", 0), ("¡Esquiva a la derecha!", 1),
            ("¡Abajo!", 2), ("¡Pega ya!", 3), ("¡No te agaches!", -1), ("¡No golpees!", -1), ("¡Quieto!", -1),
        };

        Text call, info, feedback;
        Image timerBar;
        int round, right, current;
        float callTime, timer, pause;
        bool playing, answered;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -6), new Vector2(500, 260), "El gimnasio", "The Gym");
            info = UIFactory.Label("Info", W, new Vector2(0, 86), new Vector2(460, 16), "", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            call = UIFactory.Label("Call", W, new Vector2(0, 40), new Vector2(460, 40), "", UIFactory.Red, TextAnchor.MiddleCenter, 24, true);
            UIFactory.Box("TimerBack", W, new Vector2(0, 6), new Vector2(304, 10), UIFactory.Faded);
            timerBar = UIFactory.Img("Timer", W, new Vector2(0, 6), new Vector2(300, 6), UIFactory.Gold);
            UIFactory.LLabel("Keys", W, new Vector2(0, -24), new Vector2(460, 16), "A / ← izquierda   ·   D / → derecha   ·   S / ↓ agáchate   ·   Espacio golpea",
                "A / ← left   ·   D / → right   ·   S / ↓ duck   ·   Space hit", UIFactory.Faded, TextAnchor.MiddleCenter, 12);
            feedback = UIFactory.Label("Feedback", W, new Vector2(0, -56), new Vector2(460, 20), "", UIFactory.Ink);
            UIFactory.LBtn("Leave", W, new Vector2(0, -100), new Vector2(140, 22), "Salir", "Leave", UIFactory.Red, Close);
        }

        public void Begin()
        {
            OpenWindow();
            round = right = 0;
            playing = true;
            pause = 1.2f;
            call.text = "¿Preparado?";
            feedback.text = "";
        }

        void Next()
        {
            if (round >= 20) { Finish(); return; }
            round++;
            current = Random.Range(0, Lessons.Level >= 2 ? Calls.Length : 8);
            call.text = Calls[current].es;
            Speech.Play(Calls[current].es, "es");
            callTime = Mathf.Max(0.75f, 1.6f - round * 0.04f);
            timer = callTime;
            answered = false;
            info.text = "Golpe " + round + "/20   ·   Aciertos " + right;
        }

        void Answer(int key)
        {
            if (answered) return;
            answered = true;
            bool ok = key == Calls[current].key;
            if (ok) right++;
            feedback.color = ok ? (Color)new Color32(40, 140, 60, 255) : UIFactory.Red;
            feedback.text = ok ? "¡Bien!" : key == -1 ? "¡Te dieron!" : "¡Mal! Era: " + Calls[current].es;
            pause = 0.45f;
        }

        void Finish()
        {
            playing = false;
            bool stronger = right >= 15;
            call.text = (stronger ? "¡Más fuerte! " : "¡Buen entrenamiento! ") + right + "/20";
            if (stronger) { GameState.Data.stats.strength++; GameState.Say("Fuerza +1 (ahora " + GameState.Data.stats.strength + ")"); }
            GameState.Reward(right * 2, right / 5);
            GameState.AddXp(SkillType.Combat, Lessons.Xp(right * 3));
            GameState.AddXp(SkillType.Listening, Lessons.Xp(right * 2));      // the calls are heard, not read
            Quests.Score("gym", right);
            GameState.Save();
        }

        protected override void Update()
        {
            base.Update();
            if (!Open || !playing) return;
            if (pause > 0) { pause -= Time.deltaTime; if (pause <= 0) Next(); return; }
            timer -= Time.deltaTime;
            timerBar.rectTransform.sizeDelta = new Vector2(300 * Mathf.Clamp01(timer / callTime), 6);
            if (!answered)
            {
                if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) Answer(0);
                else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) Answer(1);
                else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) Answer(2);
                else if (Input.GetKeyDown(KeyCode.Space)) Answer(3);
            }
            if (timer <= 0 && !answered) Answer(-1);
        }
    }
}

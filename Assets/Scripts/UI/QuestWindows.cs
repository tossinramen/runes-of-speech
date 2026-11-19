using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LLG
{
    /// <summary>A quest offered by a villager (Aceptar / Más tarde), or one being handed in (Completar).</summary>
    public class QuestOffer : GameWindow
    {
        Text title, body, objectives, rewards;
        Transform buttons;
        Quests.Quest quest;
        Action after;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -4), new Vector2(460, 300), "Misión", "Quest");
            title = UIFactory.Label("Name", W, new Vector2(0, 100), new Vector2(420, 24), "", UIFactory.Purple, TextAnchor.MiddleCenter, 24, true);
            body = UIFactory.Label("Body", W, new Vector2(0, 52), new Vector2(420, 70), "", UIFactory.Ink, TextAnchor.UpperLeft, 12);
            body.supportRichText = true;
            objectives = UIFactory.Label("Objectives", W, new Vector2(0, -16), new Vector2(420, 60), "", UIFactory.Ink, TextAnchor.UpperLeft, 12);
            rewards = UIFactory.Label("Rewards", W, new Vector2(0, -70), new Vector2(420, 32), "", new Color32(150, 100, 30, 255), TextAnchor.UpperLeft, 12);
            buttons = UIFactory.Rect("Buttons", W, new Vector2(0, -122), Vector2.zero);
        }

        public static string Rich(string text)
        {
            // **bold** in quest text -> rich text
            var parts = text.Split(new[] { "**" }, StringSplitOptions.None);
            for (int i = 1; i < parts.Length; i += 2) parts[i] = "<color=#6a3fb0>" + parts[i] + "</color>";
            return string.Join("", parts);
        }

        string RewardText(Quests.Quest q)
        {
            string r = "Recompensa: " + GameState.Short(Quests.XpFor(q)) + " XP  ·  " + GameState.Short(Quests.GoldFor(q)) + " oro";
            if (q.lexa > 0) r += "  ·  " + q.lexa + " Lexa";
            if (!string.IsNullOrEmpty(q.item)) r += "  ·  " + ItemDatabase.Get(q.item)?.spanish + (q.itemCount > 1 ? " ×" + q.itemCount : "");
            return r;
        }

        /// <summary>Offers a quest (handIn false) or shows one ready to hand in (handIn true).</summary>
        public void Show(Quests.Quest q, bool handIn, Action whenClosed = null)
        {
            quest = q;
            after = whenClosed;
            OpenWindow();
            title.text = q.es + "  (Nv " + q.level + ")";
            foreach (Transform c in buttons) Destroy(c.gameObject);
            if (handIn)
            {
                body.text = !string.IsNullOrEmpty(q.doneEs) ? q.doneEs + "\n<i>" + q.doneEn + "</i>" : "¡Muy bien! Has terminado: " + q.en + ".";
                objectives.text = "";
                rewards.text = RewardText(q);
                UIFactory.LBtn("Done", buttons, Vector2.zero, new Vector2(160, 26), "Completar", "Complete", UIFactory.Green, () =>
                {
                    Quests.Finish(q);
                    Close();
                });
            }
            else
            {
                body.text = Rich(q.textEn);
                var lines = new List<string>();
                foreach (var o in q.objectives) lines.Add("•  " + o.es + "   (" + o.en + ")" + (o.count > 1 && !o.IsScore ? "  0/" + o.count : ""));
                if (q.turnIn != '\0' && q.turnIn != q.giver) lines.Add("•  Entrega la misión a: " + VillageController.Instance.NameOf(q.turnIn));
                objectives.text = string.Join("\n", lines);
                rewards.text = RewardText(q);
                UIFactory.LBtn("Accept", buttons, new Vector2(-90, 0), new Vector2(160, 26), "Aceptar", "Accept", UIFactory.Green, () =>
                {
                    Quests.Accept(q);
                    Close();
                });
                UIFactory.LBtn("Later", buttons, new Vector2(90, 0), new Vector2(160, 26), "Más tarde", "Later", UIFactory.Faded, Close);
            }
            translate.Set(translate.English);
        }

        protected override void OnClosed()
        {
            var a = after;
            after = null;
            a?.Invoke();
        }
    }

    /// <summary>The quest log (J): active quests with their objectives and progress, and the finished ones.</summary>
    public class QuestLog : GameWindow
    {
        Transform list, detail;
        int selected = -1;
        bool showDone;

        protected override bool ToggleKeyPressed => Keybinds.Down(GameAction.Quests);

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -4), new Vector2(580, 320), "Diario de misiones", "Quest Log");
            UIFactory.LBtn("Active", W, new Vector2(-220, 104), new Vector2(100, 20), "Activas", "Active", UIFactory.Teal, () => { showDone = false; selected = -1; Rebuild(); });
            UIFactory.LBtn("Done", W, new Vector2(-114, 104), new Vector2(100, 20), "Hechas", "Done", UIFactory.Teal, () => { showDone = true; selected = -1; Rebuild(); });
            UIFactory.Img("Divider", W, new Vector2(-46, -20), new Vector2(2, 236), new Color32(200, 170, 120, 255));
            list = UIFactory.Rect("List", W, Vector2.zero, Vector2.zero);
            detail = UIFactory.Rect("Detail", W, Vector2.zero, Vector2.zero);
            Quests.Changed += Rebuild;
        }

        void OnDestroy() => Quests.Changed -= Rebuild;

        public void Toggle()
        {
            if (Open) { Close(); return; }
            OpenWindow();
            Rebuild();
        }

        /// <summary>Opens the log on one quest (clicked in the tracker). Works for quests not taken yet, too.</summary>
        public void ShowQuest(int id)
        {
            showDone = Quests.Done(id);
            selected = id;
            if (!Open) OpenWindow();
            Rebuild();
        }

        void Rebuild()
        {
            if (!Open) return;
            foreach (Transform c in list) Destroy(c.gameObject);
            foreach (Transform c in detail) Destroy(c.gameObject);
            var ids = new List<int>();
            if (showDone) ids.AddRange(GameState.Data.questsDone);
            else foreach (var active in GameState.Data.quests) ids.Add(active.id);
            if (ids.Count == 0)
                UIFactory.LLabel("Empty", list, new Vector2(-166, 60), new Vector2(220, 40), showDone ? "Aún no has terminado ninguna." : "No tienes misiones. Busca gente con  !  encima.",
                    showDone ? "None finished yet." : "No quests. Look for people with a ! over their head.", UIFactory.Faded);
            if (selected < 0 && ids.Count > 0) selected = ids[ids.Count - 1];
            for (int i = 0; i < ids.Count && i < 13; i++)
            {
                var q = Quests.Get(ids[ids.Count - 1 - i]);
                if (q == null) continue;
                int id = q.id;
                bool ready = !showDone && Quests.Complete(q);
                var b = UIFactory.Btn("Quest", list, new Vector2(-166, 78 - i * 18), new Vector2(232, 16), "", id == selected ? UIFactory.Gold : new Color32(246, 236, 214, 255),
                    () => { selected = id; Rebuild(); });
                UIFactory.Label("Name", b.transform, new Vector2(0, 1), new Vector2(226, 14), (ready ? "✔ " : "") + q.es + "  (" + q.level + ")", UIFactory.Ink, TextAnchor.MiddleLeft, 12);
            }
            var sel = Quests.Get(selected);
            if (sel == null) { translate.Set(translate.English); return; }
            UIFactory.LLabel("Title", detail, new Vector2(120, 88), new Vector2(320, 20), sel.es, sel.en, UIFactory.Purple, TextAnchor.MiddleLeft, 16);
            UIFactory.LLabel("Level", detail, new Vector2(120, 72), new Vector2(320, 14), "Nivel " + sel.level + "   ·   pulsa el globo para ver el inglés",
                "Level " + sel.level + "   ·   " + sel.es, UIFactory.Faded, TextAnchor.MiddleLeft, 12);
            var text = UIFactory.Label("Text", detail, new Vector2(120, 32), new Vector2(320, 60), QuestOffer.Rich(sel.textEn), UIFactory.Ink, TextAnchor.UpperLeft, 12);
            text.supportRichText = true;
            var st = Quests.Active(sel.id);
            float y = -12;
            for (int i = 0; i < sel.objectives.Length; i++)
            {
                var o = sel.objectives[i];
                bool finished = Quests.Done(sel.id) || (Quests.IsDaily(sel) && GameState.Data.dailyDone.Contains(sel.id));
                int p = st != null ? Quests.Progress(sel, st, i) : finished ? o.count : 0;
                bool ok = p >= o.count;
                string count = o.count > 1 ? "  " + Math.Min(p, o.count) + "/" + o.count : "";
                UIFactory.LLabel("Obj", detail, new Vector2(120, y), new Vector2(320, 14), (ok ? "✔ " : "•  ") + o.es + count, (ok ? "✔ " : "•  ") + o.en + count,
                    ok ? new Color32(40, 140, 60, 255) : (Color)UIFactory.Ink, TextAnchor.MiddleLeft, 12);
                y -= 15;
            }
            if (st == null && Quests.CanTake(sel) && sel.giver != '\0')
            {
                string giver = sel.giver == 'Ю' ? "el tablón del ayuntamiento" : village.NameOf(sel.giver);
                UIFactory.LLabel("Giver", detail, new Vector2(120, y - 4), new Vector2(320, 14), "!  Habla con " + giver + " para aceptarla.",
                    "!  Talk to " + (sel.giver == 'Ю' ? "the town hall board" : giver) + " to accept it." + (Quests.LevelOk(sel) ? "" : " (Level " + sel.level + " needed.)"),
                    UIFactory.Teal, TextAnchor.MiddleLeft, 12);
            }
            if (st != null)
            {
                string who = sel.turnIn == '\0' ? "" : village.NameOf(sel.turnIn);
                UIFactory.LLabel("TurnIn", detail, new Vector2(120, y - 4), new Vector2(320, 14),
                    sel.turnIn == '\0' ? "Se completa sola." : "?  Entregar a: " + who, sel.turnIn == '\0' ? "Completes by itself." : "?  Hand in to: " + who,
                    UIFactory.Teal, TextAnchor.MiddleLeft, 12);
                int id = sel.id;
                UIFactory.LBtn("Track", detail, new Vector2(60, -116), new Vector2(110, 20), GameState.Data.questsTracked.Contains(id) ? "Ocultar" : "Seguir",
                    GameState.Data.questsTracked.Contains(id) ? "Untrack" : "Track", UIFactory.Blue, () =>
                    {
                        if (!GameState.Data.questsTracked.Remove(id)) GameState.Data.questsTracked.Add(id);
                        Rebuild();
                    });
                UIFactory.LBtn("Abandon", detail, new Vector2(180, -116), new Vector2(110, 20), "Abandonar", "Abandon", UIFactory.Red, () => { Quests.Abandon(id); selected = -1; });
            }
            translate.Set(translate.English);
        }
    }

    /// <summary>
    /// The quest tracker, under the minimap and centred with it. Active quests show their next steps and
    /// "? name" = who to hand them in to; "! name" lines are quests you can pick up. Click any entry to open it
    /// in the quest log (with the translate button for English).
    /// </summary>
    public class QuestTracker : MonoBehaviour
    {
        const float Width = 106, CentreX = 266, Top = 30;     // the minimap is centred at x 266 (Hud.MapCentre)
        RectTransform root;
        float refresh;
        string shown = "";

        public void Build(Transform canvas)
        {
            root = UIFactory.Rect("QuestTracker", canvas, new Vector2(CentreX, Top), new Vector2(Width, 10));
            root.pivot = new Vector2(0.5f, 1f);
            root.anchoredPosition = new Vector2(CentreX, Top);
        }

        struct Entry { public int id; public string text; }

        void Update()
        {
            refresh -= Time.unscaledDeltaTime;
            if (refresh > 0 || GameState.Data == null || VillageController.Instance == null) return;
            refresh = 0.4f;
            var v = VillageController.Instance;
            var entries = new List<Entry>();

            // active quests: tracked first, at most three
            var order = new List<QuestState>();
            foreach (var st in GameState.Data.quests) if (GameState.Data.questsTracked.Contains(st.id)) order.Add(st);
            foreach (var st in GameState.Data.quests) if (!order.Contains(st)) order.Add(st);
            foreach (var st in order)
            {
                if (entries.Count >= 3) break;
                var q = Quests.Get(st.id);
                if (q == null) continue;
                var lines = new List<string> { "<color=#ffd24a>" + q.es + "</color>" };
                bool complete = Quests.Complete(q);
                if (!complete)
                    for (int i = 0; i < q.objectives.Length; i++)
                    {
                        var o = q.objectives[i];
                        int p = Quests.Progress(q, st, i);
                        if (p >= o.count) continue;
                        lines.Add("• " + o.es + (o.count > 1 ? " " + p + "/" + o.count : ""));
                    }
                if (q.turnIn != '\0')
                    lines.Add((complete ? "<color=#ffd24a>? " : "<color=#c8c0b0>? ") + v.NameOf(q.turnIn) + "</color>");
                else if (complete) lines.Add("✔ ¡Hecho!");
                entries.Add(new Entry { id = q.id, text = string.Join("\n", lines) });
            }

            // quests waiting to be picked up (the story ones, in order), at most two
            int offered = 0;
            foreach (var q in Quests.All)
            {
                if (offered >= 2) break;
                if (q.giver == '\0' || Quests.IsDaily(q) || !Quests.CanTake(q) || !Quests.LevelOk(q)) continue;
                string who = v.NameOf(q.giver);
                if (who == "?") continue;
                entries.Add(new Entry { id = q.id, text = "<color=#ffd24a>!</color> " + q.es + "\n<color=#c8c0b0>" + who + "</color>" });
                offered++;
            }

            string key = string.Join("|", entries.ConvertAll(e => e.id + e.text));
            if (key == shown) return;
            shown = key;
            Rebuild(entries);
        }

        void Rebuild(List<Entry> entries)
        {
            foreach (Transform c in root) Destroy(c.gameObject);
            float y = 0;
            foreach (var e in entries)
            {
                int id = e.id;
                var b = UIFactory.Btn("Quest", root, Vector2.zero, new Vector2(Width, 10), "", new Color(0, 0, 0, 0.01f), () => OpenLog(id));
                var label = UIFactory.Label("Text", b.transform, Vector2.zero, new Vector2(Width, 200), e.text, Color.white, TextAnchor.UpperCenter, 12);
                label.supportRichText = true;
                UIFactory.Outline(label);
                float h = Mathf.Ceil(label.preferredHeight) + 2;
                var r = (RectTransform)b.transform;
                r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f);
                r.pivot = new Vector2(0.5f, 1f);
                r.anchoredPosition = new Vector2(0, -y);
                r.sizeDelta = new Vector2(Width, h);
                var lr = (RectTransform)label.transform;
                lr.anchoredPosition = Vector2.zero;
                lr.sizeDelta = new Vector2(Width, h);
                y += h + 4;
            }
        }

        void OpenLog(int id)
        {
            var log = VillageController.Instance.GetComponent<QuestLog>();
            if (log != null) log.ShowQuest(id);
        }
    }
}

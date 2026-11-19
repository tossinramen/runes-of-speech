using System;
using UnityEngine;
using UnityEngine.UI;

namespace LLG
{
    /// <summary>"What would you like to do?" after talking to someone with more than one activity (Luna, Carmen...).</summary>
    public class ChoiceWindow : GameWindow
    {
        Text question;
        Transform buttons;

        public void Build(Transform canvas, VillageController owner)
        {
            CreateWindow(canvas, owner, new Vector2(0, -40), new Vector2(380, 200), "¿Qué quieres hacer?", "What would you like to do?");
            question = UIFactory.Label("Who", W, new Vector2(0, 58), new Vector2(340, 18), "", UIFactory.Purple, TextAnchor.MiddleCenter, 16);
            buttons = UIFactory.Rect("Buttons", W, Vector2.zero, Vector2.zero);
        }

        public void Show(string who, params (string es, string en, Action act)[] options)
        {
            OpenWindow();
            question.text = who;
            foreach (Transform c in buttons) Destroy(c.gameObject);
            for (int i = 0; i < options.Length; i++)
            {
                var o = options[i];
                UIFactory.LBtn("Option", buttons, new Vector2(0, 30 - i * 28), new Vector2(300, 24), o.es, o.en, UIFactory.Teal, () => { Close(); o.act(); });
            }
            UIFactory.LBtn("Nothing", buttons, new Vector2(0, 30 - options.Length * 28), new Vector2(300, 22), "Nada, gracias", "Nothing, thanks", UIFactory.Faded, Close);
            translate.Set(translate.English);
        }
    }
}

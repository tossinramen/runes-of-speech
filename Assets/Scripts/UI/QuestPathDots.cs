using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LLG
{
    /// <summary>
    /// The dotted line from you to where your quest wants you to go (VillageController.QuestRoute), drawn
    /// on a map image: yellow dots along the walking route and a marker at the end. Used by the minimap
    /// and the big map.
    /// </summary>
    public class QuestPathDots
    {
        static readonly Color DotColour = new Color32(255, 226, 80, 255);
        readonly RectTransform parent;
        readonly Func<Vector2Int, Vector2> toLocal;
        readonly float spacing, dotSize;
        readonly List<Image> dots = new List<Image>();
        Image goal;
        int drawnVersion = -1;

        public QuestPathDots(RectTransform parent, Func<Vector2Int, Vector2> toLocal, float spacing, float dotSize)
        {
            this.parent = parent;
            this.toLocal = toLocal;
            this.spacing = spacing;
            this.dotSize = dotSize;
        }

        /// <summary>Call every frame; only redraws when the route changed.</summary>
        public void Refresh()
        {
            var v = VillageController.Instance;
            if (v == null || v.QuestRouteVersion == drawnVersion) return;
            drawnVersion = v.QuestRouteVersion;
            var route = v.QuestRoute;
            int used = 0;
            if (route.Count >= 2)
            {
                float carry = spacing;           // no dot right on top of your arrow
                for (int i = 1; i < route.Count; i++)
                {
                    Vector2 a = toLocal(route[i - 1]), b = toLocal(route[i]);
                    float len = Vector2.Distance(a, b), d = carry;
                    for (; d <= len; d += spacing) Dot(used++).anchoredPosition = Vector2.Lerp(a, b, len > 0 ? d / len : 0);
                    carry = d - len;
                }
                if (goal == null)
                {
                    goal = UIFactory.Img("QuestGoal", parent, Vector2.zero, new Vector2(dotSize * 3 + 2, dotSize * 3 + 2), Color.white, UIFactory.LoadSprite("Art/UI/quest_turnin"));
                    goal.raycastTarget = false;
                }
                goal.gameObject.SetActive(true);
                goal.rectTransform.anchoredPosition = toLocal(route[route.Count - 1]);
                goal.transform.SetAsLastSibling();
            }
            else if (goal != null) goal.gameObject.SetActive(false);
            for (int i = used; i < dots.Count; i++) dots[i].gameObject.SetActive(false);
        }

        RectTransform Dot(int i)
        {
            while (dots.Count <= i)
            {
                var img = UIFactory.Img("QuestDot", parent, Vector2.zero, new Vector2(dotSize, dotSize), DotColour);
                img.raycastTarget = false;
                var o = img.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0.15f, 0.1f, 0.05f, 0.9f);
                o.effectDistance = new Vector2(1, -1);
                dots.Add(img);
            }
            dots[i].gameObject.SetActive(true);
            return dots[i].rectTransform;
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LLG
{
    /// <summary>
    /// The safety net that keeps every popup tidy: while the window is open it measures everything drawn
    /// inside it, and if anything comes closer than <see cref="Padding"/> to the edge (or sticks out), the
    /// window grows so there is always a clear border. If the bigger window would not fit on the screen,
    /// the whole window shrinks a little, and it is always kept on screen.
    /// Added by <see cref="UIFactory.Popup"/> (every GameWindow and every activity window uses it).
    /// Things inside a Mask (scrolling lists) only count as the mask's own box. Mark something with
    /// <see cref="PanelFitIgnore"/> to leave it out (tooltips that follow the mouse).
    /// </summary>
    public class PanelFit : MonoBehaviour
    {
        public const float Padding = 14;        // canvas units of clear border inside every window
        const float ScreenMargin = 6;

        /// <summary>Called after the window changed size, with its new half width/height (to move the close button...).</summary>
        public event Action<Vector2> Resized;

        RectTransform rect;
        Vector2 designSize;
        Vector2 lastHalf;
        float timer;
        readonly HashSet<Transform> chrome = new HashSet<Transform>();
        static readonly Vector3[] corners = new Vector3[4];

        public void Init()
        {
            rect = (RectTransform)transform;
            designSize = rect.sizeDelta;
            lastHalf = designSize / 2;
        }

        /// <summary>Title, close and translate buttons: they move with the edge, so they are not measured.</summary>
        public void AddChrome(Transform t) { if (t != null) chrome.Add(t); }

        void OnEnable() { timer = 0; }

        void LateUpdate()
        {
            if (rect == null) Init();
            timer -= Time.unscaledDeltaTime;
            if (timer > 0) return;
            timer = 0.2f;           // content changes when activities start new rounds, so keep checking
            Fit();
        }

        public void Fit()
        {
            // 1. how far out does the content go (in the window's own units, from its centre)?
            float maxX = 0, maxY = 0;
            for (int i = 0; i < rect.childCount; i++) Measure(rect.GetChild(i), ref maxX, ref maxY);

            // 2. grow (never below the size it was designed at) so there is a clear border
            var half = new Vector2(Mathf.Max(designSize.x / 2, maxX + Padding), Mathf.Max(designSize.y / 2, maxY + Padding));
            half = new Vector2(Mathf.Ceil(half.x), Mathf.Ceil(half.y));
            if (half != lastHalf)
            {
                rect.sizeDelta = half * 2;
                lastHalf = half;
                Resized?.Invoke(half);
            }

            // 3. fit on the screen: shrink if needed, and keep it inside
            if (!(rect.parent is RectTransform screen)) return;
            var room = screen.rect.size / 2 - new Vector2(ScreenMargin, ScreenMargin);
            float s = Mathf.Min(1f, room.x / half.x, room.y / half.y);
            if (Mathf.Abs(rect.localScale.x - s) > 0.001f) rect.localScale = new Vector3(s, s, 1);
            var p = rect.anchoredPosition;
            float lx = Mathf.Max(0, room.x - half.x * s), ly = Mathf.Max(0, room.y - half.y * s);
            var clamped = new Vector2(Mathf.Clamp(p.x, -lx, lx), Mathf.Clamp(p.y, -ly, ly));
            if (clamped != p) rect.anchoredPosition = clamped;
        }

        void Measure(Transform t, ref float maxX, ref float maxY)
        {
            if (!t.gameObject.activeSelf || chrome.Contains(t) || t.GetComponent<PanelFitIgnore>() != null) return;
            if (t is RectTransform r)
            {
                // boxes stretched to the window (backgrounds) follow its size: measuring them would make it grow forever
                bool stretched = r.anchorMin != r.anchorMax;
                var g = t.GetComponent<Graphic>();
                if (!stretched && g != null && g.enabled && r.rect.width > 0.5f && r.rect.height > 0.5f)
                {
                    r.GetWorldCorners(corners);
                    for (int i = 0; i < 4; i++)
                    {
                        var local = rect.InverseTransformPoint(corners[i]);
                        maxX = Mathf.Max(maxX, Mathf.Abs(local.x));
                        maxY = Mathf.Max(maxY, Mathf.Abs(local.y));
                    }
                }
                // a scrolling list: only its visible box counts, not the rows hidden below
                if (t.GetComponent<Mask>() != null || t.GetComponent<RectMask2D>() != null) return;
            }
            for (int i = 0; i < t.childCount; i++) Measure(t.GetChild(i), ref maxX, ref maxY);
        }
    }

    /// <summary>Put on something inside a window that PanelFit should not measure (a tooltip that follows the mouse).</summary>
    public class PanelFitIgnore : MonoBehaviour { }
}

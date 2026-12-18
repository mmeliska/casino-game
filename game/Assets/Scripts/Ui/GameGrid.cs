using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Starflare.Ui
{
    /// <summary>One game on a place's Games menu: its icon (or null until it's drawn), its name, a line about it, and sitting down to it.</summary>
    public readonly struct GameTile
    {
        public readonly Sprite Icon;
        public readonly string Name;
        public readonly string Description;
        public readonly UnityAction Play;

        public GameTile(Sprite icon, string name, string description, UnityAction play)
        {
            Icon = icon;
            Name = name;
            Description = description;
            Play = play;
        }
    }

    /// <summary>
    /// A place's games as tiles (Mike, 2026-12-17): each the choices' dark glass with the game's
    /// icon on the left and its name and a line about it on the right. A grid in landscape, a
    /// list in portrait, the same tile either way. When they don't all fit, they scroll, as a
    /// choice list does.
    /// </summary>
    public static class GameGrid
    {
        public const float TileHeight = 200;
        const float IconInset = 16;
        const float TextGap = 28;
        const int NameSize = 46, DescriptionSize = 32;
        static readonly Color DescriptionColor = new Color(0.93f, 0.95f, 0.95f, 0.72f);

        /// <summary>The height of <paramref name="count"/> tiles in <paramref name="columns"/> with <paramref name="spacing"/>.</summary>
        public static float Height(int count, int columns, float spacing)
        {
            int rows = Rows(count, columns);
            return rows <= 0 ? 0 : rows * TileHeight + (rows - 1) * spacing;
        }

        static int Rows(int count, int columns) => (count + Mathf.Max(1, columns) - 1) / Mathf.Max(1, columns);

        /// <summary>
        /// Adds <paramref name="tiles"/> to <paramref name="parent"/> (a vertical group), in
        /// <paramref name="columns"/>, given <paramref name="room"/>. Returns the scroll, or null when they fit.
        /// </summary>
        public static ScrollRect Show(RectTransform parent, IReadOnlyList<GameTile> tiles, int columns, float room, float spacing)
        {
            columns = Mathf.Max(1, columns);
            float height = Height(tiles.Count, columns, spacing);
            if (room <= 0 || height <= room)
            {
                var grid = Column(parent, "Games", spacing);
                grid.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
                AddRows(grid, tiles, columns, spacing);
                return null;
            }

            var scrollGo = new GameObject("Scrolling Games", typeof(RectTransform), typeof(Image));
            scrollGo.transform.SetParent(parent, false);
            scrollGo.GetComponent<Image>().color = Color.clear;
            var layout = scrollGo.AddComponent<LayoutElement>();
            layout.preferredHeight = Mathf.Max(TileHeight, room);
            layout.flexibleWidth = 1;

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewport.transform.SetParent(scrollGo.transform, false);
            var viewportRect = (RectTransform)viewport.transform;
            UiKit.Stretch(viewportRect);
            viewportRect.offsetMax = new Vector2(-20, 0);

            var content = Column(viewportRect, "Games", spacing);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = Vector2.one;
            content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = content.offsetMax = Vector2.zero;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            AddRows(content, tiles, columns, spacing);

            var scroll = scrollGo.AddComponent<ScrollRect>();
            scroll.viewport = viewportRect;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40;
            scroll.verticalScrollbar = ChoiceList.MakeBar(scrollGo.transform);
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            scroll.verticalNormalizedPosition = 1;
            return scroll;
        }

        static RectTransform Column(Transform parent, string name, float spacing)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return UiKit.AddVertical(go, spacing, new RectOffset(0, 0, 0, 0));
        }

        /// <summary>Rows of equal columns; a short last row keeps its tiles the same width, from the left.</summary>
        static void AddRows(RectTransform column, IReadOnlyList<GameTile> tiles, int columns, float spacing)
        {
            for (int start = 0; start < tiles.Count; start += columns)
            {
                var row = UiKit.MakeRow(column, "Row");
                row.GetComponent<HorizontalLayoutGroup>().spacing = spacing;
                row.GetComponent<LayoutElement>().preferredHeight = TileHeight;
                for (int i = start; i < start + columns; i++)
                {
                    if (i < tiles.Count) MakeTile(row, tiles[i]);
                    else Spacer(row);
                }
            }
        }

        static void Spacer(Transform row)
        {
            var go = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
            go.transform.SetParent(row, false);
            var layout = go.GetComponent<LayoutElement>();
            layout.flexibleWidth = 1;
            layout.minWidth = layout.preferredWidth = 0;
            layout.preferredHeight = TileHeight;
        }

        /// <summary>The icon in a square on the left, the name and its line beside it.</summary>
        public static Button MakeTile(Transform parent, GameTile tile)
        {
            var panel = UiKit.MakePanel(parent, tile.Name + " Game", UiKit.ChoiceFill);
            var layout = panel.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = TileHeight;
            layout.flexibleWidth = 1;
            // Columns share the width evenly, whatever the glass's sprite would ask for.
            layout.minWidth = layout.preferredWidth = 0;
            var button = UiKit.MakeChoiceGlass(panel, tile.Play);

            float side = TileHeight - 2 * IconInset;
            float iconLeft = 24;
            var icon = UiKit.MakeImage(panel.transform, "Icon", Color.white);
            icon.raycastTarget = false;
            icon.preserveAspect = true;
            icon.sprite = tile.Icon;
            icon.enabled = tile.Icon != null;
            UiKit.Pin(icon.rectTransform, Vector2.zero, new Vector2(0, 1),
                new Vector2(iconLeft, IconInset), new Vector2(iconLeft + side, -IconInset));

            var words = new GameObject("Words", typeof(RectTransform));
            words.transform.SetParent(panel.transform, false);
            var wordsRect = (RectTransform)words.transform;
            UiKit.Pin(wordsRect, Vector2.zero, Vector2.one, new Vector2(iconLeft + side + TextGap, IconInset), new Vector2(-28, -IconInset));
            var group = words.AddComponent<VerticalLayoutGroup>();
            group.spacing = 6;
            group.childAlignment = TextAnchor.MiddleLeft;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;

            var name = UiKit.MakeText(words.transform, tile.Name, NameSize, TextAnchor.MiddleLeft, 0);
            name.name = "Name";
            name.fontStyle = FontStyles.Bold;
            if (!string.IsNullOrEmpty(tile.Description))
            {
                var line = UiKit.MakeText(words.transform, tile.Description, DescriptionSize, TextAnchor.MiddleLeft, 0);
                line.name = "Description";
                line.color = DescriptionColor;
            }
            return button;
        }
    }
}

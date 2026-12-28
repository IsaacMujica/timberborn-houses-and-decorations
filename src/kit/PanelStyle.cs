using System;
using Timberborn.CoreUI;
using UnityEngine;
using UnityEngine.UIElements;

namespace BuildingKit
{
    /// <summary>The look of the game's own panels. The style classes only work inside the window of a selected building: beside the
    /// toolbar and in message windows those style sheets aren't loaded, and a label is black there. So the values are set here as well.</summary>
    internal static class PanelStyle
    {
        internal static readonly Color TextColor = new Color32(204, 204, 204, 255);
        private static readonly Color ButtonFill = new Color(.09f, .16f, .14f);
        private static readonly Color Chosen = new Color(.93f, .78f, .47f);
        private static readonly Color Plain = new Color(.25f, .33f, .29f);

        /// <summary>The green box, hidden until it is needed.</summary>
        internal static VisualElement Box()
        {
            var box = new NineSliceVisualElement();
            box.AddToClassList("entity-sub-panel");
            box.AddToClassList("bg-sub-box--green");
            box.ToggleDisplayStyle(false);
            return box;
        }

        internal static Label Text(string text = "", float size = 13f, bool bold = false)
        {
            var label = new Label(text);
            label.AddToClassList("entity-panel__text");
            var style = label.style;
            style.color = TextColor;
            style.fontSize = size;
            style.whiteSpace = WhiteSpace.Normal;
            if (bold) style.unityFontStyleAndWeight = FontStyle.Bold;
            return label;
        }

        internal static Button Button(string text, Action onClick)
        {
            var button = new Button(onClick) { text = text };
            var style = button.style;
            style.minHeight = style.minWidth = 26f;
            style.paddingLeft = style.paddingRight = 6f;
            style.whiteSpace = WhiteSpace.Normal;
            style.unityTextAlign = TextAnchor.MiddleCenter;
            style.color = Color.white;
            Shape(button);
            return button;
        }

        internal static Button Picture(Sprite picture, float size, Action onClick)
        {
            var button = new Button(onClick);
            var style = button.style;
            style.width = style.height = size;
            Shape(button);
            style.backgroundImage = new StyleBackground(picture);
            return button;
        }

        /// <summary>A row that goes on in a next line when it is wider than the given width.</summary>
        internal static VisualElement Row(float width)
        {
            var row = new VisualElement();
            var style = row.style;
            style.flexDirection = FlexDirection.Row;
            style.flexWrap = Wrap.Wrap;
            style.alignItems = Align.Center;
            style.width = width;
            return row;
        }

        /// <summary>The bright frame of the button that is chosen.</summary>
        internal static void Frame(VisualElement button, bool chosen)
        {
            var style = button.style;
            style.borderLeftColor = style.borderRightColor = style.borderTopColor = style.borderBottomColor = chosen ? Chosen : Plain;
        }

        private static void Shape(VisualElement button)
        {
            var style = button.style;
            style.marginLeft = style.marginRight = style.marginTop = style.marginBottom = 2f;
            style.borderLeftWidth = style.borderRightWidth = style.borderTopWidth = style.borderBottomWidth = 2f;
            style.backgroundColor = ButtonFill;
            Frame(button, false);
        }
    }
}

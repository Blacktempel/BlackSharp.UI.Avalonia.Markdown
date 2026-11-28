// SPDX-License-Identifier: MPL-2.0

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace BlackSharp.UI.Avalonia.Markdown.Rendering
{
    /// <summary>
    /// Aligns an inline hyperlink with the surrounding paragraph text.
    /// </summary>
    internal sealed class MarkdownLinkButton : HyperlinkButton
    {
        #region Constructor

        /// <summary>
        /// Creates a hyperlink with a clickable surface across the entire label.
        /// </summary>
        /// <param name="label">The formatted hyperlink label.</param>
        internal MarkdownLinkButton(TextBlock label)
        {
            _label = label;

            // Embedded controls in the label must not inherit the button's baseline.
            _label.BaselineOffset = 0;

            Content   = new Border { Background = Brushes.Transparent, Child = label };
            Padding   = new Thickness(0);
            MinHeight = 0;
            MinWidth  = 0;
        }

        #endregion

        #region Fields

        /// <summary>
        /// The formatted label that provides the hyperlink's baseline.
        /// </summary>
        private readonly TextBlock _label;

        #endregion

        #region Properties

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(HyperlinkButton);

        #endregion

        #region Protected

        /// <inheritdoc/>
        protected override Size MeasureOverride(Size availableSize)
        {
            var size = base.MeasureOverride(availableSize);
            var firstLine = _label.TextLayout.TextLines.FirstOrDefault();

            // InlineUIContainer uses the control's bottom edge unless a baseline is set.
            var baseline = firstLine == null
                ? 0
                : BorderThickness.Top + Padding.Top + _label.Padding.Top + firstLine.Baseline;

            TextBlock.SetBaselineOffset(this, baseline);

            return size;
        }

        #endregion
    }
}

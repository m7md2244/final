using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankAccountManagementSystem.Helpers
{
    /// <summary>
    /// Small layout toolkit used by the screens that are shown inside the main menu panel.
    /// The designer files keep fixed sizes; these helpers re-arrange the controls at run time so that
    /// every screen fits the available area, stays centred and has no scroll bars.
    /// </summary>
    public static class LayoutHelper
    {
        public const int SideMargin = 30;
        public const int BottomMargin = 24;
        public const int Gap = 12;

        /// <summary>Makes the form fill its parent panel and calls <paramref name="layout"/> whenever it is resized.</summary>
        public static void Hook(Form form, Action layout)
        {
            form.Dock = DockStyle.Fill;
            form.AutoScroll = false;
            form.AutoScrollMinSize = Size.Empty;
            form.Resize += (s, e) => layout();
            layout();
        }

        /// <summary>Centres the title and the sub title at the top; returns the Y where the content can start.</summary>
        public static int Header(Control form, Control title, Control subtitle)
        {
            title.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            subtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            title.Top = 4;
            title.Left = (form.ClientSize.Width - title.Width) / 2;

            subtitle.Top = title.Bottom - 2;
            subtitle.Left = (form.ClientSize.Width - subtitle.Width) / 2;

            return subtitle.Bottom + Gap;
        }

        /// <summary>Puts a card at the given Y, with equal side margins, stretched to the form width.</summary>
        public static void PlaceCard(Control card, Control form, int top, int height)
        {
            // pin the children first, otherwise controls anchored to the right would be stretched while the card is resized
            foreach (Control child in card.Controls)
                child.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            card.SetBounds(SideMargin, top, Math.Max(200, form.ClientSize.Width - 2 * SideMargin), height);
        }

        /// <summary>Height that is left under <paramref name="top"/> after the bottom margin (never below a minimum).</summary>
        public static int Remaining(Control form, int top, int minimum)
        {
            return Math.Max(minimum, form.ClientSize.Height - top - BottomMargin);
        }

        /// <summary>Centres all children of a card horizontally as one block (keeps their relative positions).</summary>
        public static void CenterChildren(Control card, params Control[] exclude)
        {
            int left = int.MaxValue;
            int right = int.MinValue;

            foreach (Control c in card.Controls)
            {
                if (Array.IndexOf(exclude, c) >= 0 || !c.Visible)
                    continue;
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;   // stop WinForms from stretching/moving them
                left = Math.Min(left, c.Left);
                right = Math.Max(right, c.Right);
            }

            if (left == int.MaxValue)
                return;

            int shift = (card.ClientSize.Width - (right - left)) / 2 - left;
            foreach (Control c in card.Controls)
            {
                if (Array.IndexOf(exclude, c) >= 0 || !c.Visible)
                    continue;
                c.Left += shift;
            }
        }

        /// <summary>Makes a DataGridView use the whole width of its card and the rest of its height.</summary>
        public static void StretchGrid(Control card, DataGridView grid)
        {
            const int side = 16;
            const int bottom = 16;
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ScrollBars = ScrollBars.Vertical;   // columns always fit the width, so no horizontal bar
            grid.SetBounds(side, grid.Top,
                           Math.Max(100, card.ClientSize.Width - 2 * side),
                           Math.Max(60, card.ClientSize.Height - grid.Top - bottom));
        }

        /// <summary>Places buttons on the right edge of a card. The first control is the right-most one.</summary>
        public static void RightAlign(Control card, int margin, params Control[] controls)
        {
            int right = card.ClientSize.Width - margin;
            foreach (Control c in controls)
            {
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                c.Left = right - c.Width;
                right = c.Left - Gap;
            }
        }
    }
}

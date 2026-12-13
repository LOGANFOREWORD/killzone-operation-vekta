using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Killzone1Remastered
{
    class BuffPanel : Panel
    {
        public BuffPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            UpdateStyles();
        }
    }

    sealed class CardPanel : BuffPanel
    {
        public string Title = "";
        public const int TitleBand = 44;
        public CardPanel()
        {
            BackColor = Theme.Card;
            Padding = new Padding(18, TitleBand, 18, 14);
            SetStyle(ControlStyles.Opaque, true);
        }
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Theme.Card);
            using (var path = RoundRect(0, 0, Width - 1, Height - 1, 8))
            using (var brush = new SolidBrush(Theme.Card))
            using (var pen = new Pen(Theme.CardBorder))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
            if (!string.IsNullOrEmpty(Title))
            {
                using (var font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold))
                using (var brush = new SolidBrush(Theme.Accent))
                    g.DrawString(Title.ToUpperInvariant(), font, brush, 18, 12);
                using (var pen = new Pen(Color.FromArgb(55, Theme.Accent)))
                    g.DrawLine(pen, 18, 34, Math.Min(Width - 18, 280), 34);
            }
        }
        static GraphicsPath RoundRect(int x, int y, int w, int h, int r)
        {
            var p = new GraphicsPath();
            int d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    sealed class AccentButton : Button
    {
        public enum StyleKind { Primary, Secondary, Ghost, Nav }
        public StyleKind Kind = StyleKind.Secondary;
        public bool NavActive;
        bool _hover, _press;
        public AccentButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = Color.Transparent;
            FlatAppearance.MouseDownBackColor = Color.Transparent;
            FlatAppearance.CheckedBackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            ForeColor = Theme.Text;
            // Mai Transparent: lascia pittura stale / asset di altri controlli nel buffer.
            BackColor = Theme.BgRaised;
            UseVisualStyleBackColor = false;
            Image = null;
            AutoSize = false;
            Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Opaque | ControlStyles.Selectable, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, false);
            UpdateStyles();
        }
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _press = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _press = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _press = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Tutto in OnPaint: evita erase Windows + compositing trasparente sbagliato.
        }
        Color EraseColor()
        {
            if (Kind == StyleKind.Nav) return Theme.Nav;
            if (Parent != null) return Parent.BackColor;
            return Theme.BgRaised;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            // Cancella SEMPRE l'intero client rect (niente overlay residui / icone scambiate).
            using (var erase = new SolidBrush(EraseColor()))
                g.FillRectangle(erase, ClientRectangle);

            Color fill, border, text = Theme.Text;
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

            if (Kind == StyleKind.Nav)
            {
                fill = NavActive ? Color.FromArgb(48, 28, 14) : (_hover ? Color.FromArgb(28, 31, 38) : Theme.Nav);
                text = NavActive ? Theme.AccentHot : (_hover ? Theme.Text : Theme.TextMuted);
                using (var brush = new SolidBrush(fill))
                    g.FillRectangle(brush, ClientRectangle);
                if (NavActive)
                    using (var accent = new SolidBrush(Theme.Accent))
                        g.FillRectangle(accent, 0, 6, 3, Height - 12);
                flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                        TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
                TextRenderer.DrawText(g, Text ?? "", Font, new Rectangle(16, 0, Math.Max(0, Width - 20), Height), text, flags);
                return;
            }

            if (Kind == StyleKind.Primary)
            {
                fill = _press ? Theme.AccentDim : (_hover ? Theme.AccentHot : Theme.Accent);
                border = fill; text = Color.FromArgb(20, 12, 6);
            }
            else if (Kind == StyleKind.Ghost)
            {
                fill = _hover ? Color.FromArgb(35, 38, 44) : EraseColor();
                border = Color.Transparent;
                text = _hover ? Theme.TextSoft : Theme.TextMuted;
            }
            else
            {
                fill = _press
                    ? Color.FromArgb(44, 48, 56)
                    : (_hover ? Color.FromArgb(38, 42, 50) : Color.FromArgb(30, 33, 40));
                border = _hover || _press ? Color.FromArgb(70, 76, 88) : Theme.CardBorder;
            }
            using (var path = RoundRect(0, 0, Width - 1, Height - 1, 6))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(border))
            {
                g.FillPath(brush, path);
                if (Kind != StyleKind.Ghost) g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text ?? "", Font, ClientRectangle, text, flags);
        }
        static GraphicsPath RoundRect(int x, int y, int w, int h, int r)
        {
            var p = new GraphicsPath();
            int d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    sealed class ChoiceChip : BuffPanel
    {
        public string Caption = "";
        public string Hint = "";
        public bool Selected;
        public event EventHandler SelectedChanged;
        bool _hover;
        public ChoiceChip()
        {
            Cursor = Cursors.Hand;
            Size = new Size(280, 58);
            BackColor = Theme.Card;
            SetStyle(ControlStyles.Opaque, true);
        }
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e)
        {
            Selected = true; Invalidate();
            if (SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
            base.OnClick(e);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            Color erase = Parent != null ? Parent.BackColor : Theme.Card;
            using (var eb = new SolidBrush(erase))
                g.FillRectangle(eb, ClientRectangle);
            Color fill = Selected ? Color.FromArgb(48, 28, 14) : (_hover ? Color.FromArgb(34, 37, 44) : Color.FromArgb(28, 31, 37));
            Color border = Selected ? Theme.Accent : (_hover ? Color.FromArgb(70, 76, 88) : Theme.CardBorder);
            using (var path = RoundRect(0, 0, Width - 1, Height - 1, 6))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(border, Selected ? 1.5f : 1f))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
            int cx = 16, cy = Height / 2, r = 6;
            using (var pen = new Pen(Selected ? Theme.Accent : Theme.TextMuted, 1.5f))
                g.DrawEllipse(pen, cx - r, cy - r, r * 2, r * 2);
            if (Selected)
                using (var brush = new SolidBrush(Theme.Accent))
                    g.FillEllipse(brush, cx - 3, cy - 3, 6, 6);
            using (var fTitle = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold))
            using (var fHint = new Font("Segoe UI", 8f))
            using (var bTitle = new SolidBrush(Theme.Text))
            using (var bHint = new SolidBrush(Theme.TextMuted))
            {
                g.DrawString(Caption, fTitle, bTitle, 32, 10);
                g.DrawString(Hint, fHint, bHint, 32, 32);
            }
        }
        static GraphicsPath RoundRect(int x, int y, int w, int h, int r)
        {
            var p = new GraphicsPath();
            int d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    sealed class DarkCheck : CheckBox
    {
        public DarkCheck()
        {
            AutoSize = false; Height = 28;
            ForeColor = Theme.TextSoft;
            Font = new Font("Segoe UI", 9.25f);
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, false);
        }
        protected override void OnPaintBackground(PaintEventArgs e) { }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (var erase = new SolidBrush(Parent != null ? Parent.BackColor : Theme.Card))
                g.FillRectangle(erase, ClientRectangle);
            int box = 15; int y = (Height - box) / 2;
            using (var path = RoundRect(0, y, box, box, 3))
            using (var fill = new SolidBrush(Checked ? Theme.Accent : Color.FromArgb(32, 35, 42)))
            using (var pen = new Pen(Checked ? Theme.AccentHot : Theme.CardBorder))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
            if (Checked)
                using (var pen = new Pen(Color.FromArgb(20, 12, 6), 2f))
                    g.DrawLines(pen, new[] { new Point(3, y + 7), new Point(6, y + 11), new Point(12, y + 3) });
            TextRenderer.DrawText(g, Text, Font, new Rectangle(22, 0, Width - 22, Height),
                Theme.TextSoft, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
        static GraphicsPath RoundRect(int x, int y, int w, int h, int r)
        {
            var p = new GraphicsPath();
            int d = r * 2;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x + w - d, y, d, d, 270, 90);
            p.AddArc(x + w - d, y + h - d, d, d, 0, 90);
            p.AddArc(x, y + h - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    sealed class IntStepper : BuffPanel
    {
        readonly int _min, _max;
        readonly Label _value;
        public int Value { get; private set; }
        public IntStepper(int value, int min, int max)
        {
            _min = min; _max = max;
            Value = value < min ? min : (value > max ? max : value);
            Size = new Size(120, 30); BackColor = Theme.Card;
            var minus = TinyBtn("−", 0); minus.Click += (s, e) => SetValue(Value - Step());
            _value = new Label
            {
                Text = Value.ToString(), Location = new Point(30, 4), Size = new Size(58, 22),
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = Theme.Accent,
                BackColor = Color.FromArgb(32, 35, 42), Font = new Font("Consolas", 10.5f, FontStyle.Bold)
            };
            var plus = TinyBtn("+", 92); plus.Click += (s, e) => SetValue(Value + Step());
            Controls.Add(minus); Controls.Add(_value); Controls.Add(plus);
        }
        int Step()
        {
            if (_max - _min > 1000) return 80;
            if (_max - _min > 100) return 5;
            return 1;
        }
        public void SetValue(int v)
        {
            if (v < _min) v = _min; if (v > _max) v = _max;
            Value = v; _value.Text = Value.ToString();
        }
        static Button TinyBtn(string t, int x)
        {
            var b = new Button
            {
                Text = t, Location = new Point(x, 2), Size = new Size(26, 24), FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(38, 42, 50), ForeColor = Theme.Text,
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Theme.CardBorder;
            return b;
        }
    }

    sealed class FloatStepper : BuffPanel
    {
        readonly float _min, _max, _step;
        readonly Label _value;
        public float Value { get; private set; }
        public FloatStepper(float value, float min, float max, float step)
        {
            _min = min; _max = max; _step = step;
            Value = value < min ? min : (value > max ? max : value);
            Size = new Size(130, 30); BackColor = Theme.Card;
            var minus = TinyBtn("−", 0); minus.Click += (s, e) => SetValue(Value - _step);
            _value = new Label
            {
                Text = Util.Fmt(Value), Location = new Point(30, 4), Size = new Size(68, 22),
                TextAlign = ContentAlignment.MiddleCenter, ForeColor = Theme.Accent,
                BackColor = Color.FromArgb(32, 35, 42), Font = new Font("Consolas", 10f, FontStyle.Bold)
            };
            var plus = TinyBtn("+", 102); plus.Click += (s, e) => SetValue(Value + _step);
            Controls.Add(minus); Controls.Add(_value); Controls.Add(plus);
        }
        public void SetValue(float v)
        {
            if (v < _min) v = _min; if (v > _max) v = _max;
            Value = (float)Math.Round(v, 3);
            _value.Text = Util.Fmt(Value);
        }
        static Button TinyBtn(string t, int x)
        {
            var b = new Button
            {
                Text = t, Location = new Point(x, 2), Size = new Size(26, 24), FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(38, 42, 50), ForeColor = Theme.Text,
                Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Theme.CardBorder;
            return b;
        }
    }
}

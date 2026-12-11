using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QL_CaPhe.UI
{
    internal static class AppTheme
    {
        public static readonly CultureInfo ViCulture = CreateViCulture();
        private static CultureInfo CreateViCulture()
        {
            var vi = (CultureInfo)CultureInfo.GetCultureInfo("vi-VN").Clone();
            vi.NumberFormat.NumberGroupSeparator = ".";
            vi.NumberFormat.NumberDecimalSeparator = ",";
            vi.NumberFormat.CurrencyGroupSeparator = ".";
            vi.NumberFormat.CurrencyDecimalSeparator = ",";
            return vi;
        }

        private static bool isDark = Properties.Settings.Default.DarkMode;
        public static bool IsDark { get { return isDark; } private set { isDark = value; } }
        public static event EventHandler Changed;
        public static Color Canvas { get { return IsDark ? Color.FromArgb(22, 25, 30) : Color.FromArgb(246, 244, 240); } }
        public static Color Surface { get { return IsDark ? Color.FromArgb(32, 37, 44) : Color.White; } }
        public static Color Field { get { return IsDark ? Color.FromArgb(43, 49, 58) : Color.FromArgb(246, 247, 249); } }
        public static Color Text { get { return IsDark ? Color.FromArgb(239, 242, 246) : Color.FromArgb(37, 43, 51); } }
        public static Color Muted { get { return IsDark ? Color.FromArgb(170, 181, 196) : Color.FromArgb(107, 116, 129); } }
        public static Color Border { get { return IsDark ? Color.FromArgb(62, 70, 82) : Color.FromArgb(225, 228, 233); } }
        public static Color Accent { get { return IsDark ? Color.FromArgb(231, 176, 116) : Color.FromArgb(137, 80, 43); } }
        public static Color AccentText { get { return IsDark ? Color.FromArgb(38, 30, 22) : Color.White; } }
        public static Color AccentSoft { get { return IsDark ? Color.FromArgb(68, 51, 37) : Color.FromArgb(248, 234, 216); } }
        public static Color Highlight { get { return IsDark ? Color.FromArgb(46, 184, 114) : Color.FromArgb(19, 138, 72); } }
        public static Color HighlightHover { get { return IsDark ? Color.FromArgb(64, 204, 132) : Color.FromArgb(14, 114, 58); } }
        public static Font Font(float size = 10.5F, FontStyle style = FontStyle.Regular) { return new Font("Segoe UI", size, style); }

        private static readonly string[] MoneyColumns =
        {
            "Gia", "GiaBan", "GiaNhap", "DonGia", "TongTien", "ThanhTien",
            "Luong", "PhuCap", "LuongCoBan", "Thuong", "ThucNhan", "TotalAmount", "SoTien"
        };

        public static bool IsMoneyColumn(string name)
        {
            return !string.IsNullOrEmpty(name) && MoneyColumns.Contains(name, StringComparer.OrdinalIgnoreCase);
        }

        public static void Toggle()
        {
            IsDark = !IsDark;
            Properties.Settings.Default.DarkMode = IsDark;
            Properties.Settings.Default.Save();
            if (Changed != null) Changed(null, EventArgs.Empty);
        }

        public static void Register(Form form)
        {
            form.Font = Font();
            form.StartPosition = FormStartPosition.CenterScreen;
            EventHandler refresh = (s, e) => { if (!form.IsDisposed) Apply(form); };
            Changed += refresh;
            form.Disposed += (s, e) => Changed -= refresh;
            Apply(form);
            if (form.Name != "displaySettings") UiSettings.Register(form);
        }

        public static void Apply(Control control)
        {
            string tag = control.Tag as string ?? "";
            control.ForeColor = tag == "muted" ? Muted : Text;
            if (control.Tag is Color) control.ForeColor = (Color)control.Tag;
            control.BackColor = tag == "surface" ? Surface : tag == "field" ? Field : tag == "canvas" || control.Parent == null ? Canvas : control.Parent.BackColor;
            if (control is Label || control is CheckBox || control is RadioButton || control is PictureBox)
                control.BackColor = control.Parent == null ? Canvas : control.Parent.BackColor;
            if (control is RoundedPanel)
                control.BackColor = tag == "field" ? Field : tag == "hero" ? AccentSoft : Surface;
            var button = control as Button;
            if (button != null)
            {
                bool isHighlight = tag == "highlight";
                bool active = tag == "primary" || (button is RoundedButton && ((RoundedButton)button).Selected);
                button.BackColor = isHighlight ? Highlight : active ? Accent : tag == "nav" ? Surface : Field;
                button.ForeColor = isHighlight ? Color.White : active ? AccentText : tag == "danger" ? (IsDark ? Color.Salmon : Color.Firebrick) : Text;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = isHighlight ? HighlightHover : AccentSoft;
                button.UseVisualStyleBackColor = false;
                button.Cursor = Cursors.Hand;
                if (tag == "theme") button.Text = IsDark ? "☀  Chế độ sáng" : "☾  Chế độ tối";
            }
            var box = control as TextBox;
            if (box != null) { box.BackColor = Field; box.ForeColor = Text; }
            var combo = control as ComboBox;
            if (combo != null) { combo.BackColor = Field; combo.ForeColor = Text; }
            var grid = control as DataGridView;
            if (grid != null)
            {
                grid.BackgroundColor = Surface;
                grid.BorderStyle = BorderStyle.None;
                grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                grid.GridColor = Border;
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                float zoom = UiSettings.AppliedFactor(grid);
                bool compact = tag == "compact" || tag == "scrollgrid";
                int padH = Math.Max(4, (int)((compact ? 5 : 8) * zoom));
                grid.ColumnHeadersHeight = (int)((compact ? 38 : 44) * zoom);
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Field, ForeColor = Muted, Font = Font((compact ? 9.5F : 10F) * zoom, FontStyle.Bold), Padding = new Padding(padH, 0, padH, 0), WrapMode = DataGridViewTriState.False };
                grid.DefaultCellStyle = new DataGridViewCellStyle { BackColor = Surface, ForeColor = Text, SelectionBackColor = AccentSoft, SelectionForeColor = Text, Font = Font((compact ? 10F : 10.5F) * zoom), Padding = new Padding(padH, 0, padH, 0), FormatProvider = ViCulture };
                grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = IsDark ? Surface : Color.FromArgb(251, 250, 248) };
                int rowH = (int)((compact ? 35 : 40) * zoom);
                grid.RowTemplate.Height = rowH;
                foreach (DataGridViewRow row in grid.Rows) row.Height = rowH;
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    string colName = !string.IsNullOrEmpty(column.DataPropertyName) ? column.DataPropertyName : column.Name;
                    bool isMoney = IsMoneyColumn(colName);
                    column.DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = isMoney ? "#,##0" : column.DefaultCellStyle.Format,
                        FormatProvider = ViCulture,
                        Alignment = isMoney ? DataGridViewContentAlignment.MiddleRight : column.DefaultCellStyle.Alignment,
                        NullValue = column.DefaultCellStyle.NullValue
                    };
                }
                grid.CellFormatting -= GridCellFormatting;
                grid.CellFormatting += GridCellFormatting;
                grid.RowHeadersVisible = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.AutoSizeColumnsMode = tag == "scrollgrid" ? DataGridViewAutoSizeColumnsMode.None : DataGridViewAutoSizeColumnsMode.Fill;
                return;
            }
            var chart = control as Chart;
            if (chart != null)
            {
                StyleChart(chart);
                return;
            }
            foreach (Control child in control.Controls) Apply(child);
            control.Invalidate();
        }

        private static void GridCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid == null || e.ColumnIndex < 0 || e.ColumnIndex >= grid.Columns.Count || e.Value == null || e.Value == DBNull.Value) return;
            var col = grid.Columns[e.ColumnIndex];
            string colName = !string.IsNullOrEmpty(col.DataPropertyName) ? col.DataPropertyName : col.Name;
            if (IsMoneyColumn(colName))
            {
                decimal num;
                if (decimal.TryParse(Convert.ToString(e.Value).Replace(".", "").Replace(",", "").Replace("đ", "").Replace("₫", "").Trim(), out num))
                {
                    e.Value = num.ToString("#,##0", ViCulture);
                    e.FormattingApplied = true;
                }
            }
        }

        public static void StyleChart(Chart chart)
        {
            float zoom = UiSettings.AppliedFactor(chart);
            chart.BackColor = Surface;
            chart.BorderlineWidth = 0;
            chart.Palette = ChartColorPalette.None;
            chart.PaletteCustomColors = new[] { Accent, Color.FromArgb(55, 163, 146), Color.FromArgb(103, 139, 212), Color.FromArgb(196, 140, 181), Color.FromArgb(211, 173, 70) };
            foreach (ChartArea area in chart.ChartAreas)
            {
                area.BackColor = Surface;
                foreach (Axis axis in new[] { area.AxisX, area.AxisY })
                {
                    axis.LineColor = Border;
                    axis.LabelStyle.ForeColor = Muted;
                    axis.LabelStyle.Font = Font(9 * zoom);
                    axis.MajorGrid.LineColor = Border;
                    axis.MajorTickMark.LineColor = Border;
                    axis.TitleForeColor = Muted;
                }
                area.AxisX.MajorGrid.Enabled = false;
                area.AxisY.LabelStyle.Format = "#,##0";
                area.AxisY.Minimum = 0;
            }
            foreach (Legend legend in chart.Legends) { legend.BackColor = Surface; legend.ForeColor = Muted; legend.Font = Font(9 * zoom); legend.Docking = Docking.Bottom; }
            foreach (Title title in chart.Titles) { title.ForeColor = Text; title.Font = Font(12 * zoom, FontStyle.Bold); title.Alignment = ContentAlignment.TopLeft; }
            foreach (Series series in chart.Series) { series.LabelForeColor = Text; series.Font = Font(9 * zoom); series.BorderWidth = 3; }
            foreach (Annotation annotation in chart.Annotations) { annotation.ForeColor = Muted; annotation.Font = Font(10 * zoom); }
            chart.Invalidate();
        }
    }

    public class RoundedButton : Button
    {
        private bool hovered;
        private bool pressed;
        private bool selected;
        public bool Selected { get { return selected; } set { selected = value; AppTheme.Apply(this); } }
        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = AppTheme.Font(10.5F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Height = 46;
        }
        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Parent == null ? AppTheme.Canvas : Parent.BackColor);
            if (Name == "settingsGear") { PaintGear(e.Graphics); return; }
            string tag = Tag as string ?? "";
            bool isHighlight = tag == "highlight";
            Rectangle bounds = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath path = UI.Round(bounds, Math.Min(Height / 2, 28)))
            {
                Color fill = !Enabled ? AppTheme.Field
                    : isHighlight ? (hovered || pressed ? AppTheme.HighlightHover : AppTheme.Highlight)
                    : pressed ? AppTheme.AccentSoft
                    : hovered && !selected && tag != "primary" ? AppTheme.AccentSoft : BackColor;
                using (Brush brush = new SolidBrush(fill)) e.Graphics.FillPath(brush, path);
                Color borderColor = isHighlight ? Color.FromArgb(12, 96, 48) : Focused ? AppTheme.Accent : AppTheme.Border;
                using (Pen pen = new Pen(borderColor, isHighlight || Focused ? 2 : 1)) e.Graphics.DrawPath(pen, path);
            }
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
            flags |= TextAlign == ContentAlignment.MiddleLeft ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
            int inset = Math.Min((int)(12 * UiSettings.AppliedFactor(this)), Width / 6);
            TextRenderer.DrawText(e.Graphics, Text, Font, new Rectangle(inset, 0, Math.Max(1, Width - 2 * inset), Height), Enabled ? ForeColor : AppTheme.Muted, flags);
        }
        private void PaintGear(Graphics graphics)
        {
            float diameter = Math.Max(1, Math.Min(ClientSize.Width, ClientSize.Height) - 4);
            float cx = ClientSize.Width / 2F, cy = ClientSize.Height / 2F;
            var circle = new RectangleF(cx - diameter / 2, cy - diameter / 2, diameter, diameter);
            using (Brush fill = new SolidBrush(hovered || pressed ? AppTheme.AccentSoft : BackColor)) graphics.FillEllipse(fill, circle);
            using (Pen border = new Pen(Focused ? AppTheme.Accent : AppTheme.Border, Focused ? 2 : 1)) graphics.DrawEllipse(border, circle);
            float radius = diameter * 0.24F;
            var points = new PointF[32];
            for (int i = 0; i < points.Length; i++)
            {
                double angle = (i - 0.5) * Math.PI / 16;
                float r = radius * (i % 4 == 1 || i % 4 == 2 ? 1F : 0.76F);
                points[i] = new PointF(cx + r * (float)Math.Cos(angle), cy + r * (float)Math.Sin(angle));
            }
            using (var gear = new GraphicsPath(FillMode.Alternate))
            using (Brush ink = new SolidBrush(Enabled ? ForeColor : AppTheme.Muted))
            {
                gear.AddPolygon(points);
                float hole = radius * 0.35F;
                gear.AddEllipse(cx - hole, cy - hole, hole * 2, hole * 2);
                graphics.FillPath(ink, gear);
            }
        }
    }

    public class RoundedPanel : Panel
    {
        private int radius = 22;
        public int Radius { get { return radius; } set { radius = value; } }
        public bool HighlightBorder { get; set; }
        public RoundedPanel() { DoubleBuffered = true; Padding = new Padding(20); }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Parent == null ? AppTheme.Canvas : Parent.BackColor);
            using (GraphicsPath path = UI.Round(new Rectangle(1, 1, Width - 3, Height - 3), Radius))
            using (Brush brush = new SolidBrush(BackColor))
            using (Pen pen = new Pen(HighlightBorder ? AppTheme.Accent : AppTheme.Border, HighlightBorder ? 2F : 1F))
            { e.Graphics.FillPath(brush, path); e.Graphics.DrawPath(pen, path); }
        }
    }

    public class ModernComboBox : ComboBox
    {
        public ModernComboBox() { DrawMode = DrawMode.OwnerDrawFixed; ItemHeight = 32; FlatStyle = FlatStyle.Flat; Font = AppTheme.Font(12); }
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using (Brush brush = new SolidBrush(selected ? AppTheme.AccentSoft : AppTheme.Field)) e.Graphics.FillRectangle(brush, e.Bounds);
            string text = e.Index < 0 ? Text : GetItemText(Items[e.Index]);
            TextRenderer.DrawText(e.Graphics, text, Font, new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height), AppTheme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            e.DrawFocusRectangle();
        }
        protected override void WndProc(ref Message message)
        {
            base.WndProc(ref message);
            if ((message.Msg == 0x000F || message.Msg == 0x0318 || message.Msg == 0x0317) && IsHandleCreated && DropDownStyle == ComboBoxStyle.DropDownList)
            {
                using (Graphics graphics = message.Msg == 0x000F ? Graphics.FromHwnd(Handle) : Graphics.FromHdc(message.WParam))
                using (Pen border = new Pen(AppTheme.Field, 3))
                using (Brush fill = new SolidBrush(AppTheme.Field))
                using (Pen arrow = new Pen(AppTheme.Muted, 1.8F))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.FillRectangle(fill, ClientRectangle);
                    TextRenderer.DrawText(graphics, SelectedItem == null ? Text : GetItemText(SelectedItem), Font, new Rectangle(8, 0, Width - 38, Height), Enabled ? AppTheme.Text : AppTheme.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                    int center = Height / 2;
                    graphics.DrawLines(arrow, new[] { new Point(Width - 18, center - 2), new Point(Width - 13, center + 3), new Point(Width - 8, center - 2) });
                }
            }
        }
    }

    // Nút gạt tùy chọn kích thước lớn, nổi bật và dễ thao tác
    public class ModernCheckBox : CheckBox
    {
        private bool hovered;
        private float switchScale = 1.0F;
        public float SwitchScale { get { return switchScale; } set { switchScale = value; } }
        public bool Framed { get; set; }
        public ModernCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            Font = AppTheme.Font(11.5F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Height = 46;
        }
        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
        public override Size GetPreferredSize(Size proposedSize)
        {
            float scale = UiSettings.AppliedFactor(this) * SwitchScale;
            int trackW = (int)Math.Round(56 * scale);
            int trackH = (int)Math.Round(30 * scale);
            var text = TextRenderer.MeasureText(Text, Font);
            return new Size(text.Width + trackW + (int)(28 * scale), Math.Max(trackH + 14, text.Height + 14));
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Parent == null ? AppTheme.Surface : Parent.BackColor);
            float scale = UiSettings.AppliedFactor(this) * SwitchScale;
            int padX = Framed ? (int)Math.Round(16 * scale) : 2;
            if (Framed)
            {
                var boxRect = new Rectangle(1, 1, Math.Max(2, Width - 3), Math.Max(2, Height - 3));
                using (var framePath = UI.Round(boxRect, 16))
                using (var frameBg = new SolidBrush(Checked ? AppTheme.AccentSoft : hovered ? AppTheme.Field : AppTheme.Surface))
                using (var framePen = new Pen(Checked || hovered ? AppTheme.Accent : AppTheme.Border, Checked ? 2.2F : 1.6F))
                {
                    e.Graphics.FillPath(frameBg, framePath);
                    e.Graphics.DrawPath(framePen, framePath);
                }
            }
            int trackW = (int)Math.Round(56 * scale);
            int trackH = (int)Math.Round(30 * scale);
            int thumbSize = (int)Math.Round(22 * scale);
            int y = Math.Max(2, (Height - trackH) / 2);
            var trackRect = new Rectangle(padX, y, trackW, trackH);
            Color offTrack = AppTheme.IsDark ? Color.FromArgb(72, 82, 96) : Color.FromArgb(196, 204, 216);
            Color offBorder = hovered ? AppTheme.Accent : (AppTheme.IsDark ? Color.FromArgb(115, 128, 145) : Color.FromArgb(140, 150, 165));
            using (var path = UI.Round(trackRect, trackH / 2))
            using (Brush track = new SolidBrush(Checked ? AppTheme.Accent : offTrack))
            using (Pen border = new Pen(Checked ? AppTheme.Accent : offBorder, 2F))
            {
                e.Graphics.FillPath(track, path);
                e.Graphics.DrawPath(border, path);
            }
            int thumbX = Checked ? (padX + trackW - thumbSize - (int)Math.Round(4 * scale)) : (padX + (int)Math.Round(4 * scale));
            int thumbY = y + (trackH - thumbSize) / 2;
            using (Brush dot = new SolidBrush(Color.White))
            using (Pen dotBorder = new Pen(Checked ? AppTheme.Accent : offBorder, 1.2F))
            {
                e.Graphics.FillEllipse(dot, thumbX, thumbY, thumbSize, thumbSize);
                e.Graphics.DrawEllipse(dotBorder, thumbX, thumbY, thumbSize, thumbSize);
            }
            int textX = padX + trackW + (int)Math.Round(14 * scale);
            var textRect = new Rectangle(textX, 2, Math.Max(1, Width - textX - padX), Math.Max(1, Height - 4));
            TextRenderer.DrawText(e.Graphics, Text, Font, textRect, AppTheme.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            if (Focused && !Framed) ControlPaint.DrawFocusRectangle(e.Graphics, textRect);
        }
    }

    public class LogoPictureBox : PictureBox
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Parent == null ? AppTheme.Canvas : Parent.BackColor);
            if (Image == null) return;
            int size = Math.Min(Width, Height);
            var bounds = new Rectangle((Width - size) / 2, (Height - size) / 2, size, size);
            using (var path = new GraphicsPath())
            {
                var state = e.Graphics.Save();
                path.AddEllipse(bounds); e.Graphics.SetClip(path, CombineMode.Intersect);
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.DrawImage(Image, bounds); e.Graphics.Restore(state);
            }
        }
    }

    public class PageViewport : Panel
    {
        private readonly Control content;
        private readonly Size minimumContent;
        private bool arranging;
        public PageViewport(Control content, Size minimumContent)
        {
            this.content = content; this.minimumContent = minimumContent;
            Name = "pageScroll"; Dock = DockStyle.Fill; AutoScroll = true; Tag = "canvas";
            content.Dock = DockStyle.None; content.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            content.Margin = Padding.Empty; Controls.Add(content);
        }
        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            if (arranging || content == null || content.IsDisposed) return;
            arranging = true;
            try
            {
                float zoom = UiSettings.AppliedFactor(this);
                int width = Math.Max(ClientSize.Width, (int)Math.Ceiling(minimumContent.Width * zoom));
                int height = Math.Max(ClientSize.Height, (int)Math.Ceiling(minimumContent.Height * zoom));
                AutoScrollMinSize = new Size(width, height);
                content.SetBounds(AutoScrollPosition.X, AutoScrollPosition.Y, width, height);
            }
            finally { arranging = false; }
        }
    }

    internal static class UI
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, string text);
        public static void Placeholder(TextBox input, string text)
        {
            input.AccessibleName = text;
            input.HandleCreated += (s, e) => SendMessage(input.Handle, 0x1501, new IntPtr(1), text);
            if (input.IsHandleCreated) SendMessage(input.Handle, 0x1501, new IntPtr(1), text);
        }

        // Tự động định dạng số tiền chuẩn 000.000 khi nhập
        public static void BindMoneyInput(TextBox box)
        {
            if (box == null) return;
            bool formatting = false;
            box.TextChanged += (s, e) =>
            {
                if (formatting) return;
                string raw = new string((box.Text ?? "").Where(char.IsDigit).ToArray());
                if (raw.Length == 0) return;
                long val;
                if (!long.TryParse(raw, out val)) return;
                string formatted = val.ToString("#,##0", AppTheme.ViCulture);
                if (box.Text != formatted)
                {
                    formatting = true;
                    int digitsFromEnd = box.Text.Skip(box.SelectionStart).Count(char.IsDigit);
                    box.Text = formatted;
                    int pos = formatted.Length;
                    int seen = 0;
                    for (int i = formatted.Length - 1; i >= 0; i--)
                    {
                        if (digitsFromEnd == 0) { pos = formatted.Length; break; }
                        if (char.IsDigit(formatted[i]))
                        {
                            seen++;
                            if (seen == digitsFromEnd) { pos = i; break; }
                        }
                    }
                    box.SelectionStart = Math.Max(0, Math.Min(formatted.Length, pos));
                    formatting = false;
                }
            };
        }

        public static bool ParseMoney(string text, out int value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;
            string clean = text.Replace(".", "").Replace(",", "").Replace(" ", "").Replace("đ", "").Replace("₫", "").Trim();
            return int.TryParse(clean, out value);
        }

        public static GraphicsPath Round(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
            if (bounds.Width < 1 || bounds.Height < 1) return path;
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure(); return path;
        }
        public static Label Label(string text, float size = 10.5F, bool bold = false, string tag = "")
        {
            return new Label
            {
                Text = text,
                Font = AppTheme.Font(size, bold ? FontStyle.Bold : FontStyle.Regular),
                AutoSize = false,
                UseMnemonic = false,
                Height = Math.Max(32, (int)Math.Ceiling(size * 2.3F)),
                Dock = DockStyle.Top,
                Tag = tag,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }
        public static RoundedButton Button(string text, string tag = "")
        { return new RoundedButton { Text = text, Tag = tag, Width = 140, Margin = new Padding(0, 0, 10, 8) }; }
        public static RoundedButton ThemeButton()
        { var button = Button("", "theme"); button.Width = 164; button.Name = "themeToggle"; button.Click += (s, e) => AppTheme.Toggle(); return button; }
        public static Panel Field(Control input, int height = 54)
        {
            var panel = new RoundedPanel { Height = height, Dock = DockStyle.Top, Padding = new Padding(16, 8, 16, 8), Tag = "field", Radius = height / 2, Margin = new Padding(0, 6, 0, 14) };
            input.Parent = panel;
            input.Dock = DockStyle.None;
            input.Font = AppTheme.Font(12);
            var text = input as TextBox;
            if (text != null) { text.BorderStyle = BorderStyle.None; text.AutoSize = true; }
            var combo = input as ComboBox;
            if (combo != null) { combo.DropDownStyle = ComboBoxStyle.DropDownList; combo.IntegralHeight = false; combo.DropDownHeight = 240; }
            panel.Resize += (s, e) => input.SetBounds(16, Math.Max(0, (panel.Height - input.Height) / 2), Math.Max(40, panel.Width - 32), input.Height);
            return panel;
        }
        public static void Place(Control control, Control parent, DockStyle dock = DockStyle.Fill)
        { control.Parent = parent; control.Dock = dock; control.Margin = new Padding(8); }
        public static TableLayoutPanel Table(int columns, int rows)
        {
            var table = new TableLayoutPanel { Size = new Size(1000, 700), Dock = DockStyle.Fill, ColumnCount = columns, RowCount = rows, Margin = Padding.Empty, Padding = Padding.Empty };
            for (int i = 0; i < columns; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columns));
            for (int i = 0; i < rows; i++) table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rows));
            return table;
        }
        public static RoundedPanel Card(string title, Control content)
        {
            var card = new RoundedPanel { Dock = DockStyle.Fill, Margin = new Padding(6), Padding = new Padding(18), Tag = "surface" };
            Place(content, card);
            var label = Label(title, 12, true); label.Height = 40; card.Controls.Add(label);
            return card;
        }
        public static void Frame(Form form, Control body, string title, string subtitle = "", int minimumBodyHeight = 600, int minimumBodyWidth = 720, bool scroll = true)
        {
            form.Controls.Clear();
            if (scroll) form.Controls.Add(new PageViewport(body, new Size(minimumBodyWidth, minimumBodyHeight)));
            else { body.Parent = form; body.Dock = DockStyle.Fill; }
            var header = new Panel { Dock = DockStyle.Top, Height = 96, Padding = new Padding(24, 10, 24, 10), Tag = "surface" };
            var gear = UiSettings.Gear(); gear.Dock = DockStyle.Right; header.Controls.Add(gear);
            var labels = new Panel { Dock = DockStyle.Fill, Tag = "surface" };
            var subLbl = Label(subtitle, 10, false, "muted"); subLbl.Height = 26;
            var titleLbl = Label(title, 19.5F, true); titleLbl.Height = 46;
            labels.Controls.Add(subLbl);
            labels.Controls.Add(titleLbl);
            header.Controls.Add(labels);
            header.Controls.SetChildIndex(labels, 0);
            form.Controls.Add(header);
            EventHandler visibility = (s, e) => header.Visible = form.TopLevel;
            form.Load += visibility; form.ParentChanged += visibility;
            form.MinimumSize = new Size(880, 600);
            AppTheme.Register(form);
        }
        public static void ShowPage(Panel host, Form page)
        {
            foreach (Control old in host.Controls.Cast<Control>().ToArray()) old.Dispose();
            host.Controls.Clear();
            page.TopLevel = false; page.FormBorderStyle = FormBorderStyle.None; page.MinimumSize = Size.Empty;
            page.Dock = DockStyle.Fill; host.Controls.Add(page); page.Show(); AppTheme.Apply(page);
        }
    }
}

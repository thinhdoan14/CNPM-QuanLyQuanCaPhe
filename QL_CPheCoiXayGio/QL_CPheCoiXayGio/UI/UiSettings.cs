using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace QL_CaPhe.UI
{
    internal static class UiSettings
    {
        private sealed class State { public int Zoom = 100; public Rectangle WindowBounds; }
        private static readonly ConditionalWeakTable<Form, State> states = new ConditionalWeakTable<Form, State>();
        public static int Zoom { get { return Math.Max(70, Math.Min(130, Properties.Settings.Default.ZoomPercent)); } }
        public static float Factor { get { return Zoom / 100F; } }
        public static int Pixels(int value) { return (int)Math.Round(value * Factor); }
        public static bool AutoPrintReceipt
        {
            get { return Properties.Settings.Default.AutoPrintReceipt; }
            set { Properties.Settings.Default.AutoPrintReceipt = value; Properties.Settings.Default.Save(); }
        }
        public static float AppliedFactor(Control control)
        {
            Form form = control.FindForm();
            State state;
            return form != null && states.TryGetValue(form, out state) ? state.Zoom / 100F : 1F;
        }
        private static IEnumerable<Control> All(Control root)
        {
            yield return root;
            foreach (Control child in root.Controls) foreach (Control nested in All(child)) yield return nested;
        }
        public static void Register(Form form)
        {
            states.GetOrCreateValue(form);
            ApplyZoom(form);
            form.Load += (s, e) => { if (form.TopLevel && form.Name != "workflowDialog" && Properties.Settings.Default.FullScreen) SetWindowMode(form, true); };
        }
        public static RoundedButton Gear()
        {
            var button = UI.Button("⚙");
            button.Name = "settingsGear"; button.AccessibleName = "Cài đặt giao diện";
            button.Font = new Font("Segoe UI Symbol", 20); button.Size = new Size(44, 44);
            button.Click += (s, e) => Show((Form)button.TopLevelControl);
            return button;
        }
        public static void SetZoom(int value)
        {
            Properties.Settings.Default.ZoomPercent = Math.Max(70, Math.Min(130, value));
            Properties.Settings.Default.Save();
            foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
                if (form.TopLevel && form.Name != "displaySettings") ApplyZoom(form);
        }
        private static void ApplyZoom(Form form)
        {
            State state = states.GetOrCreateValue(form);
            float ratio = Zoom / (float)state.Zoom;
            if (Math.Abs(ratio - 1) < 0.001) return;
            Rectangle bounds = form.Bounds;
            Size minimumSize = form.MinimumSize;
            FormWindowState windowState = form.WindowState;
            var allControls = All(form).ToList();
            var fonts = allControls.Where(c => !(c is Form && c != form)).ToDictionary(c => c, c => c.Font);
            var tables = allControls.OfType<TableLayoutPanel>().ToList();
            form.SuspendLayout();
            form.Scale(new SizeF(ratio, ratio));
            foreach (var table in tables)
            {
                if (table.IsDisposed) continue;
                foreach (RowStyle rs in table.RowStyles)
                    if (rs.SizeType == SizeType.Absolute) rs.Height = (float)Math.Round(rs.Height * ratio);
                foreach (ColumnStyle cs in table.ColumnStyles)
                    if (cs.SizeType == SizeType.Absolute) cs.Width = (float)Math.Round(cs.Width * ratio);
            }
            foreach (var entry in fonts)
                if (!entry.Key.IsDisposed) entry.Key.Font = new Font(entry.Value.FontFamily, Math.Max(7.5F, entry.Value.Size * ratio), entry.Value.Style);
            foreach (var combo in allControls.OfType<ModernComboBox>())
                if (!combo.IsDisposed) combo.ItemHeight = Math.Max(24, (int)Math.Round(combo.ItemHeight * ratio));
            foreach (Form nested in allControls.OfType<Form>()) states.GetOrCreateValue(nested).Zoom = Zoom;
            form.MinimumSize = minimumSize;
            foreach (DataGridView grid in allControls.OfType<DataGridView>()) AppTheme.Apply(grid);
            foreach (var chart in allControls.OfType<System.Windows.Forms.DataVisualization.Charting.Chart>()) AppTheme.StyleChart(chart);
            if (windowState == FormWindowState.Normal) form.Bounds = bounds;
            form.WindowState = windowState;
            form.ResumeLayout(true);
            foreach (Panel panel in allControls.OfType<Panel>().Reverse()) panel.PerformLayout();
            form.Refresh();
        }
        public static void SetWindowMode(Form form, bool fullScreen)
        {
            var state = states.GetOrCreateValue(form);
            if (fullScreen)
            {
                if (form.FormBorderStyle != FormBorderStyle.None) state.WindowBounds = form.WindowState == FormWindowState.Normal ? form.Bounds : form.RestoreBounds;
                form.WindowState = FormWindowState.Normal;
                form.FormBorderStyle = FormBorderStyle.None;
                form.WindowState = FormWindowState.Maximized;
            }
            else
            {
                form.WindowState = FormWindowState.Normal;
                form.FormBorderStyle = FormBorderStyle.Sizable;
                Rectangle area = Screen.FromControl(form).WorkingArea;
                Rectangle saved = state.WindowBounds;
                Size size = saved.Width > 0 ? saved.Size : new Size(1100, 720);
                form.Size = new Size(Math.Min(area.Width, size.Width), Math.Min(area.Height, size.Height));
                form.Location = new Point(area.Left + (area.Width - form.Width) / 2, area.Top + (area.Height - form.Height) / 2);
            }
            Properties.Settings.Default.FullScreen = fullScreen; Properties.Settings.Default.Save();
        }
        public static void Show(Form owner)
        {
            using (var dialog = new Form
            {
                Name = "displaySettings",
                Text = "Cài đặt hệ thống & giao diện",
                ClientSize = new Size(380, 415),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.CenterParent
            })
            {
                var content = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1, RowCount = 7 };
                content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                foreach (int height in new[] { 42, 50, 38, 50, 50, 66, 52 }) content.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
                content.Controls.Add(UI.Label("Cài đặt hiển thị & in ấn", 16, true), 0, 0);
                var theme = UI.ThemeButton(); theme.Dock = DockStyle.Fill; content.Controls.Add(theme, 0, 1);
                var zoomLabel = UI.Label("Tỷ lệ phóng giao diện: " + Zoom + "%", 10.5F, true); zoomLabel.Name = "zoomLevel"; content.Controls.Add(zoomLabel, 0, 2);
                var zoomRow = UI.Table(3, 1);
                var less = UI.Button("−", "field"); less.Name = "zoomOut"; less.AccessibleName = "Thu nhỏ giao diện"; less.Dock = DockStyle.Fill;
                var reset = UI.Button("100%"); reset.Name = "zoomReset"; reset.Dock = DockStyle.Fill;
                var more = UI.Button("+"); more.Name = "zoomIn"; more.AccessibleName = "Phóng to giao diện"; more.Dock = DockStyle.Fill;
                Action refreshZoom = () => { zoomLabel.Text = "Tỷ lệ phóng giao diện: " + Zoom + "%"; less.Enabled = Zoom > 70; more.Enabled = Zoom < 130; };
                less.Click += (s, e) => { SetZoom(Zoom - 10); refreshZoom(); };
                reset.Click += (s, e) => { SetZoom(100); refreshZoom(); };
                more.Click += (s, e) => { SetZoom(Zoom + 10); refreshZoom(); };
                zoomRow.Controls.Add(less, 0, 0); zoomRow.Controls.Add(reset, 1, 0); zoomRow.Controls.Add(more, 2, 0); content.Controls.Add(zoomRow, 0, 3);
                var window = UI.Button(owner.FormBorderStyle == FormBorderStyle.None ? "Chuyển sang cửa sổ" : "Toàn màn hình");
                window.Name = "windowMode"; window.Dock = DockStyle.Fill;
                window.Click += (s, e) => { SetWindowMode(owner, owner.FormBorderStyle != FormBorderStyle.None); window.Text = owner.FormBorderStyle == FormBorderStyle.None ? "Chuyển sang cửa sổ" : "Toàn màn hình"; };
                content.Controls.Add(window, 0, 4);

                var autoPrint = new ModernCheckBox
                {
                    Name = "autoPrintToggle",
                    Text = "Tự động in hóa đơn (Khổ K80)",
                    Checked = AutoPrintReceipt,
                    Framed = true,
                    Dock = DockStyle.Fill,
                    AutoSize = false
                };
                autoPrint.CheckedChanged += (s, e) => AutoPrintReceipt = autoPrint.Checked;
                content.Controls.Add(autoPrint, 0, 5);

                var close = UI.Button("Đóng", "primary"); close.Name = "closeSettings"; close.Dock = DockStyle.Fill; close.Click += (s, e) => dialog.Close(); content.Controls.Add(close, 0, 6);
                dialog.Controls.Add(content); dialog.CancelButton = close;
                AppTheme.Register(dialog); refreshZoom(); dialog.ShowDialog(owner);
            }
        }
    }
}

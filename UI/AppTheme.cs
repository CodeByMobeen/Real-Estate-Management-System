using System.Runtime.CompilerServices;

namespace RealEstateApp.UI;

public enum ButtonKind
{
    Primary,
    Secondary,
    Danger,
    Success
}

public static class AppTheme
{
    public static readonly Color Primary = ColorTranslator.FromHtml("#0B1F3A");
    public static readonly Color Secondary = ColorTranslator.FromHtml("#14305A");
    public static readonly Color Accent = ColorTranslator.FromHtml("#E8554E");
    public static readonly Color Page = ColorTranslator.FromHtml("#F4F6F9");
    public static readonly Color Surface = Color.White;
    public static readonly Color Text = ColorTranslator.FromHtml("#16202E");
    public static readonly Color Muted = ColorTranslator.FromHtml("#6B7787");
    public static readonly Color Border = ColorTranslator.FromHtml("#E2E6EC");
    public static readonly Color Success = ColorTranslator.FromHtml("#2E7D5B");
    public static readonly Color Warning = ColorTranslator.FromHtml("#B7791F");
    public static readonly Color Danger = ColorTranslator.FromHtml("#B3402F");
    public static readonly Color Info = ColorTranslator.FromHtml("#2B6CB0");
    public static readonly Color SoftSelection = ColorTranslator.FromHtml("#E3EDF8");
    public static readonly Color AlternateRow = ColorTranslator.FromHtml("#F4F6F9");
    public static readonly Color BrandAccentSoft = ColorTranslator.FromHtml("#E8554E");
    public static readonly Color BrandTextSoft = ColorTranslator.FromHtml("#FFFFFF");
    public static readonly Font TitleFont = new("Segoe UI Semibold", 20, FontStyle.Regular);
    public static readonly Font HeadingFont = new("Segoe UI Semibold", 12, FontStyle.Regular);
    public static readonly Font BodyFont = new("Segoe UI", 10, FontStyle.Regular);
    public static readonly Font SmallFont = new("Segoe UI", 9, FontStyle.Regular);
    public static readonly Font MetricFont = new("Segoe UI Semibold", 24, FontStyle.Regular);
    public static readonly Font BrandTitleFont = new("Segoe UI Semibold", 25, FontStyle.Regular);
    public static readonly Font DonutTotalFont = new("Segoe UI Semibold", 15, FontStyle.Regular);
    public static readonly Font ChartTitleFont = new("Segoe UI Semibold", 13, FontStyle.Regular);
    public static readonly Font ReceiptFont = new("Segoe UI", 12, FontStyle.Regular);
    public static readonly Font IconFont = new("Segoe UI Symbol", 19, FontStyle.Regular);
    private static readonly Font StatusFont = new(BodyFont, FontStyle.Bold);
    private static readonly ConditionalWeakTable<Control, object> RoundedHooks = new();
    public const int SpaceSmall = 8;
    public const int SpaceMedium = 16;
    public const int SpaceLarge = 24;
    public const int ControlHeight = 36;

    public static void StyleButton(Button button, ButtonKind kind)
    {
        Color baseColor = kind switch
        {
            ButtonKind.Danger => Danger,
            ButtonKind.Success => Success,
            ButtonKind.Secondary => Surface,
            _ => Primary
        };
        Color foreground = kind == ButtonKind.Secondary ? Primary : Surface;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = kind == ButtonKind.Secondary ? 1 : 0;
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.MouseOverBackColor = Blend(baseColor, foreground, kind == ButtonKind.Secondary ? .08f : .12f);
        button.FlatAppearance.MouseDownBackColor = Blend(baseColor, foreground, .2f);
        button.BackColor = baseColor;
        button.ForeColor = foreground;
        button.Font = BodyFont;
        button.Cursor = Cursors.Hand;
        button.Size = new Size(button.Width, ControlHeight);
        RoundedRegion(button, 8);
    }

    public static void StyleTextBox(TextBoxBase textBox)
    {
        textBox.BackColor = Surface;
        textBox.ForeColor = Text;
        textBox.Font = BodyFont;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Padding = new Padding(8, 4, 8, 4);
    }

    public static void StyleComboBox(ComboBox comboBox)
    {
        comboBox.BackColor = Surface;
        comboBox.ForeColor = Text;
        comboBox.Font = BodyFont;
        comboBox.FlatStyle = FlatStyle.Flat;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Border;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Primary;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Surface;
        grid.ColumnHeadersDefaultCellStyle.Font = HeadingFont;
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.ForeColor = Text;
        grid.DefaultCellStyle.Font = BodyFont;
        grid.DefaultCellStyle.SelectionBackColor = SoftSelection;
        grid.DefaultCellStyle.SelectionForeColor = Text;
        grid.DefaultCellStyle.Padding = new Padding(8, 2, 8, 2);
        grid.AlternatingRowsDefaultCellStyle.BackColor = AlternateRow;
        grid.RowTemplate.Height = 36;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.RowHeadersVisible = false;
        grid.CellFormatting += FormatStatusCell;
    }

    public static void StyleCard(Panel panel)
    {
        panel.BackColor = Surface;
        panel.Padding = new Padding(SpaceMedium);
        RoundedRegion(panel, 12);
        panel.Paint += (sender, e) =>
        {
            if (panel.Width <= 1 || panel.Height <= 1) return;
            Rectangle bounds = new(0, 0, panel.Width - 1, panel.Height - 1);
            if (bounds.Width <= 0 || bounds.Height <= 0) return;
            using System.Drawing.Drawing2D.GraphicsPath path = RoundedPath(bounds, 12);
            if (path == null) return;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using Pen pen = new(Border, 1);
            e.Graphics.DrawPath(pen, path);
        };
    }

    public static void RoundedRegion(Control control, int radius)
    {
        if (!RoundedHooks.TryGetValue(control, out _))
        {
            RoundedHooks.Add(control, new object());
            control.Resize += (_, _) => RoundedRegion(control, radius);
        }
        int smallestDimension = Math.Min(control.Width, control.Height);
        if (control.Width <= 0 || control.Height <= 0 || radius <= 0 || radius > smallestDimension / 2)
        {
            control.Region?.Dispose();
            control.Region = null;
            return;
        }
        Rectangle bounds = new(0, 0, control.Width, control.Height);
        if (bounds.Width <= 0 || bounds.Height <= 0) return;
        using System.Drawing.Drawing2D.GraphicsPath path = RoundedPath(bounds, radius);
        if (path == null) return;
        Region region = new(path);
        control.Region?.Dispose();
        control.Region = region;
    }

    private static System.Drawing.Drawing2D.GraphicsPath RoundedPath(Rectangle bounds, int radius)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0 || radius <= 0 || radius > Math.Min(bounds.Width, bounds.Height) / 2) return null;
        int diameter = radius * 2;
        if (diameter <= 0) return null;
        System.Drawing.Drawing2D.GraphicsPath path = new();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void FormatStatusCell(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is not string value) return;
        Color? color = value switch
        {
            "Available" or "Paid" or "Completed" or "Active" => Success,
            "Booked" or "Pending" or "Scheduled" => Warning,
            "Sold" or "Overdue" or "Cancelled" => Danger,
            _ => null
        };
        if (color.HasValue) { e.CellStyle.ForeColor = color.Value; e.CellStyle.Font = StatusFont; }
    }

    private static Color Blend(Color first, Color second, float amount)
    {
        return Color.FromArgb(
            (int)(first.R + (second.R - first.R) * amount),
            (int)(first.G + (second.G - first.G) * amount),
            (int)(first.B + (second.B - first.B) * amount));
    }
}

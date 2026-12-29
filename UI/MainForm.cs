using RealEstateApp.BL;
using RealEstateApp.DL;
using MaterialSkin;
using MaterialSkin.Controls;
using System.Globalization;

namespace RealEstateApp.UI;

public class MainForm : MaterialForm
{
    private readonly User user;
    private readonly Panel content = new() { Dock = DockStyle.Fill };
    private readonly MaterialLabel pageTitle = new() { Text = "Dashboard", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, HighEmphasis = true };
    private readonly MaterialTabControl navigation = new() { Dock = DockStyle.Fill };
    private readonly Dictionary<TabPage, (string Title, Func<Form> Factory, Form Form, Panel Host)> modulePages = new();
    private readonly ToolTip chartToolTip = new();
    private FlowLayoutPanel cards;

    public MainForm(User user)
    {
        this.user = user;
        Text = "Real Estate Management System";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1440, 900);
        MinimumSize = new Size(1100, 720);
        Sizable = true;
        ThemeSetup.Apply(this);

        BuildNavigation();
        TabPage dashboardPage = new("Dashboard");
        dashboardPage.Controls.Add(content);
        navigation.TabPages.Insert(0, dashboardPage);

        TableLayoutPanel shell = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        shell.Controls.Add(BuildHeader(), 0, 0);
        shell.Controls.Add(navigation, 0, 1);
        Controls.Add(shell);
        DrawerTabControl = navigation;
        DrawerWidth = 232;
        DrawerAutoHide = false;
        DrawerUseColors = true;
        DrawerHighlightWithAccent = true;
        navigation.SelectedIndexChanged += NavigationSelectedIndexChanged;
        navigation.SelectedTab = dashboardPage;
        ShowDashboard();
    }

    private void BuildNavigation()
    {
        navigation.TabPages.Clear();
        AddMenu("Properties", () => new PropertyForm(user));
        AddMenu("Clients", () => new ClientForm(user));
        if (user.Role == "Admin") AddMenu("Agents", () => new AgentForm(user));
        if (user.Role != "Accountant") AddMenu("Site Visits", () => new SiteVisitForm(user));
        if (user.Role != "Accountant") AddMenu("Bookings", () => new BookingForm(user));
        if (user.Role != "Agent") AddMenu("Payments", () => new PaymentForm(user));
        AddMenu("Reports", () => new ReportsForm(user));
        navigation.TabPages.Add(new TabPage("Logout"));
    }

    private Panel BuildHeader()
    {
        TableLayoutPanel header = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(24, 0, 24, 0) };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(pageTitle, 0, 0);
        MaterialLabel welcome = new()
        {
            Text = $"Welcome, {user.UserName} ({user.Role})",
            AutoSize = true,
            TextAlign = ContentAlignment.MiddleRight,
            HighEmphasis = false,
            Anchor = AnchorStyles.Right
        };
        header.Controls.Add(welcome, 1, 0);
        return header;
    }

    private void AddMenu(string text, Func<Form> factory)
    {
        TabPage page = new(text);
        Panel host = new() { Dock = DockStyle.Fill, BackColor = AppTheme.Page };
        page.Controls.Add(host);
        modulePages.Add(page, (text, factory, null, host));
        navigation.TabPages.Add(page);
    }

    private void NavigationSelectedIndexChanged(object sender, EventArgs e)
    {
        TabPage selected = navigation.SelectedTab;
        if (selected == null) return;
        if (selected.Text == "Logout")
        {
            Close();
            return;
        }
        pageTitle.Text = selected.Text;
        if (!modulePages.TryGetValue(selected, out var module) || module.Form != null) return;
        Form form = module.Factory();
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        module.Host.Controls.Add(form);
        form.Show();
        modulePages[selected] = (module.Title, module.Factory, form, module.Host);
    }

    private void ShowDashboard()
    {
        pageTitle.Text = "Dashboard";
        ClearHostedContent();
        Panel dashboard = new() { Dock = DockStyle.Fill, BackColor = AppTheme.Page, AutoScroll = true, Padding = new Padding(20) };
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = AppTheme.Page };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 144));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        TableLayoutPanel pageHeader = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = new Padding(8, 0, 8, 0) };
        pageHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pageHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pageHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pageHeader.Controls.Add(new MaterialLabel { Text = "OVERVIEW", AutoSize = true, HighEmphasis = false }, 0, 0);
        pageHeader.Controls.Add(new MaterialLabel { Text = "A clearer view of every property.", AutoSize = true, HighEmphasis = true, FontType = FontType.H4 }, 0, 1);
        pageHeader.Controls.Add(new MaterialLabel { Text = $"Good {GetTimeOfDay()}, {user.UserName}", AutoSize = true, HighEmphasis = false }, 0, 2);
        cards = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, AutoScroll = true, Padding = new Padding(0, 4, 0, 4), BackColor = AppTheme.Page };
        TableLayoutPanel chartRow = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = AppTheme.Page, Padding = new Padding(0, 8, 0, 0) };
        chartRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        chartRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        Panel sales = CreateChartCard("Monthly sales", DrawSalesChart);
        Panel status = CreateChartCard("Property status", DrawStatusChart);
        chartRow.Controls.Add(sales, 0, 0); chartRow.Controls.Add(status, 1, 0);
        Panel installments = CreateInstallmentsCard();
        layout.Controls.Add(pageHeader, 0, 0);
        layout.Controls.Add(cards, 0, 1);
        layout.Controls.Add(chartRow, 0, 2);
        layout.Controls.Add(installments, 0, 3);
        dashboard.Controls.Add(layout);
        content.Controls.Add(dashboard);
        RefreshCards();
    }

    private static string GetTimeOfDay()
    {
        int hour = DateTime.Now.Hour;
        return hour < 12 ? "morning" : hour < 17 ? "afternoon" : "evening";
    }

    private Panel CreateInstallmentsCard()
    {
        Panel panel = new() { Dock = DockStyle.Fill, BackColor = AppTheme.Surface, Margin = new Padding(8), Padding = new Padding(12) };
        AppTheme.StyleCard(panel);
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(new MaterialLabel { Text = "Upcoming due installments", AutoSize = true, HighEmphasis = true, Margin = new Padding(4, 0, 4, 8) }, 0, 0);
        DataGridView grid = UIHelper.Grid();
        grid.Dock = DockStyle.Fill;
        grid.Margin = new Padding(0);
        grid.DataSource = new ReportService().PendingOverdueInstallments()
            .OrderBy(item => item.DueDate)
            .Take(8)
            .Select(item => new { Booking = item.BookingId, DueDate = item.DueDate, Amount = item.Amount, Status = item.Status })
            .ToList();
        layout.Controls.Add(grid, 0, 1);
        panel.Controls.Add(layout);
        return panel;
    }

    private Panel CreateChartCard(string title, PaintEventHandler paint)
    {
        Panel panel = new() { Dock = DockStyle.Fill, BackColor = AppTheme.Surface, Margin = new Padding(8) };
        AppTheme.StyleCard(panel);
        panel.Controls.Add(new Label { Text = title, Location = new Point(18, 12), Size = new Size(350, 28), Font = AppTheme.HeadingFont, ForeColor = AppTheme.Text });
        panel.Paint += paint;
        if (title == "Monthly sales")
        {
            panel.MouseMove += SalesChartMouseMove;
            panel.MouseLeave += (sender, args) => chartToolTip.Hide(panel);
        }
        UIHelper.EnableDoubleBuffering(panel);
        return panel;
    }

    private void RefreshCards()
    {
        if (cards == null) return;
        cards.Controls.Clear();
        int total = PropertyDL.GetAll().Count, available = PropertyDL.GetAll().Count(p => p.Status == "Available"), booked = PropertyDL.GetAll().Count(p => p.Status == "Booked"), sold = PropertyDL.GetAll().Count(p => p.Status == "Sold");
        decimal revenue = PaymentDL.GetAll().Sum(p => p.Amount);
        AddCard("Total properties", total.ToString("N0", CultureInfo.InvariantCulture), "⌂", AppTheme.Primary);
        AddCard("Available", available.ToString("N0", CultureInfo.InvariantCulture), "✓", AppTheme.Success);
        AddCard("Booked", booked.ToString("N0", CultureInfo.InvariantCulture), "◷", AppTheme.Warning);
        AddCard("Sold", sold.ToString("N0", CultureInfo.InvariantCulture), "▣", AppTheme.Danger);
        AddCard("Clients", ClientDL.GetAll().Count.ToString("N0", CultureInfo.InvariantCulture), "♙", AppTheme.Info);
        AddCard("Pending installments", new ReportService().PendingOverdueInstallments().Count.ToString("N0", CultureInfo.InvariantCulture), "◷", AppTheme.Warning);
        AddCard("Total revenue", FormatRevenue(revenue), "＄", AppTheme.Accent);
    }

    private static string FormatRevenue(decimal amount)
    {
        if (amount >= 1_000_000m) return "$" + (amount / 1_000_000m).ToString("0.#", CultureInfo.InvariantCulture) + "M";
        return amount.ToString("C0", CultureInfo.InvariantCulture);
    }

    private void AddCard(string title, string value, string icon, Color accent)
    {
        MaterialCard card = new() { Size = new Size(218, 112), Margin = new Padding(7), Padding = new Padding(10) };
        AppTheme.StyleCard(card);
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        MaterialLabel caption = new() { Text = title, AutoSize = true, HighEmphasis = false, Margin = new Padding(0, 0, 0, 2) };
        MaterialLabel glyph = new() { Text = icon, AutoSize = true, ForeColor = accent, TextAlign = ContentAlignment.MiddleCenter };
        MaterialLabel number = new() { Text = value, AutoSize = true, HighEmphasis = true, FontType = FontType.H4, Padding = new Padding(0, 4, 0, 4), Margin = new Padding(0, 0, 0, 0) };
        Size measured = TextRenderer.MeasureText(value, number.Font);
        while (measured.Width > 160 && number.Font.Size > 12)
        {
            number.Font = new Font(number.Font.FontFamily, number.Font.Size - 1, number.Font.Style);
            measured = TextRenderer.MeasureText(value, number.Font);
        }
        layout.Controls.Add(caption, 0, 0);
        layout.Controls.Add(glyph, 1, 0);
        layout.Controls.Add(number, 0, 1);
        layout.SetColumnSpan(number, 2);
        layout.Controls.Add(new MaterialLabel { Text = "Updated today", AutoSize = true, HighEmphasis = false }, 0, 2);
        layout.SetColumnSpan(layout.GetControlFromPosition(0, 2), 2);
        card.Controls.Add(layout);
        cards.Controls.Add(card);
    }

    private void DrawSalesChart(object sender, PaintEventArgs e)
    {
        Panel panel = sender as Panel;
        if (panel == null || panel.ClientSize.Width <= 1 || panel.ClientSize.Height <= 1) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var rows = new ReportService().MonthlySales().TakeLast(6).ToList();
        panel.Tag = rows;
        Rectangle area = new(58, 60, panel.ClientSize.Width - 80, panel.ClientSize.Height - 92);
        if (area.Width <= 1 || area.Height <= 1) return;
        if (rows.Count == 0) { DrawChartEmpty(e.Graphics, area); return; }
        decimal maximum = Math.Max(1, rows.Max(x => x.Sales));
        decimal gridStep = RoundedGridStep(maximum / 4m);
        decimal gridMaximum = gridStep * 4m;
        area = new Rectangle(area.X, area.Y, area.Width, area.Height - 18);
        using Pen grid = new(AppTheme.Border, 1);
        using Brush barBrush = new SolidBrush(AppTheme.Secondary);
        using Brush textBrush = new SolidBrush(AppTheme.Muted);
        using StringFormat centered = new() { Alignment = StringAlignment.Center };
        for (int tick = 0; tick <= 4; tick++)
        {
            float y = area.Bottom - area.Height * tick / 4f;
            e.Graphics.DrawLine(grid, area.Left, y, area.Right, y);
            e.Graphics.DrawString(FormatAxisValue(gridStep * tick), AppTheme.SmallFont, textBrush, 4, y - 8);
        }
        float categoryWidth = area.Width / (float)rows.Count;
        float width = Math.Min(56, categoryWidth * 0.6f);
        for (int i = 0; i < rows.Count; i++)
        {
            float height = (float)(rows[i].Sales / gridMaximum) * area.Height;
            float x = area.Left + i * categoryWidth + (categoryWidth - width) / 2f, y = area.Bottom - height;
            if (width > 0 && height > 0) e.Graphics.FillRectangle(barBrush, x, y, width, height);
            string valueLabel = FormatAxisValue(rows[i].Sales);
            e.Graphics.DrawString(valueLabel, AppTheme.SmallFont, textBrush, new RectangleF(x - 18, Math.Max(42, y - 18), width + 36, 16), centered);
            DateTime.TryParseExact(rows[i].Month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime month);
            e.Graphics.DrawString(month.ToString("MMM yyyy", CultureInfo.InvariantCulture), AppTheme.SmallFont, textBrush, new RectangleF(area.Left + i * categoryWidth, area.Bottom + 4, categoryWidth, 18), centered);
        }
    }

    private void SalesChartMouseMove(object sender, MouseEventArgs e)
    {
        Panel panel = (Panel)sender;
        if (panel.Tag is not List<(string Month, decimal Sales)> rows || rows.Count == 0)
        {
            chartToolTip.Hide(panel);
            return;
        }
        int plotWidth = panel.ClientSize.Width - 80;
        if (plotWidth <= 0 || e.X < 58 || e.X >= 58 + plotWidth)
        {
            chartToolTip.Hide(panel);
            return;
        }
        int index = Math.Min(rows.Count - 1, (e.X - 58) * rows.Count / plotWidth);
        DateTime.TryParseExact(rows[index].Month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime month);
        chartToolTip.Show($"{month.ToString("MMM yyyy", CultureInfo.InvariantCulture)}: {rows[index].Sales.ToString("C0", CultureInfo.InvariantCulture)}", panel, e.Location.X + 12, e.Location.Y + 12, 1500);
    }

    private static decimal RoundedGridStep(decimal rawStep)
    {
        if (rawStep <= 0) return 1;
        decimal magnitude = (decimal)Math.Pow(10, Math.Floor(Math.Log10((double)rawStep)));
        decimal normalized = rawStep / magnitude;
        decimal rounded = normalized <= 1 ? 1 : normalized <= 2 ? 2 : normalized <= 5 ? 5 : 10;
        return rounded * magnitude;
    }

    private static string FormatAxisValue(decimal value)
    {
        if (value >= 1_000_000m) return "$" + (value / 1_000_000m).ToString("0.#", CultureInfo.InvariantCulture) + "M";
        if (value >= 1_000m) return "$" + (value / 1_000m).ToString("0.#", CultureInfo.InvariantCulture) + "K";
        return value.ToString("$0", CultureInfo.InvariantCulture);
    }

    private void DrawStatusChart(object sender, PaintEventArgs e)
    {
        Panel panel = sender as Panel;
        if (panel == null || panel.ClientSize.Width < 320 || panel.ClientSize.Height < 190) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var values = new[]
        {
            ("Available", PropertyDL.GetAll().Count(x => x.Status == "Available"), AppTheme.Success),
            ("Booked", PropertyDL.GetAll().Count(x => x.Status == "Booked"), AppTheme.Warning),
            ("Sold", PropertyDL.GetAll().Count(x => x.Status == "Sold"), AppTheme.Danger)
        };
        int total = Math.Max(1, values.Sum(x => x.Item2));
        int diameter = Math.Min(190, panel.ClientSize.Height - 100);
        if (diameter <= 0) return;
        Rectangle pie = new(34, 55, diameter, diameter);
        if (pie.Width <= 0 || pie.Height <= 0) return;
        float start = -90;
        foreach (var value in values)
        {
            float sweep = value.Item2 * 360f / total;
            if (sweep <= 0) continue;
            using Brush brush = new SolidBrush(value.Item3);
            e.Graphics.FillPie(brush, pie, start, sweep);
            start += sweep;
        }
        int hole = diameter / 2;
        using Brush center = new SolidBrush(AppTheme.Surface);
        e.Graphics.FillEllipse(center, pie.X + (diameter - hole) / 2, pie.Y + (diameter - hole) / 2, hole, hole);
        using Brush text = new SolidBrush(AppTheme.Text);
        using Brush muted = new SolidBrush(AppTheme.Muted);
        e.Graphics.DrawString(total.ToString(), AppTheme.DonutTotalFont, text, pie.X + diameter / 2f - 18, pie.Y + diameter / 2f - 13);
        int legendY = 76;
        foreach (var value in values)
        {
            using Brush swatch = new SolidBrush(value.Item3);
            e.Graphics.FillEllipse(swatch, pie.Right + 22, legendY + 3, 10, 10);
            e.Graphics.DrawString($"{value.Item1}  {value.Item2}", AppTheme.BodyFont, muted, pie.Right + 40, legendY);
            legendY += 34;
        }
    }

    private void DrawChartEmpty(Graphics graphics, Rectangle area)
    {
        using Brush brush = new SolidBrush(AppTheme.Muted);
        graphics.DrawString("No chart data available", AppTheme.SmallFont, brush, area.Left + 8, area.Top + 20);
    }

    private void ClearHostedContent()
    {
        foreach (Control child in content.Controls.Cast<Control>().ToList())
        {
            content.Controls.Remove(child);
            child.Dispose();
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        foreach (var module in modulePages.Values)
        {
            if (module.Form == null) continue;
            module.Form.Close();
            module.Form.Dispose();
        }
        base.OnFormClosed(e);
    }
}

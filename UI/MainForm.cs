using RealEstateApp.BL;
using RealEstateApp.DL;

namespace RealEstateApp.UI;

public class MainForm : Form
{
    private readonly User user;
    private readonly Panel content = new() { Dock = DockStyle.Fill };
    private readonly Label pageTitle = new() { Text = "Dashboard", Font = AppTheme.TitleFont, ForeColor = AppTheme.Text, Location = new Point(24, 18), Size = new Size(460, 38) };
    private readonly List<(Panel Item, Button Button)> navigationItems = new();
    private FlowLayoutPanel cards;
    private Panel activeNav;
    private Form activeForm;

    public MainForm(User user)
    {
        this.user = user;
        UIHelper.StyleForm(this, "Real Estate Management System", 1440, 900);
        MinimumSize = new Size(1100, 720);
        BackColor = AppTheme.Page;

        TableLayoutPanel shell = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, BackColor = AppTheme.Page };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 232));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Panel sidebar = BuildSidebar();
        Panel header = BuildHeader();
        content.BackColor = AppTheme.Page;
        shell.Controls.Add(sidebar, 0, 0); shell.SetRowSpan(sidebar, 2);
        shell.Controls.Add(header, 1, 0);
        shell.Controls.Add(content, 1, 1);
        Controls.Add(shell);
        ShowDashboard();
        if (navigationItems.Count > 0) SetActive(navigationItems[0].Item);
        UIHelper.EnableDoubleBuffering(this);
    }

    private Panel BuildSidebar()
    {
        Panel sidebar = new() { Dock = DockStyle.Fill, BackColor = AppTheme.Primary };
        Panel brand = new() { Location = new Point(20, 20), Size = new Size(192, 88), BackColor = AppTheme.Primary };
        brand.Controls.Add(new Label { Text = "◆  GREEN VALLEY", Location = new Point(0, 3), Size = new Size(192, 28), ForeColor = AppTheme.Accent, Font = AppTheme.HeadingFont });
        brand.Controls.Add(new Label { Text = "PROPERTY MANAGEMENT", Location = new Point(1, 35), Size = new Size(190, 22), ForeColor = AppTheme.Surface, Font = AppTheme.SmallFont });
        sidebar.Controls.Add(brand);

        AddMenu(sidebar, "Dashboard", ShowDashboard);
        AddMenu(sidebar, "Properties", () => Open(new PropertyForm(user)));
        AddMenu(sidebar, "Clients", () => Open(new ClientForm(user)));
        if (user.Role == "Admin") AddMenu(sidebar, "Agents", () => Open(new AgentForm(user)));
        if (user.Role != "Accountant") AddMenu(sidebar, "Site Visits", () => Open(new SiteVisitForm(user)));
        if (user.Role != "Accountant") AddMenu(sidebar, "Bookings", () => Open(new BookingForm(user)));
        if (user.Role != "Agent") AddMenu(sidebar, "Payments", () => Open(new PaymentForm(user)));
        AddMenu(sidebar, "Reports", () => Open(new ReportsForm(user)));

        Button logout = UIHelper.Button("⇥   Logout", 20, 0, 192);
        AppTheme.StyleButton(logout, ButtonKind.Secondary);
        logout.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        logout.Location = new Point(20, 0);
        logout.Click += (s, e) => Close();
        sidebar.Controls.Add(logout);
        sidebar.Resize += (s, e) => logout.Location = new Point(20, sidebar.ClientSize.Height - logout.Height - 20);
        return sidebar;
    }

    private Panel BuildHeader()
    {
        Panel header = new() { Dock = DockStyle.Fill, BackColor = AppTheme.Surface, Padding = new Padding(24, 0, 24, 0) };
        header.Controls.Add(pageTitle);
        Panel avatar = new() { Size = new Size(38, 38), Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = AppTheme.Accent };
        AppTheme.RoundedRegion(avatar, 19);
        avatar.Paint += (s, e) =>
        {
            if (avatar.Width < 2 || avatar.Height < 2) return;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using Brush fill = new SolidBrush(AppTheme.Accent);
            e.Graphics.FillEllipse(fill, 0, 0, avatar.Width - 1, avatar.Height - 1);
            using Brush letterBrush = new SolidBrush(AppTheme.Primary);
            using StringFormat format = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            e.Graphics.DrawString(user.UserName.Substring(0, 1).ToUpperInvariant(), AppTheme.HeadingFont, letterBrush, new RectangleF(0, 0, avatar.Width, avatar.Height), format);
        };
        Label welcome = new() { Text = $"Welcome, {user.UserName} ({user.Role})", ForeColor = AppTheme.Muted, Font = AppTheme.BodyFont, TextAlign = ContentAlignment.MiddleRight, Size = new Size(255, 38), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        header.Controls.Add(welcome); header.Controls.Add(avatar);
        header.Resize += (s, e) => { avatar.Location = new Point(header.ClientSize.Width - 24 - avatar.Width, 19); welcome.Location = new Point(avatar.Left - welcome.Width - 12, 19); };
        header.PerformLayout();
        avatar.Location = new Point(header.ClientSize.Width - 24 - avatar.Width, 19);
        welcome.Location = new Point(avatar.Left - welcome.Width - 12, 19);
        return header;
    }

    private void AddMenu(Control menu, string text, Action action)
    {
        string icon = text switch
        {
            "Dashboard" => "◫",
            "Properties" => "⌂",
            "Clients" => "♙",
            "Agents" => "♧",
            "Site Visits" => "◷",
            "Bookings" => "▣",
            "Payments" => "＄",
            _ => "▤"
        };
        Panel item = new() { Location = new Point(0, 124 + navigationItems.Count * 52), Size = new Size(232, 46), BackColor = AppTheme.Primary };
        Panel marker = new() { Dock = DockStyle.Left, Width = 4, BackColor = AppTheme.Accent, Visible = false };
        Button button = new() { Text = $"{icon}    {text}", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(18, 0, 0, 0), FlatStyle = FlatStyle.Flat, BackColor = AppTheme.Primary, ForeColor = AppTheme.Surface, Font = AppTheme.BodyFont, Cursor = Cursors.Hand };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = AppTheme.Secondary;
        button.Click += (s, e) => { SetActive(item); pageTitle.Text = text; action(); };
        item.Controls.Add(button); item.Controls.Add(marker); menu.Controls.Add(item);
        navigationItems.Add((item, button));
        if (text == "Dashboard") activeNav = item;
    }

    private void SetActive(Panel selected)
    {
        activeNav = selected;
        foreach (var entry in navigationItems)
        {
            bool active = entry.Item == selected;
            entry.Item.BackColor = active ? AppTheme.Secondary : AppTheme.Primary;
            entry.Button.BackColor = active ? AppTheme.Secondary : AppTheme.Primary;
            entry.Item.Controls.OfType<Panel>().First().Visible = active;
        }
    }

    private void Open(Form form)
    {
        CloseActiveForm();
        ClearHostedContent();
        activeForm = form;
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        content.Controls.Clear();
        content.Controls.Add(form);
        form.Show();
        pageTitle.Text = form.Text;
    }

    private void ShowDashboard()
    {
        CloseActiveForm();
        pageTitle.Text = "Dashboard";
        ClearHostedContent();
        Panel dashboard = new() { Dock = DockStyle.Fill, BackColor = AppTheme.Page, AutoScroll = true, Padding = new Padding(20) };
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = AppTheme.Page };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 56));
        Label sectionTitle = new() { Text = "Portfolio overview", Dock = DockStyle.Fill, Font = AppTheme.HeadingFont, ForeColor = AppTheme.Text, TextAlign = ContentAlignment.MiddleLeft };
        cards = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, AutoScroll = true, Padding = new Padding(0, 4, 0, 4), BackColor = AppTheme.Page };
        TableLayoutPanel chartRow = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = AppTheme.Page, Padding = new Padding(0, 8, 0, 0) };
        chartRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        chartRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        Panel sales = CreateChartCard("Monthly sales", DrawSalesChart);
        Panel status = CreateChartCard("Property status", DrawStatusChart);
        chartRow.Controls.Add(sales, 0, 0); chartRow.Controls.Add(status, 1, 0);
        layout.Controls.Add(sectionTitle, 0, 0); layout.Controls.Add(cards, 0, 1); layout.Controls.Add(chartRow, 0, 2);
        dashboard.Controls.Add(layout);
        content.Controls.Add(dashboard);
        RefreshCards();
    }

    private Panel CreateChartCard(string title, PaintEventHandler paint)
    {
        Panel panel = new() { Dock = DockStyle.Fill, BackColor = AppTheme.Surface, Margin = new Padding(8) };
        AppTheme.StyleCard(panel);
        panel.Controls.Add(new Label { Text = title, Location = new Point(18, 12), Size = new Size(350, 28), Font = AppTheme.HeadingFont, ForeColor = AppTheme.Text });
        panel.Paint += paint;
        UIHelper.EnableDoubleBuffering(panel);
        return panel;
    }

    private void RefreshCards()
    {
        if (cards == null) return;
        cards.Controls.Clear();
        int total = PropertyDL.GetAll().Count, available = PropertyDL.GetAll().Count(p => p.Status == "Available"), booked = PropertyDL.GetAll().Count(p => p.Status == "Booked"), sold = PropertyDL.GetAll().Count(p => p.Status == "Sold");
        decimal revenue = PaymentDL.GetAll().Sum(p => p.Amount);
        AddCard("Total properties", total.ToString(), "⌂", AppTheme.Primary);
        AddCard("Available", available.ToString(), "✓", AppTheme.Success);
        AddCard("Booked", booked.ToString(), "◷", AppTheme.Warning);
        AddCard("Sold", sold.ToString(), "▣", AppTheme.Danger);
        AddCard("Clients", ClientDL.GetAll().Count.ToString(), "♙", AppTheme.Info);
        AddCard("Pending installments", new ReportService().PendingOverdueInstallments().Count.ToString(), "◷", AppTheme.Warning);
        AddCard("Total revenue", revenue.ToString("C0"), "＄", AppTheme.Accent);
    }

    private void AddCard(string title, string value, string icon, Color accent)
    {
        Panel card = new() { Size = new Size(218, 112), BackColor = AppTheme.Surface, Margin = new Padding(7), Padding = new Padding(14) };
        AppTheme.StyleCard(card);
        Panel bar = new() { Location = new Point(0, 0), Size = new Size(5, card.Height), BackColor = accent };
        Label glyph = new() { Text = icon, Location = new Point(166, 15), Size = new Size(34, 34), ForeColor = accent, Font = AppTheme.IconFont, TextAlign = ContentAlignment.MiddleCenter };
        Label number = new() { Text = value, Location = new Point(16, 20), Size = new Size(165, 40), ForeColor = AppTheme.Text, Font = AppTheme.MetricFont, AutoEllipsis = true };
        Label caption = new() { Text = title, Location = new Point(16, 67), Size = new Size(185, 24), ForeColor = AppTheme.Muted, Font = AppTheme.SmallFont };
        card.Controls.Add(bar); card.Controls.Add(glyph); card.Controls.Add(number); card.Controls.Add(caption);
        card.MouseEnter += (s, e) => card.BackColor = AppTheme.SoftSelection;
        card.MouseLeave += (s, e) => card.BackColor = AppTheme.Surface;
        foreach (Control child in card.Controls) { child.MouseEnter += (s, e) => card.BackColor = AppTheme.SoftSelection; child.MouseLeave += (s, e) => card.BackColor = AppTheme.Surface; }
        cards.Controls.Add(card);
    }

    private void DrawSalesChart(object sender, PaintEventArgs e)
    {
        Panel panel = sender as Panel;
        if (panel == null || panel.ClientSize.Width < 180 || panel.ClientSize.Height < 140) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Rectangle area = new(28, 54, panel.ClientSize.Width - 52, panel.ClientSize.Height - 88);
        if (area.Width <= 0 || area.Height <= 0) return;
        using Pen axis = new(AppTheme.Border, 1);
        e.Graphics.DrawLine(axis, area.Left, area.Bottom, area.Right, area.Bottom);
        var rows = new ReportService().MonthlySales().TakeLast(6).ToList();
        if (rows.Count == 0) { DrawChartEmpty(e.Graphics, area); return; }
        decimal maximum = Math.Max(1, rows.Max(x => x.Sales));
        float gap = 12, width = Math.Max(14, (area.Width - gap * (rows.Count + 1)) / rows.Count);
        using Brush barBrush = new SolidBrush(AppTheme.Secondary);
        using Brush textBrush = new SolidBrush(AppTheme.Muted);
        using StringFormat centered = new() { Alignment = StringAlignment.Center };
        for (int i = 0; i < rows.Count; i++)
        {
            float height = (float)(rows[i].Sales / maximum) * (area.Height - 30);
            float x = area.Left + gap + i * (width + gap), y = area.Bottom - height;
            if (width > 0 && height > 0) e.Graphics.FillRectangle(barBrush, x, y, width, height);
            e.Graphics.DrawString(rows[i].Sales.ToString("0.#"), AppTheme.SmallFont, textBrush, new RectangleF(x - 4, y - 18, width + 8, 16), centered);
            e.Graphics.DrawString(rows[i].Month.Substring(5), AppTheme.SmallFont, textBrush, new RectangleF(x - 6, area.Bottom + 5, width + 12, 18), centered);
        }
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

    private void CloseActiveForm()
    {
        if (activeForm == null) return;
        content.Controls.Remove(activeForm);
        activeForm.Close();
        activeForm.Dispose();
        activeForm = null;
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
        CloseActiveForm();
        base.OnFormClosed(e);
    }
}

using RealEstateApp.BL;
using RealEstateApp.DL;
using MaterialSkin.Controls;

namespace RealEstateApp.UI;

public class ReportsForm : MaterialForm
{
    private readonly User user;
    private readonly ReportService service = new();
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    public ReportsForm(User user)
    {
        this.user = user; UIHelper.StyleForm(this, "Management reports", 1100, 720);
        Controls.Add(tabs);
        AddChartTab("Monthly Sales", true);
        AddChartTab("Revenue Trend", false);
        AddGridTab("Pending Installments", "pending");
        AddGridTab("Agent Performance", "agents");
        RefreshReports();
    }
    private void AddChartTab(string title, bool sales)
    {
        TabPage page = new(title) { BackColor = AppTheme.Page, ForeColor = AppTheme.Text }; DataGridView grid = UIHelper.Grid(12, 12, 550, 590); Panel chart = new() { Location = new Point(575, 12), Size = new Size(485, 590), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, BackColor = AppTheme.Surface };
        AppTheme.StyleCard(chart);
        page.Controls.Add(grid); page.Controls.Add(chart); page.Tag = (sales ? "sales" : "revenue", grid, chart); tabs.TabPages.Add(page);
    }
    private void AddGridTab(string title, string kind)
    {
        TabPage page = new(title) { BackColor = AppTheme.Page, ForeColor = AppTheme.Text }; DataGridView grid = UIHelper.Grid(15, 15, 1030, 610); page.Controls.Add(grid); page.Tag = (kind, grid, (Panel)null); tabs.TabPages.Add(page);
    }
    private void RefreshReports()
    {
        foreach (TabPage page in tabs.TabPages)
        {
            var data = ((string Kind, DataGridView Grid, Panel Chart))page.Tag;
            if (data.Kind == "sales")
            {
                var rows = service.MonthlySales(); if (user.Role == "Agent") rows = DL.BookingDL.GetAll().Where(x => x.AgentId == user.AgentId).GroupBy(x => x.BookingDate.ToString("yyyy-MM")).OrderBy(x => x.Key).Select(x => (x.Key, x.Sum(b => b.TotalAmount))).ToList();
                data.Grid.DataSource = rows.Select(x => new { x.Month, Sales = x.Sales }).ToList(); SetChart(rows.Select(x => (x.Month, x.Sales)).ToList(), data.Chart);
            }
            else if (data.Kind == "revenue")
            {
                var rows = user.Role == "Agent"
                    ? PaymentDL.GetAll().Where(p => BookingDL.GetById(p.BookingId)?.AgentId == user.AgentId).GroupBy(p => p.PaymentDate.ToString("yyyy-MM")).OrderBy(g => g.Key).Select(g => (Month: g.Key, Revenue: g.Sum(p => p.Amount))).ToList()
                    : service.RevenueTrend();
                data.Grid.DataSource = rows.Select(x => new { x.Month, x.Revenue }).ToList(); SetChart(rows.Select(x => (x.Month, x.Revenue)).ToList(), data.Chart);
            }
            else if (data.Kind == "pending") data.Grid.DataSource = service.PendingOverdueInstallments().Where(x => user.Role != "Agent" || BookingDL.GetById(x.BookingId)?.AgentId == user.AgentId).Select(x => new { x.BookingId, x.InstallmentNo, x.DueDate, x.Amount, x.PaidAmount, x.Status }).ToList();
            else if (data.Kind == "agents") data.Grid.DataSource = service.AgentPerformance().Where(x => user.Role != "Agent" || AgentDL.GetAll().FirstOrDefault(a => a.Name == x.Agent)?.Id == user.AgentId).Select(x => new { x.Agent, x.Bookings, x.Sales, x.Commission }).ToList();
        }
    }
    private void SetChart(List<(string Month, decimal Amount)> data, Panel chart)
    {
        chart.Tag = data;
        chart.Paint -= ChartPaint;
        chart.Paint += ChartPaint;
        chart.Invalidate();
    }
    private void ChartPaint(object sender, PaintEventArgs e)
    {
        Control chart = sender as Control;
        if (chart == null || chart.ClientSize.Width < 180 || chart.ClientSize.Height < 180) return;
        DrawChart(e.Graphics, chart.ClientRectangle, (List<(string Month, decimal Amount)>)chart.Tag);
    }

    private void DrawChart(Graphics graphics, Rectangle bounds, List<(string Month, decimal Amount)> data)
    {
        if (bounds.Width < 180 || bounds.Height < 180) return;
        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        graphics.Clear(AppTheme.Surface);
        Font font = AppTheme.SmallFont;
        using Brush text = new SolidBrush(AppTheme.Muted);
        using Brush bars = new SolidBrush(UIHelper.Primary);
        using Brush heading = new SolidBrush(AppTheme.Primary);
        using Pen grid = new(AppTheme.Border, 1);
        graphics.DrawString("Monthly totals", AppTheme.ChartTitleFont, heading, 16, 14);
        if (data == null || data.Count == 0) { graphics.DrawString("No data available", font, text, 20, 60); return; }
        Rectangle plot = new(62, 60, bounds.Width - 82, bounds.Height - 132);
        if (plot.Width <= 0 || plot.Height <= 22) return;
        decimal max = data.Max(x => x.Amount); if (max <= 0) max = 1;
        for (int tick = 0; tick <= 4; tick++)
        {
            float y = plot.Bottom - plot.Height * tick / 4f;
            graphics.DrawLine(grid, plot.Left, y, plot.Right, y);
            graphics.DrawString((max * tick / 4m).ToString("0.#"), font, text, 8, y - 8);
        }
        float barWidth = Math.Max(12, (plot.Width - 18f) / data.Count - 12);
        for (int i = 0; i < data.Count; i++)
        {
            float height = (float)(data[i].Amount / max) * (plot.Height - 22);
            float x = plot.Left + 9 + i * (barWidth + 12); float y = plot.Bottom - height;
            if (barWidth > 0 && height > 0) graphics.FillRectangle(bars, x, y, barWidth, height);
            graphics.DrawString(data[i].Amount.ToString("0.#"), font, text, x - 5, Math.Max(47, y - 20));
            graphics.DrawString(data[i].Month, font, text, x - 9, plot.Bottom + 8);
        }
        graphics.FillRectangle(bars, bounds.Right - 122, 18, 10, 10);
        graphics.DrawString("Monthly amount", font, text, bounds.Right - 106, 15);
    }
}

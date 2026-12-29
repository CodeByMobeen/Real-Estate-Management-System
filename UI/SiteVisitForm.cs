using RealEstateApp.BL;
using RealEstateApp.DL;
using MaterialSkin.Controls;

namespace RealEstateApp.UI;

public class SiteVisitForm : MaterialForm
{
    private readonly ComboBox property, client, agent, status, statusFilter;
    private readonly DateTimePicker date;
    private readonly TextBox notes;
    private readonly DataGridView grid;
    private int selectedId;
    public SiteVisitForm(User user)
    {
        UIHelper.StyleForm(this, "Site visits", 1100, 680);
        property = UIHelper.ComboBox(140, 20, 240); property.DataSource = PropertyDL.GetAll(); Add("Property", property, 15, 20);
        client = UIHelper.ComboBox(520, 20, 220); client.DataSource = ClientDL.GetAll(); Add("Client", client, 395, 20);
        agent = UIHelper.ComboBox(870, 20, 190); agent.DataSource = AgentDL.GetAll(); Add("Agent", agent, 745, 20);
        date = UIHelper.DatePicker(140, 76, 240); Add("Visit date", date, 15, 76);
        status = UIHelper.ComboBox(520, 76, 220, "Scheduled", "Completed", "Cancelled"); Add("Status", status, 395, 76);
        notes = UIHelper.TextBox(870, 76, 190); Add("Notes", notes, 745, 76);
        Button save = UIHelper.Button("Schedule / Update", 140, 118, 150); save.Click += Save; Controls.Add(save);
        Button clear = UIHelper.Button("Clear", 300, 118, 80); clear.Click += (s, e) => { selectedId = 0; notes.Clear(); }; Controls.Add(clear);
        statusFilter = UIHelper.ComboBox(520, 130, 220, "All", "Scheduled", "Completed", "Cancelled"); statusFilter.SelectedIndexChanged += (s, e) => RefreshGrid(); Add("Filter status", statusFilter, 395, 130);
        grid = UIHelper.Grid(20, 180, 1040, 435); grid.CellClick += Select; Controls.Add(grid); RefreshGrid();
    }
    private void Add(string label, Control control, int x, int y) { Label caption = UIHelper.Label(label, control.Left, control.Top - 18, control.Width); caption.Height = 16; Controls.Add(caption); Controls.Add(control); }
    private void RefreshGrid()
    {
        IEnumerable<SiteVisit> visits = SiteVisitDL.GetAll();
        if (statusFilter?.SelectedIndex > 0) visits = visits.Where(x => x.Status == statusFilter.Text);
        grid.DataSource = visits.Select(x => new { x.VisitId, Property = PropertyDL.GetById(x.PropertyId)?.Address, Client = ClientDL.GetById(x.ClientId)?.Name, Agent = AgentDL.GetById(x.AgentId)?.Name, x.VisitDate, x.Status, x.Notes }).ToList();
    }
    private void Save(object sender, EventArgs e)
    {
        if (property.SelectedItem == null || client.SelectedItem == null || agent.SelectedItem == null || date.Value.Date < DateTime.Today) { MessageBox.Show("Select a property, client, agent and a valid visit date."); return; }
        Property p = (Property)property.SelectedItem; Client c = (Client)client.SelectedItem; Agent a = (Agent)agent.SelectedItem;
        SiteVisit visit = new(selectedId, p.PropertyId, c.Id, a.Id, date.Value.Date, status.Text, notes.Text.Trim());
        if (selectedId == 0) SiteVisitDL.Add(visit); else SiteVisitDL.Update(visit);
        selectedId = 0; RefreshGrid(); MessageBox.Show("Site visit saved.");
    }
    private void Select(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return; selectedId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["VisitId"].Value); SiteVisit v = SiteVisitDL.GetById(selectedId);
        property.SelectedItem = PropertyDL.GetById(v.PropertyId); client.SelectedItem = ClientDL.GetById(v.ClientId); agent.SelectedItem = AgentDL.GetById(v.AgentId); date.Value = v.VisitDate; status.SelectedItem = v.Status; notes.Text = v.Notes;
    }
}

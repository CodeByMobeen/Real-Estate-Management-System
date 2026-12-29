using RealEstateApp.BL;
using RealEstateApp.DL;
using MaterialSkin.Controls;

namespace RealEstateApp.UI;

public class AgentForm : MaterialForm
{
    private readonly TextBox name, cnic, phone, email, rate, search;
    private readonly DataGridView grid;
    private int selectedId;
    public AgentForm(User user)
    {
        UIHelper.StyleForm(this, "Agents", 1050, 660);
        name = UIHelper.TextBox(140, 22, 185); Add("Name", name, 15, 22);
        cnic = UIHelper.TextBox(490, 22, 185); Add("CNIC", cnic, 365, 22);
        phone = UIHelper.TextBox(140, 70, 185); Add("Phone", phone, 15, 70);
        email = UIHelper.TextBox(490, 70, 185); Add("Email", email, 365, 70);
        rate = UIHelper.TextBox(840, 22, 150); Add("Commission %", rate, 715, 22);
        search = UIHelper.TextBox(140, 120, 185); Add("Search", search, 15, 120); search.TextChanged += (s, e) => RefreshGrid();
        Button add = UIHelper.Button("Add", 365, 112, 80); add.Click += (s, e) => Save(false); Controls.Add(add);
        Button update = UIHelper.Button("Update", 450, 112, 85); update.Click += (s, e) => Save(true); Controls.Add(update);
        Button delete = UIHelper.Button("Delete", 540, 112, 85); delete.Click += Delete; Controls.Add(delete);
        Button clear = UIHelper.Button("Clear", 630, 112, 80); clear.Click += (s, e) => Clear(); Controls.Add(clear);
        grid = UIHelper.Grid(20, 170, 990, 435); grid.CellClick += SelectRow; Controls.Add(grid); RefreshGrid();
    }
    private void Add(string label, Control control, int x, int y) { Label caption = UIHelper.Label(label, control.Left, control.Top - 18, control.Width); caption.Height = 16; Controls.Add(caption); Controls.Add(control); }
    private void RefreshGrid() { grid.DataSource = AgentDL.Search(search.Text).Select(x => new { x.Id, x.Name, x.Cnic, x.Phone, x.Email, x.CommissionRate }).ToList(); }
    private void Save(bool update)
    {
        if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(phone.Text) || !decimal.TryParse(rate.Text, out decimal commission) || commission < 0 || commission > 100) { MessageBox.Show("Enter a name, phone and commission rate between 0 and 100."); return; }
        try { Agent a = new(update ? selectedId : 0, name.Text.Trim(), cnic.Text.Trim(), phone.Text.Trim(), email.Text.Trim(), commission); if (update) { if (selectedId == 0) { MessageBox.Show("Select an agent to update."); return; } AgentDL.Update(a); } else AgentDL.Add(a); RefreshGrid(); Clear(); MessageBox.Show("Agent saved."); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to save agent"); }
    }
    private void SelectRow(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex < 0) return; selectedId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["Id"].Value); Agent a = AgentDL.GetById(selectedId); name.Text = a.Name; cnic.Text = a.Cnic; phone.Text = a.Phone; email.Text = a.Email; rate.Text = a.CommissionRate.ToString(); }
    private void Delete(object sender, EventArgs e) { if (selectedId == 0) { MessageBox.Show("Select an agent."); return; } if (BookingDL.GetAll().Any(x => x.AgentId == selectedId && x.Status == "Active")) { MessageBox.Show("Agent has active bookings."); return; } if (MessageBox.Show("Delete selected agent?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { AgentDL.Delete(selectedId); RefreshGrid(); Clear(); } }
    private void Clear() { selectedId = 0; name.Clear(); cnic.Clear(); phone.Clear(); email.Clear(); rate.Clear(); }
}

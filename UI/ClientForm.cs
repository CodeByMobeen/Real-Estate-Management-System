using RealEstateApp.BL;
using RealEstateApp.DL;
using MaterialSkin.Controls;

namespace RealEstateApp.UI;

public class ClientForm : MaterialForm
{
    private readonly User user;
    private readonly TextBox name, cnic, phone, email, search;
    private readonly ComboBox type;
    private readonly DataGridView grid;
    private int selectedId;
    public ClientForm(User user)
    {
        this.user = user; UIHelper.StyleForm(this, "Clients", 1100, 690);
        name = UIHelper.TextBox(135, 20, 190); Add("Name", name, 15, 20);
        cnic = UIHelper.TextBox(485, 20, 190); Add("CNIC", cnic, 365, 20);
        phone = UIHelper.TextBox(135, 76, 190); Add("Phone", phone, 15, 76);
        email = UIHelper.TextBox(485, 76, 190); Add("Email", email, 365, 76);
        type = UIHelper.ComboBox(835, 20, 190, "Buyer", "Seller", "Tenant"); Add("Type", type, 715, 20);
        search = UIHelper.TextBox(135, 126, 190); Add("Search", search, 15, 126); search.TextChanged += (s, e) => RefreshGrid();
        Button add = UIHelper.Button("Add", 365, 112, 80); add.Click += (s, e) => Save(false); Controls.Add(add);
        Button update = UIHelper.Button("Update", 450, 112, 85); update.Click += (s, e) => Save(true); Controls.Add(update);
        Button delete = UIHelper.Button("Delete", 540, 112, 85); delete.Visible = user.Role == "Admin"; delete.Click += Delete; Controls.Add(delete);
        Button history = UIHelper.Button("View History", 630, 112, 120); history.Click += History; Controls.Add(history);
        Button clear = UIHelper.Button("Clear", 755, 112, 80); clear.Click += (s, e) => Clear(); Controls.Add(clear);
        if (user.Role == "Accountant") { add.Visible = update.Visible = false; }
        grid = UIHelper.Grid(20, 170, 1040, 455); grid.CellClick += SelectRow; Controls.Add(grid); RefreshGrid();
    }
    private void Add(string label, Control control, int x, int y) { Label caption = UIHelper.Label(label, control.Left, control.Top - 18, control.Width); caption.Height = 16; Controls.Add(caption); Controls.Add(control); }
    private void RefreshGrid() { grid.DataSource = ClientDL.Search(search.Text).Select(x => new { x.Id, x.Name, x.Cnic, x.Phone, x.Email, x.ClientType }).ToList(); }
    private void Save(bool update)
    {
        if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(phone.Text) || string.IsNullOrWhiteSpace(cnic.Text)) { MessageBox.Show("Name, CNIC and phone are required."); return; }
        try { Client x = new(update ? selectedId : 0, name.Text.Trim(), cnic.Text.Trim(), phone.Text.Trim(), email.Text.Trim(), type.Text); if (update) { if (selectedId == 0) { MessageBox.Show("Select a client to update."); return; } ClientDL.Update(x); } else ClientDL.Add(x); RefreshGrid(); Clear(); MessageBox.Show("Client saved."); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to save client"); }
    }
    private void SelectRow(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex < 0) return; selectedId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["Id"].Value); Client x = ClientDL.GetById(selectedId); name.Text = x.Name; cnic.Text = x.Cnic; phone.Text = x.Phone; email.Text = x.Email; type.SelectedItem = x.ClientType; }
    private void Delete(object sender, EventArgs e) { if (selectedId == 0) { MessageBox.Show("Select a client."); return; } if (BookingDL.GetAll().Any(x => x.ClientId == selectedId && x.Status == "Active")) { MessageBox.Show("Client has active bookings."); return; } if (MessageBox.Show("Delete selected client?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { ClientDL.Delete(selectedId); Clear(); RefreshGrid(); } }
    private void History(object sender, EventArgs e)
    {
        if (selectedId == 0) { MessageBox.Show("Select a client."); return; }
        string bookings = string.Join(Environment.NewLine, BookingDL.GetAll().Where(x => x.ClientId == selectedId).Select(x => $"Booking #{x.BookingId}: Property #{x.PropertyId}, {x.Status}, {x.TotalAmount:C}"));
        string visits = string.Join(Environment.NewLine, SiteVisitDL.GetAll().Where(x => x.ClientId == selectedId).Select(x => $"Visit #{x.VisitId}: {x.VisitDate:d}, {x.Status}"));
        MessageBox.Show($"Bookings:\n{(bookings.Length == 0 ? "None" : bookings)}\n\nSite visits:\n{(visits.Length == 0 ? "None" : visits)}", "Client history");
    }
    private void Clear() { selectedId = 0; name.Clear(); cnic.Clear(); phone.Clear(); email.Clear(); }
}

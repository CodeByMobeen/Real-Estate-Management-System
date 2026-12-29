using RealEstateApp.BL;
using RealEstateApp.DL;
using MaterialSkin.Controls;

namespace RealEstateApp.UI;

public class BookingForm : MaterialForm
{
    private readonly ComboBox property, client, agent;
    private readonly TextBox total, down, count;
    private readonly DataGridView bookings, installments;
    private readonly User user;
    private int selectedBooking;
    public BookingForm(User user)
    {
        this.user = user; UIHelper.StyleForm(this, "Bookings and installment plans", 1160, 760);
        property = UIHelper.ComboBox(135, 18, 245); property.DataSource = PropertyDL.GetAll().Where(x => x.Status == "Available").ToList(); Add("Available property", property, 10, 18);
        client = UIHelper.ComboBox(510, 18, 220); client.DataSource = ClientDL.GetAll(); Add("Client", client, 385, 18);
        agent = UIHelper.ComboBox(855, 18, 200); agent.DataSource = AgentDL.GetAll(); Add("Agent", agent, 730, 18);
        total = UIHelper.TextBox(135, 74, 245); Add("Total amount", total, 10, 74);
        down = UIHelper.TextBox(510, 74, 220); Add("Down payment", down, 385, 74);
        count = UIHelper.TextBox(855, 74, 200); Add("Installments", count, 730, 74);
        Button create = UIHelper.Button("Create Booking", 135, 116, 135); create.Click += Create; Controls.Add(create);
        Button cancel = UIHelper.Button("Cancel Booking", 280, 116, 135); cancel.Click += Cancel; cancel.Visible = user.Role == "Admin"; Controls.Add(cancel);
        bookings = UIHelper.Grid(20, 164, 1100, 255); bookings.CellClick += SelectBooking; Controls.Add(bookings);
        Controls.Add(new Label { Text = "Selected booking installment plan", ForeColor = AppTheme.Primary, Font = AppTheme.HeadingFont, Location = new Point(20, 428), Size = new Size(420, 28) });
        installments = UIHelper.Grid(20, 462, 1100, 245); Controls.Add(installments); RefreshBookings();
    }
    private void Add(string label, Control control, int x, int y) { Label caption = UIHelper.Label(label, control.Left, control.Top - 18, control.Width); caption.Height = 16; Controls.Add(caption); Controls.Add(control); }
    private void Create(object sender, EventArgs e)
    {
        try
        {
            if (property.SelectedItem == null || client.SelectedItem == null || agent.SelectedItem == null || !decimal.TryParse(total.Text, out decimal amount) || !decimal.TryParse(down.Text, out decimal dp) || !int.TryParse(count.Text, out int n)) throw new InvalidOperationException("Complete all booking fields with valid numbers.");
            Property p = (Property)property.SelectedItem; Client c = (Client)client.SelectedItem; Agent a = (Agent)agent.SelectedItem;
            Booking result = new BookingService().Create(p.PropertyId, c.Id, a.Id, amount, dp, n);
            MessageBox.Show($"Booking #{result.BookingId} created. Registration fee: {p.CalculateRegistrationFee():C}", "Booking created");
            RefreshAvailableProperties(); RefreshBookings();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to create booking", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    private void Cancel(object sender, EventArgs e)
    {
        if (selectedBooking == 0) { MessageBox.Show("Select a booking first."); return; }
        try { new BookingService().Cancel(selectedBooking); RefreshAvailableProperties(); RefreshBookings(); MessageBox.Show("Booking cancelled; property is available again."); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to cancel booking"); }
    }
    private void RefreshAvailableProperties() { property.DataSource = PropertyDL.GetAll().Where(x => x.Status == "Available").ToList(); }
    private void RefreshBookings() { bookings.DataSource = BookingDL.GetAll().Select(x => new { x.BookingId, Property = PropertyDL.GetById(x.PropertyId)?.Address, Client = ClientDL.GetById(x.ClientId)?.Name, Agent = AgentDL.GetById(x.AgentId)?.Name, x.BookingDate, x.TotalAmount, Paid = x.GetPaidAmount(), Remaining = x.GetRemainingAmount(), x.Status }).ToList(); }
    private void SelectBooking(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return; selectedBooking = Convert.ToInt32(bookings.Rows[e.RowIndex].Cells["BookingId"].Value);
        Booking b = BookingDL.GetById(selectedBooking); installments.DataSource = b.Installments.Select(x => new { x.InstallmentNo, x.DueDate, x.Amount, x.PaidAmount, x.Status }).ToList();
    }
}

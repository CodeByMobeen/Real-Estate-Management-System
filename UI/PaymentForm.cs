using RealEstateApp.BL;
using RealEstateApp.DL;
using MaterialSkin.Controls;

namespace RealEstateApp.UI;

public class PaymentForm : MaterialForm
{
    private readonly ComboBox booking, installment, method;
    private readonly TextBox amount;
    private readonly DateTimePicker date;
    private readonly Label remaining;
    private readonly DataGridView plan, overdue, payments;
    private int selectedPayment;
    public PaymentForm(User user)
    {
        UIHelper.StyleForm(this, "Payments and receipts", 1180, 800);
        booking = UIHelper.ComboBox(145, 18, 245); Add("Active booking", booking, 20, 18);
        installment = UIHelper.ComboBox(520, 18, 210, "General payment"); Add("Installment", installment, 395, 18);
        amount = UIHelper.TextBox(855, 18, 150); Add("Amount", amount, 730, 18);
        method = UIHelper.ComboBox(145, 74, 245, "Cash", "Bank", "Cheque"); Add("Method", method, 20, 74);
        date = UIHelper.DatePicker(520, 74, 210); Add("Payment date", date, 395, 74);
        Button record = UIHelper.Button("Record payment", 855, 74, 150); record.Click += Record; Controls.Add(record);
        Button receipt = UIHelper.Button("Print receipt", 1010, 74, 130); receipt.Click += Receipt; Controls.Add(receipt);
        remaining = new Label { Location = new Point(20, 122), Size = new Size(500, 28), ForeColor = AppTheme.Primary, Font = AppTheme.HeadingFont }; Controls.Add(remaining);
        Controls.Add(new Label { Text = "Installment plan", Location = new Point(20, 152), Size = new Size(240, 24), ForeColor = AppTheme.Primary, Font = AppTheme.HeadingFont }); plan = UIHelper.Grid(20, 178, 550, 170); Controls.Add(plan);
        Controls.Add(new Label { Text = "Payments", Location = new Point(590, 152), Size = new Size(240, 24), ForeColor = AppTheme.Primary, Font = AppTheme.HeadingFont }); payments = UIHelper.Grid(590, 178, 550, 170); payments.CellClick += (s, e) => { if (e.RowIndex >= 0) selectedPayment = Convert.ToInt32(payments.Rows[e.RowIndex].Cells["PaymentId"].Value); }; Controls.Add(payments);
        Controls.Add(new Label { Text = "Pending / overdue installments", Location = new Point(20, 360), Size = new Size(400, 24), ForeColor = AppTheme.Primary, Font = AppTheme.HeadingFont }); overdue = UIHelper.Grid(20, 386, 1120, 320); Controls.Add(overdue);
        booking.SelectedIndexChanged += (s, e) => RefreshSelection();
        LoadBookings(); RefreshOverdue(); RefreshSelection();
    }
    private void Add(string label, Control control, int x, int y) { Label caption = UIHelper.Label(label, control.Left, control.Top - 18, control.Width); caption.Height = 16; Controls.Add(caption); Controls.Add(control); }
    private void LoadBookings()
    {
        booking.DataSource = BookingDL.GetAll().Where(x => x.Status == "Active").ToList();
        booking.DisplayMember = "BookingId";
    }
    private Booking SelectedBooking => booking.SelectedItem as Booking;
    private void RefreshSelection()
    {
        Booking b = SelectedBooking;
        if (b == null) { remaining.Text = "No active bookings."; plan.DataSource = null; payments.DataSource = null; return; }
        remaining.Text = $"Booking #{b.BookingId} | Paid: {b.GetPaidAmount():C} | Remaining: {b.GetRemainingAmount():C}";
        installment.DataSource = null; installment.Items.Clear(); installment.Items.Add("General payment");
        foreach (Installment item in b.Installments.Where(x => x.Status != "Paid")) installment.Items.Add(item);
        installment.DisplayMember = "InstallmentNo"; installment.SelectedIndex = 0;
        plan.DataSource = b.Installments.Select(x => new { x.InstallmentNo, x.DueDate, x.Amount, x.PaidAmount, x.Status }).ToList();
        payments.DataSource = b.Payments.Select(x => new { x.PaymentId, x.PaymentDate, x.Amount, x.Method, x.InstallmentId }).ToList();
        RefreshOverdue();
    }
    private void RefreshOverdue()
    {
        foreach (Booking b in BookingDL.GetAll()) foreach (Installment i in b.Installments) i.RefreshStatus();
        overdue.DataSource = new ReportService().PendingOverdueInstallments().Select(x => new { x.InstallmentId, x.BookingId, x.InstallmentNo, x.DueDate, x.Amount, x.PaidAmount, x.Status }).ToList();
    }
    private void Record(object sender, EventArgs e)
    {
        if (SelectedBooking == null || !decimal.TryParse(amount.Text, out decimal value) || value <= 0 || date.Value.Date > DateTime.Today) { MessageBox.Show("Select a booking, enter a positive amount, and choose a valid payment date."); return; }
        try
        {
            int? installmentId = null;
            if (installment.SelectedItem is Installment selected) installmentId = selected.InstallmentId;
            new BookingService().RecordPayment(SelectedBooking.BookingId, value, method.Text, date.Value.Date, installmentId);
            amount.Clear(); RefreshSelection(); RefreshOverdue(); MessageBox.Show("Payment recorded.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to record payment", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    private void Receipt(object sender, EventArgs e)
    {
        Payment payment = PaymentDL.GetById(selectedPayment);
        if (payment == null) { MessageBox.Show("Select a payment from the payments list."); return; }
        using ReceiptForm form = new(payment, BookingDL.GetById(payment.BookingId), ClientDL.GetById(BookingDL.GetById(payment.BookingId).ClientId));
        form.ShowDialog(FindForm() ?? this);
    }
}

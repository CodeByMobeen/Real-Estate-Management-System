using System.Drawing.Printing;
using RealEstateApp.BL;
using MaterialSkin.Controls;

namespace RealEstateApp.UI;

public class ReceiptForm : MaterialForm
{
    private readonly PrintDocument document = new();
    private readonly Payment payment;
    private readonly Booking booking;
    private readonly Client client;
    public ReceiptForm(Payment payment, Booking booking, Client client)
    {
        this.payment = payment;
        this.booking = booking;
        this.client = client;
        UIHelper.StyleForm(this, "Payment receipt", 620, 680);
        Panel paper = new() { Location = new Point(48, 28), Size = new Size(508, 535), BackColor = AppTheme.Surface };
        AppTheme.StyleCard(paper);
        paper.Controls.Add(new Label { Text = "GREEN VALLEY", Location = new Point(30, 28), Size = new Size(448, 32), Font = AppTheme.TitleFont, ForeColor = AppTheme.Primary, TextAlign = ContentAlignment.MiddleCenter });
        paper.Controls.Add(new Label { Text = "PROPERTY MANAGEMENT  ·  PAYMENT RECEIPT", Location = new Point(30, 66), Size = new Size(448, 24), Font = AppTheme.SmallFont, ForeColor = AppTheme.Muted, TextAlign = ContentAlignment.MiddleCenter });
        Panel divider = new() { Location = new Point(34, 106), Size = new Size(440, 2), BackColor = AppTheme.Accent };
        paper.Controls.Add(divider);
        AddReceiptField(paper, "RECEIPT NUMBER", payment.PaymentId.ToString(), 130);
        AddReceiptField(paper, "BOOKING NUMBER", booking.BookingId.ToString(), 180);
        AddReceiptField(paper, "CLIENT", client.Name, 230);
        AddReceiptField(paper, "PAYMENT DATE", payment.PaymentDate.ToString("D"), 280);
        AddReceiptField(paper, "METHOD", payment.Method, 330);
        AddReceiptField(paper, "BOOKING TOTAL", booking.TotalAmount.ToString("C"), 380);
        AddReceiptField(paper, "BALANCE REMAINING", booking.GetRemainingAmount().ToString("C"), 430);
        paper.Controls.Add(new Label { Text = "AMOUNT RECEIVED", Location = new Point(32, 486), Size = new Size(230, 28), Font = AppTheme.HeadingFont, ForeColor = AppTheme.Primary });
        paper.Controls.Add(new Label { Text = payment.Amount.ToString("C"), Location = new Point(260, 480), Size = new Size(214, 36), Font = AppTheme.TitleFont, ForeColor = AppTheme.Accent, TextAlign = ContentAlignment.MiddleRight });
        Controls.Add(paper);
        Button print = UIHelper.Button("Print receipt", 230, 585, 160); print.Click += (s, e) => { using PrintDialog dialog = new() { Document = document }; document.PrintPage += PrintPage; if (dialog.ShowDialog(this) == DialogResult.OK) document.Print(); document.PrintPage -= PrintPage; }; Controls.Add(print);
    }

    private static void AddReceiptField(Control parent, string label, string value, int y)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(34, y), Size = new Size(200, 18), Font = AppTheme.SmallFont, ForeColor = AppTheme.Muted });
        parent.Controls.Add(new Label { Text = value, Location = new Point(34, y + 18), Size = new Size(440, 25), Font = AppTheme.BodyFont, ForeColor = AppTheme.Text });
    }

    private void PrintPage(object sender, PrintPageEventArgs e)
    {
        if (e.MarginBounds.Width <= 0 || e.MarginBounds.Height <= 0) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using Brush navy = new SolidBrush(AppTheme.Primary);
        using Brush gold = new SolidBrush(AppTheme.Accent);
        using Brush text = new SolidBrush(AppTheme.Text);
        using Pen divider = new(AppTheme.Accent, 2);
        e.Graphics.DrawString("GREEN VALLEY PROPERTY MANAGEMENT", AppTheme.HeadingFont, navy, 50, 45);
        e.Graphics.DrawString("PAYMENT RECEIPT", AppTheme.TitleFont, navy, 50, 80);
        e.Graphics.DrawLine(divider, 50, 120, e.MarginBounds.Right, 120);
        e.Graphics.DrawString($"Receipt number: {payment.PaymentId}\nBooking number: {booking.BookingId}\nClient: {client.Name}\nPayment date: {payment.PaymentDate:D}\nMethod: {payment.Method}", AppTheme.ReceiptFont, text, new RectangleF(50, 145, e.MarginBounds.Width, 190));
        e.Graphics.DrawLine(divider, 50, 350, e.MarginBounds.Right, 350);
        e.Graphics.DrawString($"Booking total: {booking.TotalAmount:C}\nRemaining balance: {booking.GetRemainingAmount():C}", AppTheme.ReceiptFont, text, new RectangleF(50, 370, e.MarginBounds.Width, 80));
        e.Graphics.DrawString("AMOUNT RECEIVED", AppTheme.HeadingFont, navy, 50, 485);
        e.Graphics.DrawString(payment.Amount.ToString("C"), AppTheme.TitleFont, gold, 50, 520);
    }
}

namespace RealEstateApp.BL;

public class Installment
{
    public int InstallmentId { get; set; }
    public int BookingId { get; set; }
    public int InstallmentNo { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public Installment(int id, int bookingId, int number, DateTime dueDate, decimal amount, decimal paid = 0) { InstallmentId = id; BookingId = bookingId; InstallmentNo = number; DueDate = dueDate; Amount = amount; PaidAmount = paid; RefreshStatus(); }
    public void RefreshStatus() { Status = PaidAmount >= Amount ? "Paid" : DueDate.Date < DateTime.Today ? "Overdue" : "Pending"; }
}

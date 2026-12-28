namespace RealEstateApp.BL;

public class Payment
{
    public int PaymentId { get; set; }
    public int BookingId { get; set; }
    public int? InstallmentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string Method { get; set; }
    public Payment(int id, int bookingId, int? installmentId, decimal amount, DateTime date, string method) { PaymentId = id; BookingId = bookingId; InstallmentId = installmentId; Amount = amount; PaymentDate = date; Method = method; }
}

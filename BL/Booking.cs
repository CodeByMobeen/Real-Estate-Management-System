namespace RealEstateApp.BL;

public class Booking
{
    public int BookingId { get; set; }
    public int PropertyId { get; set; }
    public int ClientId { get; set; }
    public int AgentId { get; set; }
    public DateTime BookingDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DownPayment { get; set; }
    public int NumberOfInstallments { get; set; }
    public string Status { get; set; } = "Active";
    public List<Installment> Installments { get; } = new();
    public List<Payment> Payments { get; } = new();
    public Booking(int id, int propertyId, int clientId, int agentId, DateTime date, decimal total, decimal down, int count) { BookingId = id; PropertyId = propertyId; ClientId = clientId; AgentId = agentId; BookingDate = date; TotalAmount = total; DownPayment = down; NumberOfInstallments = count; }
    public void GenerateInstallments()
    {
        if (NumberOfInstallments <= 0) throw new InvalidOperationException("Installment count must be greater than zero.");
        decimal balance = TotalAmount - DownPayment;
        decimal each = decimal.Round(balance / NumberOfInstallments, 2);
        for (int i = 1; i <= NumberOfInstallments; i++)
        {
            decimal amount = i == NumberOfInstallments ? balance - each * (NumberOfInstallments - 1) : each;
            Installments.Add(new Installment(0, BookingId, i, BookingDate.AddMonths(i), amount));
        }
    }
    public void AddPayment(Payment payment)
    {
        if (payment.Amount <= 0 || payment.Amount > GetRemainingAmount()) throw new InvalidOperationException("Payment must be positive and cannot exceed the remaining balance.");
        if (payment.InstallmentId.HasValue && !Installments.Any(x => x.InstallmentId == payment.InstallmentId.Value)) throw new InvalidOperationException("Installment was not found.");
        Payments.Add(payment);
        decimal remaining = payment.Amount;
        if (payment.InstallmentId.HasValue)
        {
            Installment target = Installments.First(x => x.InstallmentId == payment.InstallmentId.Value);
            decimal applied = Math.Min(remaining, target.Amount - target.PaidAmount); target.PaidAmount += applied; remaining -= applied;
        }
        foreach (Installment item in Installments.Where(x => x.Status != "Paid" && x.InstallmentId != payment.InstallmentId).OrderBy(x => x.InstallmentNo))
        {
            decimal applied = Math.Min(remaining, item.Amount - item.PaidAmount); item.PaidAmount += applied; remaining -= applied; if (remaining <= 0) break;
        }
        foreach (Installment item in Installments) item.RefreshStatus();
    }
    public decimal GetPaidAmount() => Payments.Sum(x => x.Amount);
    public decimal GetRemainingAmount() => Math.Max(0, TotalAmount - GetPaidAmount());
}

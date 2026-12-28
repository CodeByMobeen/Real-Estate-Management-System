namespace RealEstateApp.BL;

public class Commission
{
    public int CommissionId { get; set; }
    public int BookingId { get; set; }
    public int AgentId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public Commission(int id, int bookingId, int agentId, decimal amount, DateTime date) { CommissionId = id; BookingId = bookingId; AgentId = agentId; Amount = amount; Date = date; }
}

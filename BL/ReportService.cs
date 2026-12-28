using RealEstateApp.DL;

namespace RealEstateApp.BL;

public class ReportService
{
    public List<(string Month, decimal Sales)> MonthlySales() => BookingDL.GetAll()
        .Where(booking => booking.Status == "Active")
        .GroupBy(booking => booking.BookingDate.ToString("yyyy-MM"))
        .OrderBy(group => group.Key)
        .Select(group => (group.Key, group.Sum(booking => booking.TotalAmount)))
        .ToList();

    public List<(string Month, decimal Revenue)> RevenueTrend() => PaymentDL.GetAll()
        .GroupBy(payment => payment.PaymentDate.ToString("yyyy-MM"))
        .OrderBy(group => group.Key)
        .Select(group => (group.Key, group.Sum(payment => payment.Amount)))
        .ToList();

    public List<Installment> PendingOverdueInstallments()
    {
        List<Installment> rows = BookingDL.GetAll()
            .Where(booking => booking.Status == "Active")
            .SelectMany(booking => booking.Installments)
            .Where(installment => installment.Status != "Paid")
            .ToList();
        foreach (Installment item in rows) item.RefreshStatus();
        return rows;
    }

    public List<(string Agent, int Bookings, decimal Sales, decimal Commission)> AgentPerformance()
    {
        List<Booking> bookings = BookingDL.GetAll().Where(booking => booking.Status == "Active").ToList();
        List<Commission> commissions = CommissionDL.GetAll();
        return AgentDL.GetAll()
            .Select(agent =>
            {
                List<Booking> agentBookings = bookings.Where(booking => booking.AgentId == agent.Id).ToList();
                decimal commission = commissions.Where(item => item.AgentId == agent.Id).Sum(item => item.Amount);
                return (agent.Name, agentBookings.Count, agentBookings.Sum(booking => booking.TotalAmount), commission);
            })
            .ToList();
    }
}

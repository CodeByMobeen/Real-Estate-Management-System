using RealEstateApp.DL;

namespace RealEstateApp.BL;

public class BookingService
{
    public Booking Create(int propertyId, int clientId, int agentId, decimal total, decimal downPayment, int installmentCount)
    {
        Property property = PropertyDL.GetById(propertyId) ?? throw new InvalidOperationException("Property was not found.");
        if (property.Status != "Available") throw new InvalidOperationException("This property is not Available. It cannot be booked again.");
        if (ClientDL.GetById(clientId) == null || AgentDL.GetById(agentId) == null) throw new InvalidOperationException("Select a valid client and agent.");
        if (total <= 0 || downPayment < 0 || downPayment > total || installmentCount <= 0) throw new InvalidOperationException("Enter a positive total, a down payment no greater than the total, and at least one installment.");

        Booking booking = new(0, propertyId, clientId, agentId, DateTime.Today, total, downPayment, installmentCount);
        booking.GenerateInstallments();
        BookingDL.Add(booking);
        return BookingDL.GetById(booking.BookingId);
    }

    public void Cancel(int bookingId)
    {
        Booking booking = BookingDL.GetById(bookingId) ?? throw new InvalidOperationException("Booking was not found.");
        if (booking.Status != "Active") throw new InvalidOperationException("Only an active booking can be cancelled.");
        BookingDL.CancelBooking(bookingId);
    }

    public void RecordPayment(int bookingId, decimal amount, string method, DateTime date, int? installmentId)
    {
        Booking booking = BookingDL.GetById(bookingId) ?? throw new InvalidOperationException("Booking was not found.");
        if (booking.Status != "Active") throw new InvalidOperationException("Payments can only be recorded for an active booking.");
        Payment payment = new(0, bookingId, installmentId, amount, date, method);
        booking.AddPayment(payment);
        PaymentDL.Add(payment);
    }
}

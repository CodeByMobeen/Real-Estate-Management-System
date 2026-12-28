using System.Data;
using Microsoft.Data.SqlClient;
using RealEstateApp.BL;

namespace RealEstateApp.DL;

public static class BookingDL
{
    private const string SelectColumns = "SELECT [bookingId], [propertyId], [clientId], [agentId], [bookingDate], [totalAmount], [downPayment], [numberOfInstallments], [status] FROM [dbo].[Bookings]";

    public static List<Booking> GetAll() => LoadBookings(null, null);

    public static Booking GetById(int id) => LoadBookings(id, null).FirstOrDefault();

    public static List<Booking> Search(string q) => LoadBookings(null, q);

    public static void Add(Booking x)
    {
        if (x.Installments.Count == 0) x.GenerateInstallments();
        DbHelper.ExecuteTransaction((connection, transaction) =>
        {
            const string propertyQuery = "SELECT [status] FROM [dbo].[Properties] WITH (UPDLOCK, HOLDLOCK) WHERE [propertyId] = @propertyId;";
            using (SqlCommand propertyCommand = new(propertyQuery, connection, transaction))
            {
                DbHelper.AddParameter(propertyCommand, "@propertyId", x.PropertyId);
                object currentPropertyStatus = propertyCommand.ExecuteScalar();
                if (currentPropertyStatus == null || currentPropertyStatus == DBNull.Value)
                    throw new InvalidOperationException("Property was not found.");
                if (!string.Equals(Convert.ToString(currentPropertyStatus), "Available", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("This property is not Available. It cannot be booked again.");
            }

            const string agentQuery = "SELECT [commissionRate] FROM [dbo].[Agents] WHERE [agentId] = @agentId;";
            decimal commissionRate;
            using (SqlCommand agentCommand = new(agentQuery, connection, transaction))
            {
                DbHelper.AddParameter(agentCommand, "@agentId", x.AgentId);
                object result = agentCommand.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                    throw new InvalidOperationException("Select a valid agent.");
                commissionRate = Convert.ToDecimal(result);
            }

            const string bookingQuery = "INSERT INTO [dbo].[Bookings] ([propertyId], [clientId], [agentId], [bookingDate], [totalAmount], [downPayment], [numberOfInstallments], [status]) OUTPUT INSERTED.[bookingId] VALUES (@propertyId, @clientId, @agentId, @bookingDate, @totalAmount, @downPayment, @numberOfInstallments, @status);";
            using (SqlCommand bookingCommand = new(bookingQuery, connection, transaction))
            {
                AddBookingParameters(bookingCommand, x);
                DbHelper.AddParameter(bookingCommand, "@status", "Active");
                x.BookingId = Convert.ToInt32(bookingCommand.ExecuteScalar());
            }

            foreach (Installment installment in x.Installments.OrderBy(item => item.InstallmentNo))
            {
                installment.BookingId = x.BookingId;
                installment.RefreshStatus();
                const string installmentQuery = "INSERT INTO [dbo].[Installments] ([bookingId], [installmentNo], [dueDate], [amount], [paidAmount], [status]) OUTPUT INSERTED.[installmentId] VALUES (@bookingId, @installmentNo, @dueDate, @amount, @paidAmount, @status);";
                using SqlCommand installmentCommand = new(installmentQuery, connection, transaction);
                AddInstallmentParameters(installmentCommand, installment);
                installment.InstallmentId = Convert.ToInt32(installmentCommand.ExecuteScalar());
            }

            x.Payments.Clear();
            if (x.DownPayment > 0)
            {
                Payment downPayment = new(0, x.BookingId, null, x.DownPayment, x.BookingDate, "Bank");
                const string paymentQuery = "INSERT INTO [dbo].[Payments] ([bookingId], [installmentId], [amount], [paymentDate], [method]) OUTPUT INSERTED.[paymentId] VALUES (@bookingId, NULL, @amount, @paymentDate, @method);";
                using SqlCommand paymentCommand = new(paymentQuery, connection, transaction);
                DbHelper.AddParameter(paymentCommand, "@bookingId", x.BookingId);
                DbHelper.AddParameter(paymentCommand, "@amount", downPayment.Amount);
                DbHelper.AddParameter(paymentCommand, "@paymentDate", downPayment.PaymentDate);
                DbHelper.AddParameter(paymentCommand, "@method", downPayment.Method);
                downPayment.PaymentId = Convert.ToInt32(paymentCommand.ExecuteScalar());
                x.Payments.Add(downPayment);
            }

            string propertyStatus = x.DownPayment >= x.TotalAmount ? "Sold" : "Booked";
            const string updateProperty = "UPDATE [dbo].[Properties] SET [status] = @status WHERE [propertyId] = @propertyId AND [status] = 'Available';";
            using (SqlCommand propertyUpdate = new(updateProperty, connection, transaction))
            {
                DbHelper.AddParameter(propertyUpdate, "@status", propertyStatus);
                DbHelper.AddParameter(propertyUpdate, "@propertyId", x.PropertyId);
                if (propertyUpdate.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("This property is not Available. It cannot be booked again.");
            }

            const string commissionQuery = "INSERT INTO [dbo].[Commissions] ([bookingId], [agentId], [amount], [commissionDate]) VALUES (@bookingId, @agentId, @amount, @commissionDate);";
            using (SqlCommand commissionCommand = new(commissionQuery, connection, transaction))
            {
                DbHelper.AddParameter(commissionCommand, "@bookingId", x.BookingId);
                DbHelper.AddParameter(commissionCommand, "@agentId", x.AgentId);
                DbHelper.AddParameter(commissionCommand, "@amount", x.TotalAmount * commissionRate / 100m);
                DbHelper.AddParameter(commissionCommand, "@commissionDate", x.BookingDate);
                commissionCommand.ExecuteNonQuery();
            }
            return true;
        });
    }

    public static void Update(Booking x) => DbHelper.Execute(connection =>
    {
        const string query = "UPDATE [dbo].[Bookings] SET [propertyId] = @propertyId, [clientId] = @clientId, [agentId] = @agentId, [bookingDate] = @bookingDate, [totalAmount] = @totalAmount, [downPayment] = @downPayment, [numberOfInstallments] = @numberOfInstallments, [status] = @status WHERE [bookingId] = @bookingId;";
        using SqlCommand command = new(query, connection);
        AddBookingParameters(command, x);
        DbHelper.AddParameter(command, "@status", x.Status);
        DbHelper.AddParameter(command, "@bookingId", x.BookingId);
        command.ExecuteNonQuery();
    });

    public static void CancelBooking(int bookingId) => DbHelper.ExecuteTransaction((connection, transaction) =>
    {
        const string selectQuery = "SELECT [propertyId], [status] FROM [dbo].[Bookings] WITH (UPDLOCK, HOLDLOCK) WHERE [bookingId] = @bookingId;";
        int propertyId;
        string status;
        using (SqlCommand selectCommand = new(selectQuery, connection, transaction))
        {
            DbHelper.AddParameter(selectCommand, "@bookingId", bookingId);
            using SqlDataReader reader = selectCommand.ExecuteReader();
            if (!reader.Read()) throw new InvalidOperationException("Booking was not found.");
            propertyId = reader.GetInt32(reader.GetOrdinal("propertyId"));
            status = reader.GetString(reader.GetOrdinal("status"));
        }
        if (!string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Only an active booking can be cancelled.");

        const string cancelQuery = "UPDATE [dbo].[Bookings] SET [status] = 'Cancelled' WHERE [bookingId] = @bookingId;";
        using (SqlCommand cancelCommand = new(cancelQuery, connection, transaction))
        {
            DbHelper.AddParameter(cancelCommand, "@bookingId", bookingId);
            cancelCommand.ExecuteNonQuery();
        }
        const string propertyQuery = "UPDATE [dbo].[Properties] SET [status] = 'Available' WHERE [propertyId] = @propertyId;";
        using (SqlCommand propertyCommand = new(propertyQuery, connection, transaction))
        {
            DbHelper.AddParameter(propertyCommand, "@propertyId", propertyId);
            propertyCommand.ExecuteNonQuery();
        }
        return true;
    });

    public static void Delete(int id) => DbHelper.Execute(connection =>
    {
        const string query = "DELETE FROM [dbo].[Bookings] WHERE [bookingId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        command.ExecuteNonQuery();
    });

    private static List<Booking> LoadBookings(int? id, string search)
    {
        const string query = "SELECT [bookingId], [propertyId], [clientId], [agentId], [bookingDate], [totalAmount], [downPayment], [numberOfInstallments], [status] FROM [dbo].[Bookings] WHERE (@id IS NULL OR [bookingId] = @id) AND (@search IS NULL OR CONVERT(varchar(20), [bookingId]) LIKE @search OR [status] LIKE @search);";
        List<Booking> bookings = DbHelper.Execute(connection =>
        {
            using SqlCommand command = new(query, connection);
            command.Parameters.Add("@id", SqlDbType.Int).Value = id.HasValue ? id.Value : DBNull.Value;
            command.Parameters.Add("@search", SqlDbType.NVarChar, 100).Value = search == null ? DBNull.Value : $"%{search}%";
            using SqlDataReader reader = command.ExecuteReader();
            List<Booking> items = new();
            while (reader.Read()) items.Add(ReadBooking(reader));
            return items;
        });
        return AttachRelatedData(bookings);
    }

    private static List<Booking> AttachRelatedData(List<Booking> bookings)
    {
        List<Installment> installments = InstallmentDL.GetAll();
        List<Payment> payments = PaymentDL.GetAll();
        foreach (Booking booking in bookings)
        {
            booking.Installments.AddRange(installments.Where(item => item.BookingId == booking.BookingId).OrderBy(item => item.InstallmentNo));
            booking.Payments.AddRange(payments.Where(item => item.BookingId == booking.BookingId).OrderBy(item => item.PaymentDate).ThenBy(item => item.PaymentId));
        }
        return bookings;
    }

    private static Booking ReadBooking(SqlDataReader reader) => new(
        reader.GetInt32(reader.GetOrdinal("bookingId")),
        reader.GetInt32(reader.GetOrdinal("propertyId")),
        reader.GetInt32(reader.GetOrdinal("clientId")),
        reader.GetInt32(reader.GetOrdinal("agentId")),
        reader.GetDateTime(reader.GetOrdinal("bookingDate")),
        reader.GetDecimal(reader.GetOrdinal("totalAmount")),
        reader.GetDecimal(reader.GetOrdinal("downPayment")),
        reader.GetInt32(reader.GetOrdinal("numberOfInstallments")))
    {
        Status = reader.GetString(reader.GetOrdinal("status"))
    };

    private static void AddBookingParameters(SqlCommand command, Booking x)
    {
        DbHelper.AddParameter(command, "@propertyId", x.PropertyId);
        DbHelper.AddParameter(command, "@clientId", x.ClientId);
        DbHelper.AddParameter(command, "@agentId", x.AgentId);
        DbHelper.AddParameter(command, "@bookingDate", x.BookingDate);
        DbHelper.AddParameter(command, "@totalAmount", x.TotalAmount);
        DbHelper.AddParameter(command, "@downPayment", x.DownPayment);
        DbHelper.AddParameter(command, "@numberOfInstallments", x.NumberOfInstallments);
    }

    private static void AddInstallmentParameters(SqlCommand command, Installment x)
    {
        DbHelper.AddParameter(command, "@bookingId", x.BookingId);
        DbHelper.AddParameter(command, "@installmentNo", x.InstallmentNo);
        DbHelper.AddParameter(command, "@dueDate", x.DueDate);
        DbHelper.AddParameter(command, "@amount", x.Amount);
        DbHelper.AddParameter(command, "@paidAmount", x.PaidAmount);
        DbHelper.AddParameter(command, "@status", x.Status);
    }
}

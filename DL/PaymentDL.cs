using Microsoft.Data.SqlClient;
using RealEstateApp.BL;

namespace RealEstateApp.DL;

public static class PaymentDL
{
    public static List<Payment> GetAll() => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [paymentId], [bookingId], [installmentId], [amount], [paymentDate], [method] FROM [dbo].[Payments];";
        using SqlCommand command = new(query, connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<Payment> items = new();
        while (reader.Read()) items.Add(ReadPayment(reader));
        return items;
    });

    public static Payment GetById(int id) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [paymentId], [bookingId], [installmentId], [amount], [paymentDate], [method] FROM [dbo].[Payments] WHERE [paymentId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ReadPayment(reader) : null;
    });

    public static List<Payment> Search(string q) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [paymentId], [bookingId], [installmentId], [amount], [paymentDate], [method] FROM [dbo].[Payments] WHERE CONVERT(varchar(20), [paymentId]) LIKE @search OR [method] LIKE @search;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@search", $"%{q ?? string.Empty}%");
        using SqlDataReader reader = command.ExecuteReader();
        List<Payment> items = new();
        while (reader.Read()) items.Add(ReadPayment(reader));
        return items;
    });

    public static void Add(Payment x) => DbHelper.ExecuteTransaction((connection, transaction) =>
    {
        (decimal totalAmount, decimal downPayment, DateTime bookingDate, int propertyId, string status) = ReadBookingState(connection, transaction, x.BookingId);
        if (!string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Payments can only be recorded for an active booking.");
        if (x.Amount <= 0)
            throw new InvalidOperationException("Payment must be positive and cannot exceed the remaining balance.");

        decimal previousPaid = GetTotalPaid(connection, transaction, x.BookingId);
        if (x.Amount > totalAmount - previousPaid)
            throw new InvalidOperationException("Payment must be positive and cannot exceed the remaining balance.");

        List<Installment> installments = LoadInstallments(connection, transaction, x.BookingId, true);
        if (x.InstallmentId.HasValue && !installments.Any(item => item.InstallmentId == x.InstallmentId.Value))
            throw new InvalidOperationException("Installment was not found.");

        const string query = "INSERT INTO [dbo].[Payments] ([bookingId], [installmentId], [amount], [paymentDate], [method]) OUTPUT INSERTED.[paymentId] VALUES (@bookingId, @installmentId, @amount, @paymentDate, @method);";
        using (SqlCommand command = new(query, connection, transaction))
        {
            AddParameters(command, x);
            x.PaymentId = Convert.ToInt32(command.ExecuteScalar());
        }

        RebuildInstallmentPaidAmounts(connection, transaction, x.BookingId, downPayment, bookingDate, totalAmount, propertyId, status);
        if (previousPaid + x.Amount >= totalAmount)
        {
            const string updateProperty = "UPDATE [dbo].[Properties] SET [status] = 'Sold' WHERE [propertyId] = @propertyId;";
            using SqlCommand command = new(updateProperty, connection, transaction);
            DbHelper.AddParameter(command, "@propertyId", propertyId);
            command.ExecuteNonQuery();
        }
        return true;
    });

    public static void Update(Payment x) => DbHelper.ExecuteTransaction((connection, transaction) =>
    {
        int previousBookingId;
        const string selectQuery = "SELECT [bookingId] FROM [dbo].[Payments] WITH (UPDLOCK, HOLDLOCK) WHERE [paymentId] = @id;";
        using (SqlCommand selectCommand = new(selectQuery, connection, transaction))
        {
            DbHelper.AddParameter(selectCommand, "@id", x.PaymentId);
            object value = selectCommand.ExecuteScalar();
            if (value == null || value == DBNull.Value) return true;
            previousBookingId = Convert.ToInt32(value);
        }

        var bookingInfo = ReadBookingState(connection, transaction, x.BookingId);
        decimal totalAmount = bookingInfo.TotalAmount;
        string bookingStatus = bookingInfo.Status;
        if (!string.Equals(bookingStatus, "Active", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Payments can only be recorded for an active booking.");
        if (x.Amount <= 0 || x.Amount > totalAmount - GetTotalPaidExcept(connection, transaction, x.BookingId, x.PaymentId))
            throw new InvalidOperationException("Payment must be positive and cannot exceed the remaining balance.");
        if (x.InstallmentId.HasValue &&
            !LoadInstallments(connection, transaction, x.BookingId, true).Any(item => item.InstallmentId == x.InstallmentId.Value))
            throw new InvalidOperationException("Installment was not found.");

        const string updateQuery = "UPDATE [dbo].[Payments] SET [bookingId] = @bookingId, [installmentId] = @installmentId, [amount] = @amount, [paymentDate] = @paymentDate, [method] = @method WHERE [paymentId] = @paymentId;";
        using (SqlCommand updateCommand = new(updateQuery, connection, transaction))
        {
            AddParameters(updateCommand, x);
            DbHelper.AddParameter(updateCommand, "@paymentId", x.PaymentId);
            updateCommand.ExecuteNonQuery();
        }

        RebuildBookingInstallments(connection, transaction, previousBookingId);
        if (x.BookingId != previousBookingId) RebuildBookingInstallments(connection, transaction, x.BookingId);
        return true;
    });

    public static void Delete(int id) => DbHelper.ExecuteTransaction((connection, transaction) =>
    {
        int bookingId;
        const string selectQuery = "SELECT [bookingId] FROM [dbo].[Payments] WITH (UPDLOCK, HOLDLOCK) WHERE [paymentId] = @id;";
        using (SqlCommand selectCommand = new(selectQuery, connection, transaction))
        {
            DbHelper.AddParameter(selectCommand, "@id", id);
            object value = selectCommand.ExecuteScalar();
            if (value == null || value == DBNull.Value) return true;
            bookingId = Convert.ToInt32(value);
        }
        const string deleteQuery = "DELETE FROM [dbo].[Payments] WHERE [paymentId] = @id;";
        using (SqlCommand deleteCommand = new(deleteQuery, connection, transaction))
        {
            DbHelper.AddParameter(deleteCommand, "@id", id);
            deleteCommand.ExecuteNonQuery();
        }
        RebuildBookingInstallments(connection, transaction, bookingId);
        return true;
    });

    private static void RebuildBookingInstallments(SqlConnection connection, SqlTransaction transaction, int bookingId)
    {
        (decimal totalAmount, decimal downPayment, DateTime bookingDate, int propertyId, string status) = ReadBookingState(connection, transaction, bookingId);
        RebuildInstallmentPaidAmounts(connection, transaction, bookingId, downPayment, bookingDate, totalAmount, propertyId, status);
    }

    private static void RebuildInstallmentPaidAmounts(
        SqlConnection connection,
        SqlTransaction transaction,
        int bookingId,
        decimal downPayment,
        DateTime bookingDate,
        decimal totalAmount,
        int propertyId,
        string bookingStatus)
    {
        List<Installment> installments = LoadInstallments(connection, transaction, bookingId, true);
        foreach (Installment installment in installments) installment.PaidAmount = 0;

        const string paymentQuery = "SELECT [paymentId], [bookingId], [installmentId], [amount], [paymentDate], [method] FROM [dbo].[Payments] WHERE [bookingId] = @bookingId ORDER BY [paymentDate], [paymentId];";
        List<Payment> payments;
        using (SqlCommand command = new(paymentQuery, connection, transaction))
        {
            DbHelper.AddParameter(command, "@bookingId", bookingId);
            using SqlDataReader reader = command.ExecuteReader();
            payments = new List<Payment>();
            while (reader.Read()) payments.Add(ReadPayment(reader));
        }

        bool skippedDownPayment = false;
        foreach (Payment payment in payments)
        {
            if (!skippedDownPayment &&
                !payment.InstallmentId.HasValue &&
                payment.Amount == downPayment &&
                payment.PaymentDate.Date == bookingDate.Date)
            {
                skippedDownPayment = true;
                continue;
            }
            ApplyToInstallments(installments, payment);
        }

        foreach (Installment installment in installments)
        {
            installment.RefreshStatus();
            const string updateQuery = "UPDATE [dbo].[Installments] SET [paidAmount] = @paidAmount, [status] = @status WHERE [installmentId] = @id;";
            using SqlCommand command = new(updateQuery, connection, transaction);
            DbHelper.AddParameter(command, "@paidAmount", installment.PaidAmount);
            DbHelper.AddParameter(command, "@status", installment.Status);
            DbHelper.AddParameter(command, "@id", installment.InstallmentId);
            command.ExecuteNonQuery();
        }

        decimal paidAmount = GetTotalPaid(connection, transaction, bookingId);
        string propertyStatus = paidAmount >= totalAmount ? "Sold" : "Booked";
        if (string.Equals(bookingStatus, "Active", StringComparison.OrdinalIgnoreCase))
        {
            const string propertyQuery = "UPDATE [dbo].[Properties] SET [status] = @status WHERE [propertyId] = @propertyId;";
            using SqlCommand command = new(propertyQuery, connection, transaction);
            DbHelper.AddParameter(command, "@status", propertyStatus);
            DbHelper.AddParameter(command, "@propertyId", propertyId);
            command.ExecuteNonQuery();
        }
    }

    private static void ApplyToInstallments(List<Installment> installments, Payment payment)
    {
        decimal remaining = payment.Amount;
        if (payment.InstallmentId.HasValue)
        {
            Installment target = installments.FirstOrDefault(item => item.InstallmentId == payment.InstallmentId.Value);
            if (target == null) throw new InvalidOperationException("Installment was not found.");
            ApplyAmount(target, ref remaining);
        }

        foreach (Installment installment in installments.OrderBy(item => item.InstallmentNo))
        {
            if (remaining <= 0) break;
            if (payment.InstallmentId == installment.InstallmentId || installment.PaidAmount >= installment.Amount) continue;
            ApplyAmount(installment, ref remaining);
        }

        if (remaining > 0)
            throw new InvalidOperationException("Payment amount exceeds the unpaid installment amounts.");
    }

    private static void ApplyAmount(Installment installment, ref decimal remaining)
    {
        decimal available = installment.Amount - installment.PaidAmount;
        if (available <= 0) return;
        decimal applied = Math.Min(remaining, available);
        installment.PaidAmount += applied;
        remaining -= applied;
    }

    private static List<Installment> LoadInstallments(SqlConnection connection, SqlTransaction transaction, int bookingId, bool lockRows)
    {
        string query = lockRows
            ? "SELECT [installmentId], [bookingId], [installmentNo], [dueDate], [amount], [paidAmount], [status] FROM [dbo].[Installments] WITH (UPDLOCK, HOLDLOCK) WHERE [bookingId] = @bookingId ORDER BY [installmentNo];"
            : "SELECT [installmentId], [bookingId], [installmentNo], [dueDate], [amount], [paidAmount], [status] FROM [dbo].[Installments] WHERE [bookingId] = @bookingId ORDER BY [installmentNo];";
        using SqlCommand command = new(query, connection, transaction);
        DbHelper.AddParameter(command, "@bookingId", bookingId);
        using SqlDataReader reader = command.ExecuteReader();
        List<Installment> items = new();
        while (reader.Read())
        {
            Installment installment = new(
                reader.GetInt32(reader.GetOrdinal("installmentId")),
                reader.GetInt32(reader.GetOrdinal("bookingId")),
                reader.GetInt32(reader.GetOrdinal("installmentNo")),
                reader.GetDateTime(reader.GetOrdinal("dueDate")),
                reader.GetDecimal(reader.GetOrdinal("amount")),
                reader.GetDecimal(reader.GetOrdinal("paidAmount")));
            items.Add(installment);
        }
        return items;
    }

    private static (decimal TotalAmount, decimal DownPayment, DateTime BookingDate, int PropertyId, string Status) ReadBookingState(
        SqlConnection connection,
        SqlTransaction transaction,
        int bookingId)
    {
        const string query = "SELECT [totalAmount], [downPayment], [bookingDate], [propertyId], [status] FROM [dbo].[Bookings] WITH (UPDLOCK, HOLDLOCK) WHERE [bookingId] = @bookingId;";
        using SqlCommand command = new(query, connection, transaction);
        DbHelper.AddParameter(command, "@bookingId", bookingId);
        using SqlDataReader reader = command.ExecuteReader();
        if (!reader.Read()) throw new InvalidOperationException("Booking was not found.");
        return (
            reader.GetDecimal(reader.GetOrdinal("totalAmount")),
            reader.GetDecimal(reader.GetOrdinal("downPayment")),
            reader.GetDateTime(reader.GetOrdinal("bookingDate")),
            reader.GetInt32(reader.GetOrdinal("propertyId")),
            reader.GetString(reader.GetOrdinal("status")));
    }

    private static decimal GetTotalPaid(SqlConnection connection, SqlTransaction transaction, int bookingId)
    {
        const string query = "SELECT COALESCE(SUM([amount]), 0) FROM [dbo].[Payments] WITH (UPDLOCK, HOLDLOCK) WHERE [bookingId] = @bookingId;";
        using SqlCommand command = new(query, connection, transaction);
        DbHelper.AddParameter(command, "@bookingId", bookingId);
        return Convert.ToDecimal(command.ExecuteScalar());
    }

    private static decimal GetTotalPaidExcept(SqlConnection connection, SqlTransaction transaction, int bookingId, int paymentId)
    {
        const string query = "SELECT COALESCE(SUM([amount]), 0) FROM [dbo].[Payments] WITH (UPDLOCK, HOLDLOCK) WHERE [bookingId] = @bookingId AND [paymentId] <> @paymentId;";
        using SqlCommand command = new(query, connection, transaction);
        DbHelper.AddParameter(command, "@bookingId", bookingId);
        DbHelper.AddParameter(command, "@paymentId", paymentId);
        return Convert.ToDecimal(command.ExecuteScalar());
    }

    private static Payment ReadPayment(SqlDataReader reader)
    {
        int installmentOrdinal = reader.GetOrdinal("installmentId");
        return new Payment(
            reader.GetInt32(reader.GetOrdinal("paymentId")),
            reader.GetInt32(reader.GetOrdinal("bookingId")),
            reader.IsDBNull(installmentOrdinal) ? null : reader.GetInt32(installmentOrdinal),
            reader.GetDecimal(reader.GetOrdinal("amount")),
            reader.GetDateTime(reader.GetOrdinal("paymentDate")),
            reader.GetString(reader.GetOrdinal("method")));
    }

    private static void AddParameters(SqlCommand command, Payment x)
    {
        DbHelper.AddParameter(command, "@bookingId", x.BookingId);
        DbHelper.AddParameter(command, "@installmentId", x.InstallmentId.HasValue ? (object)x.InstallmentId.Value : DBNull.Value);
        DbHelper.AddParameter(command, "@amount", x.Amount);
        DbHelper.AddParameter(command, "@paymentDate", x.PaymentDate);
        DbHelper.AddParameter(command, "@method", x.Method);
    }
}

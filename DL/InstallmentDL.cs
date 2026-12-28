using Microsoft.Data.SqlClient;
using RealEstateApp.BL;

namespace RealEstateApp.DL;

public static class InstallmentDL
{
    private const string SelectColumns = "SELECT [installmentId], [bookingId], [installmentNo], [dueDate], [amount], [paidAmount], CASE WHEN [paidAmount] >= [amount] THEN 'Paid' WHEN CAST([dueDate] AS date) < CAST(GETDATE() AS date) THEN 'Overdue' ELSE 'Pending' END AS [status] FROM [dbo].[Installments]";

    public static List<Installment> GetAll() => LoadInstallments(null);

    public static List<Installment> GetByBookingId(int bookingId) => LoadInstallments(bookingId);

    public static Installment GetById(int id) => DbHelper.Execute(connection =>
    {
        const string query = SelectColumns + " WHERE [installmentId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ReadInstallment(reader) : null;
    });

    public static List<Installment> Search(string q) => DbHelper.Execute(connection =>
    {
        const string query = SelectColumns + " WHERE CONVERT(varchar(20), [bookingId]) LIKE @search OR CONVERT(varchar(20), [installmentNo]) LIKE @search OR CASE WHEN [paidAmount] >= [amount] THEN 'Paid' WHEN CAST([dueDate] AS date) < CAST(GETDATE() AS date) THEN 'Overdue' ELSE 'Pending' END LIKE @search;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@search", $"%{q ?? string.Empty}%");
        using SqlDataReader reader = command.ExecuteReader();
        List<Installment> items = new();
        while (reader.Read()) items.Add(ReadInstallment(reader));
        return items;
    });

    public static void Add(Installment x) => DbHelper.Execute(connection =>
    {
        x.RefreshStatus();
        const string query = "INSERT INTO [dbo].[Installments] ([bookingId], [installmentNo], [dueDate], [amount], [paidAmount], [status]) OUTPUT INSERTED.[installmentId] VALUES (@bookingId, @installmentNo, @dueDate, @amount, @paidAmount, @status);";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        x.InstallmentId = Convert.ToInt32(command.ExecuteScalar());
    });

    public static void Update(Installment x) => DbHelper.Execute(connection =>
    {
        x.RefreshStatus();
        const string query = "UPDATE [dbo].[Installments] SET [bookingId] = @bookingId, [installmentNo] = @installmentNo, [dueDate] = @dueDate, [amount] = @amount, [paidAmount] = @paidAmount, [status] = @status WHERE [installmentId] = @id;";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        DbHelper.AddParameter(command, "@id", x.InstallmentId);
        command.ExecuteNonQuery();
    });

    public static void Delete(int id) => DbHelper.Execute(connection =>
    {
        const string query = "DELETE FROM [dbo].[Installments] WHERE [installmentId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        command.ExecuteNonQuery();
    });

    private static List<Installment> LoadInstallments(int? bookingId) => DbHelper.Execute(connection =>
    {
        string query = bookingId.HasValue ? SelectColumns + " WHERE [bookingId] = @bookingId;" : SelectColumns + ";";
        using SqlCommand command = new(query, connection);
        if (bookingId.HasValue) DbHelper.AddParameter(command, "@bookingId", bookingId.Value);
        using SqlDataReader reader = command.ExecuteReader();
        List<Installment> items = new();
        while (reader.Read()) items.Add(ReadInstallment(reader));
        return items;
    });

    private static Installment ReadInstallment(SqlDataReader reader)
    {
        Installment installment = new(
            reader.GetInt32(reader.GetOrdinal("installmentId")),
            reader.GetInt32(reader.GetOrdinal("bookingId")),
            reader.GetInt32(reader.GetOrdinal("installmentNo")),
            reader.GetDateTime(reader.GetOrdinal("dueDate")),
            reader.GetDecimal(reader.GetOrdinal("amount")),
            reader.GetDecimal(reader.GetOrdinal("paidAmount")));
        installment.Status = reader.GetString(reader.GetOrdinal("status"));
        return installment;
    }

    private static void AddParameters(SqlCommand command, Installment x)
    {
        DbHelper.AddParameter(command, "@bookingId", x.BookingId);
        DbHelper.AddParameter(command, "@installmentNo", x.InstallmentNo);
        DbHelper.AddParameter(command, "@dueDate", x.DueDate);
        DbHelper.AddParameter(command, "@amount", x.Amount);
        DbHelper.AddParameter(command, "@paidAmount", x.PaidAmount);
        DbHelper.AddParameter(command, "@status", x.Status);
    }
}

using Microsoft.Data.SqlClient;
using RealEstateApp.BL;

namespace RealEstateApp.DL;

public static class CommissionDL
{
    public static List<Commission> GetAll() => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [commissionId], [bookingId], [agentId], [amount], [commissionDate] FROM [dbo].[Commissions];";
        using SqlCommand command = new(query, connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<Commission> items = new();
        while (reader.Read()) items.Add(ReadCommission(reader));
        return items;
    });

    public static Commission GetById(int id) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [commissionId], [bookingId], [agentId], [amount], [commissionDate] FROM [dbo].[Commissions] WHERE [commissionId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? ReadCommission(reader) : null;
    });

    public static List<Commission> Search(string q) => DbHelper.Execute(connection =>
    {
        const string query = "SELECT [commissionId], [bookingId], [agentId], [amount], [commissionDate] FROM [dbo].[Commissions] WHERE CONVERT(varchar(20), [bookingId]) LIKE @search OR CONVERT(varchar(20), [agentId]) LIKE @search;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@search", $"%{q ?? string.Empty}%");
        using SqlDataReader reader = command.ExecuteReader();
        List<Commission> items = new();
        while (reader.Read()) items.Add(ReadCommission(reader));
        return items;
    });

    public static void Add(Commission x) => DbHelper.Execute(connection =>
    {
        const string query = "INSERT INTO [dbo].[Commissions] ([bookingId], [agentId], [amount], [commissionDate]) OUTPUT INSERTED.[commissionId] VALUES (@bookingId, @agentId, @amount, @commissionDate);";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        x.CommissionId = Convert.ToInt32(command.ExecuteScalar());
    });

    public static void Update(Commission x) => DbHelper.Execute(connection =>
    {
        const string query = "UPDATE [dbo].[Commissions] SET [bookingId] = @bookingId, [agentId] = @agentId, [amount] = @amount, [commissionDate] = @commissionDate WHERE [commissionId] = @id;";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        DbHelper.AddParameter(command, "@id", x.CommissionId);
        command.ExecuteNonQuery();
    });

    public static void Delete(int id) => DbHelper.Execute(connection =>
    {
        const string query = "DELETE FROM [dbo].[Commissions] WHERE [commissionId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        command.ExecuteNonQuery();
    });

    private static Commission ReadCommission(SqlDataReader reader) => new(
        reader.GetInt32(reader.GetOrdinal("commissionId")),
        reader.GetInt32(reader.GetOrdinal("bookingId")),
        reader.GetInt32(reader.GetOrdinal("agentId")),
        reader.GetDecimal(reader.GetOrdinal("amount")),
        reader.GetDateTime(reader.GetOrdinal("commissionDate")));

    private static void AddParameters(SqlCommand command, Commission x)
    {
        DbHelper.AddParameter(command, "@bookingId", x.BookingId);
        DbHelper.AddParameter(command, "@agentId", x.AgentId);
        DbHelper.AddParameter(command, "@amount", x.Amount);
        DbHelper.AddParameter(command, "@commissionDate", x.Date);
    }
}

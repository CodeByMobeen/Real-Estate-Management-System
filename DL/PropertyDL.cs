using Microsoft.Data.SqlClient;
using RealEstateApp.BL;

namespace RealEstateApp.DL;

public static class PropertyDL
{
    private const string SelectColumns = "SELECT [propertyId], [projectId], [propertyType], [address], [city], [areaSize], [price], [status], [bedrooms], [floors], [plotNumber], [plotCategory], [unitType], [floorNumber] FROM [dbo].[Properties]";

    public static List<Property> GetAll() => LoadProperties(null);

    public static Property GetById(int id) => LoadProperties(id).FirstOrDefault();

    public static List<Property> Search(string q) => DbHelper.Execute(connection =>
    {
        const string query = SelectColumns + " WHERE [address] LIKE @search OR [city] LIKE @search OR [propertyType] LIKE @search;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@search", $"%{q ?? string.Empty}%");
        using SqlDataReader reader = command.ExecuteReader();
        List<Property> properties = new();
        while (reader.Read()) properties.Add(ReadProperty(reader));
        return properties;
    });

    public static void Add(Property x) => DbHelper.Execute(connection =>
    {
        const string query = "INSERT INTO [dbo].[Properties] ([projectId], [propertyType], [address], [city], [areaSize], [price], [status], [bedrooms], [floors], [plotNumber], [plotCategory], [unitType], [floorNumber]) OUTPUT INSERTED.[propertyId] VALUES (@projectId, @propertyType, @address, @city, @areaSize, @price, @status, @bedrooms, @floors, @plotNumber, @plotCategory, @unitType, @floorNumber);";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        x.PropertyId = Convert.ToInt32(command.ExecuteScalar());
    });

    public static void Update(Property x) => DbHelper.Execute(connection =>
    {
        const string query = "UPDATE [dbo].[Properties] SET [projectId] = @projectId, [propertyType] = @propertyType, [address] = @address, [city] = @city, [areaSize] = @areaSize, [price] = @price, [status] = @status, [bedrooms] = @bedrooms, [floors] = @floors, [plotNumber] = @plotNumber, [plotCategory] = @plotCategory, [unitType] = @unitType, [floorNumber] = @floorNumber WHERE [propertyId] = @id;";
        using SqlCommand command = new(query, connection);
        AddParameters(command, x);
        DbHelper.AddParameter(command, "@id", x.PropertyId);
        command.ExecuteNonQuery();
    });

    public static void Delete(int id) => DbHelper.Execute(connection =>
    {
        const string query = "DELETE FROM [dbo].[Properties] WHERE [propertyId] = @id;";
        using SqlCommand command = new(query, connection);
        DbHelper.AddParameter(command, "@id", id);
        command.ExecuteNonQuery();
    });

    private static List<Property> LoadProperties(int? id)
    {
        const string query = SelectColumns + " WHERE (@id IS NULL OR [propertyId] = @id);";
        return DbHelper.Execute(connection =>
        {
            using SqlCommand command = new(query, connection);
            command.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = id.HasValue ? id.Value : DBNull.Value;
            using SqlDataReader reader = command.ExecuteReader();
            List<Property> properties = new();
            while (reader.Read()) properties.Add(ReadProperty(reader));
            return properties;
        });
    }

    private static Property ReadProperty(SqlDataReader reader)
    {
        int id = reader.GetInt32(reader.GetOrdinal("propertyId"));
        int projectId = reader.GetInt32(reader.GetOrdinal("projectId"));
        string type = reader.GetString(reader.GetOrdinal("propertyType"));
        string address = reader.GetString(reader.GetOrdinal("address"));
        string city = reader.GetString(reader.GetOrdinal("city"));
        decimal area = reader.GetDecimal(reader.GetOrdinal("areaSize"));
        decimal price = reader.GetDecimal(reader.GetOrdinal("price"));
        string status = reader.GetString(reader.GetOrdinal("status"));
        return type switch
        {
            "House" => new House(id, projectId, address, city, area, price, status,
                ReadInt(reader, "bedrooms"), ReadInt(reader, "floors")),
            "Plot" => new Plot(id, projectId, address, city, area, price, status,
                ReadString(reader, "plotNumber"), ReadString(reader, "plotCategory")),
            "Commercial" => new Commercial(id, projectId, address, city, area, price, status,
                ReadString(reader, "unitType"), ReadInt(reader, "floorNumber")),
            _ => throw new InvalidDataException($"Unsupported property type '{type}' in the database.")
        };
    }

    private static int ReadInt(SqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? 0 : reader.GetInt32(ordinal);
    }

    private static string ReadString(SqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }

    private static void AddParameters(SqlCommand command, Property x)
    {
        DbHelper.AddParameter(command, "@projectId", x.ProjectId);
        DbHelper.AddParameter(command, "@propertyType", x.GetTypeName());
        DbHelper.AddParameter(command, "@address", x.Address);
        DbHelper.AddParameter(command, "@city", x.City);
        DbHelper.AddParameter(command, "@areaSize", x.AreaSize);
        DbHelper.AddParameter(command, "@price", x.Price);
        DbHelper.AddParameter(command, "@status", x.Status);
        DbHelper.AddParameter(command, "@bedrooms", x is House house ? (object)house.Bedrooms : DBNull.Value);
        DbHelper.AddParameter(command, "@floors", x is House houseWithFloors ? (object)houseWithFloors.Floors : DBNull.Value);
        DbHelper.AddParameter(command, "@plotNumber", x is Plot plot ? plot.PlotNumber : null);
        DbHelper.AddParameter(command, "@plotCategory", x is Plot plotWithCategory ? plotWithCategory.Category : null);
        DbHelper.AddParameter(command, "@unitType", x is Commercial commercial ? commercial.UnitType : null);
        DbHelper.AddParameter(command, "@floorNumber", x is Commercial commercialFloor ? (object)commercialFloor.FloorNumber : DBNull.Value);
    }
}

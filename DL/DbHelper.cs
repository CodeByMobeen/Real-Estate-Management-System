using System.Diagnostics;
using System.Data;
using Microsoft.Data.SqlClient;

namespace RealEstateApp.DL;

public static class DbHelper
{
    private const string ConnectionStringEnvironmentVariable = "REALESTATE_SQL_CONNECTION_STRING";
    private const string DefaultConnectionString = "Data Source=np:\\\\.\\pipe\\sql\\query;Initial Catalog=RealEstateDB;Integrated Security=True;TrustServerCertificate=True;";

    public static SqlConnection GetConnection()
    {
        string connectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable);
        return new SqlConnection(string.IsNullOrWhiteSpace(connectionString) ? DefaultConnectionString : connectionString);
    }

    public static void AddParameter(SqlCommand command, string name, object value)
    {
        command.Parameters.AddWithValue(name, value ?? DBNull.Value);
    }

    public static T Execute<T>(Func<SqlConnection, T> operation)
    {
        try
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            return operation(connection);
        }
        catch (SqlException exception)
        {
            throw CreateFriendlyException(exception);
        }
    }

    public static void Execute(Action<SqlConnection> operation)
    {
        Execute(connection =>
        {
            operation(connection);
            return true;
        });
    }

    public static T ExecuteTransaction<T>(Func<SqlConnection, SqlTransaction, T> operation)
    {
        try
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
            try
            {
                T result = operation(connection, transaction);
                transaction.Commit();
                return result;
            }
            catch (SqlException exception)
            {
                Rollback(transaction);
                throw CreateFriendlyException(exception);
            }
            catch
            {
                Rollback(transaction);
                throw;
            }
        }
        catch (SqlException exception)
        {
            throw CreateFriendlyException(exception);
        }
    }

    public static bool TestConnection(out string errorMessage)
    {
        try
        {
            using SqlConnection connection = GetConnection();
            connection.Open();
            errorMessage = string.Empty;
            return true;
        }
        catch (SqlException exception)
        {
            Trace.TraceError("SQL Server connection test failed: {0}", exception);
            errorMessage = exception.Message;
            return false;
        }
    }

    private static DatabaseOperationException CreateFriendlyException(SqlException exception)
    {
        string message = exception.Number == 547
            ? "This record is used by other records and cannot be deleted."
            : "The database operation could not be completed. Check the entered information and try again.";
        return new DatabaseOperationException(message, exception);
    }

    private static void Rollback(SqlTransaction transaction)
    {
        try
        {
            transaction.Rollback();
        }
        catch (SqlException exception)
        {
            Trace.TraceError("SQL transaction rollback failed: {0}", exception);
        }
        catch (InvalidOperationException exception)
        {
            Trace.TraceError("SQL transaction rollback failed: {0}", exception);
        }
    }
}

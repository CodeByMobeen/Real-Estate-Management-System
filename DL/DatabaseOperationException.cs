namespace RealEstateApp.DL;

public sealed class DatabaseOperationException : InvalidOperationException
{
    public DatabaseOperationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

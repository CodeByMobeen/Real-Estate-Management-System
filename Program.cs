using System.Diagnostics;
using Microsoft.Data.SqlClient;
using RealEstateApp.DL;

namespace RealEstateApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += HandleUiThreadException;
        if (!DL.DbHelper.TestConnection(out string databaseError))
        {
            MessageBox.Show(
                $"Cannot connect to SQL Server.{Environment.NewLine}{Environment.NewLine}Details: {databaseError}{Environment.NewLine}{Environment.NewLine}See README.md for setup steps.",
                "Database connection error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }
        Application.Run(new UI.LoginForm());
    }

    private static void HandleUiThreadException(object sender, ThreadExceptionEventArgs e)
    {
        if (e.Exception is DatabaseOperationException databaseException)
        {
            MessageBox.Show(databaseException.Message, "Database operation failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (e.Exception is SqlException sqlException)
        {
            string message = sqlException.Number == 547
                ? "This record is used by other records and cannot be deleted."
                : "The database operation could not be completed. Check the entered information and try again.";
            Trace.TraceError("Unhandled SQL exception on the UI thread: {0}", sqlException);
            MessageBox.Show(message, "Database operation failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Trace.TraceError("Unhandled UI exception: {0}", e.Exception);
        MessageBox.Show("An unexpected error occurred. The application will close.", "Application error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        Application.Exit();
    }
}

using System.Text.Json;

namespace RealEstateApp.BL;

public sealed class EmailSettings
{
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; }
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string AppPassword { get; set; } = string.Empty;
    public bool DemoMode { get; set; }

    public static EmailSettings Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "email.settings.json");
        if (!File.Exists(path))
            throw new InvalidOperationException("Email settings are missing. Configure email.settings.json using email.settings.example.json.");

        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<EmailSettings>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? throw new InvalidOperationException("Email settings are empty. Configure email.settings.json.");
        }
        catch (JsonException)
        {
            throw new InvalidOperationException("Email settings are invalid. Configure email.settings.json using email.settings.example.json.");
        }
        catch (IOException)
        {
            throw new InvalidOperationException("Email settings could not be read. Check email.settings.json.");
        }
        catch (UnauthorizedAccessException)
        {
            throw new InvalidOperationException("Email settings could not be read. Check file permissions for email.settings.json.");
        }
    }

    public string GetEmailConfigurationError()
    {
        if (DemoMode) return null;

        if (string.IsNullOrWhiteSpace(SmtpHost)
            || SmtpPort < 1
            || SmtpPort > 65535
            || string.IsNullOrWhiteSpace(SenderEmail)
            || string.IsNullOrWhiteSpace(SenderName)
            || string.IsNullOrWhiteSpace(AppPassword)
            || SenderEmail.Equals("your-email@gmail.com", StringComparison.OrdinalIgnoreCase)
            || AppPassword.Equals("your-16-char-app-password", StringComparison.Ordinal))
        {
            return "Email settings still contain placeholder or incomplete values. Configure email.settings.json before signing in.";
        }

        return null;
    }
}

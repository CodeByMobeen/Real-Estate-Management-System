using System.Net;
using System.Net.Mail;

namespace RealEstateApp.BL;

public sealed record EmailSendResult(bool Success, string ErrorMessage);

public sealed class EmailService
{
    private readonly EmailSettings settings;

    public EmailService(EmailSettings settings)
    {
        this.settings = settings;
    }

    public async Task<EmailSendResult> SendOtpAsync(string toEmail, string userName, string code)
    {
        string configurationError = settings.GetEmailConfigurationError();
        if (configurationError != null) return new EmailSendResult(false, configurationError);

        try
        {
            using MailMessage message = new()
            {
                From = new MailAddress(settings.SenderEmail, settings.SenderName),
                Subject = "Your sign-in verification code",
                IsBodyHtml = true,
                Body = $"""
                    <!DOCTYPE html>
                    <html>
                    <body style="font-family:Segoe UI,Arial,sans-serif;color:#1f2937">
                      <h2>Real Estate Management System sign-in</h2>
                      <p>Hello {WebUtility.HtmlEncode(userName)},</p>
                      <p>Your verification code is:</p>
                      <p style="font-size:32px;font-weight:bold;letter-spacing:8px">{WebUtility.HtmlEncode(code)}</p>
                      <p>This code is valid for 5 minutes.</p>
                      <p>If you did not try to sign in, ignore this email.</p>
                    </body>
                    </html>
                    """
            };
            message.To.Add(new MailAddress(toEmail));

            using SmtpClient client = new(settings.SmtpHost, settings.SmtpPort)
            {
                EnableSsl = true,
                Timeout = 10000,
                Credentials = new NetworkCredential(settings.SenderEmail, settings.AppPassword)
            };
            await client.SendMailAsync(message).WaitAsync(TimeSpan.FromSeconds(10));
            return new EmailSendResult(true, string.Empty);
        }
        catch (Exception)
        {
            return new EmailSendResult(false, "Could not send the verification email. Check the SMTP settings and network connection.");
        }
    }
}

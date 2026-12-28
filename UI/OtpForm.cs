using RealEstateApp.BL;

namespace RealEstateApp.UI;

public class OtpForm : Form
{
    private readonly string userName;
    private readonly string email;
    private readonly OtpService service;
    private readonly EmailSettings settings;
    private readonly EmailService emailService;
    private readonly TextBox code;
    private readonly Label status;
    private readonly Label expiry;
    private readonly Button verify;
    private readonly Button resend;
    private readonly Button retry;
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 1000 };
    private bool sending;
    private bool codeDelivered;

    public OtpForm(string userName, string email, OtpService service, EmailSettings settings)
    {
        this.userName = userName;
        this.email = email;
        this.service = service;
        this.settings = settings;
        emailService = new EmailService(settings);

        UIHelper.StyleForm(this, "Verify your identity", 490, 450);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        Panel card = new() { Location = new Point(32, 20), Size = new Size(410, 390) };
        AppTheme.StyleCard(card);
        Controls.Add(card);

        card.Controls.Add(new Label
        {
            Text = "Verify your identity",
            Location = new Point(24, 22),
            Size = new Size(360, 38),
            Font = AppTheme.TitleFont,
            ForeColor = AppTheme.Primary,
            TextAlign = ContentAlignment.MiddleCenter
        });

        string destination = settings.DemoMode
            ? "Demo mode: the code will be shown on this device."
            : $"We sent a 6-digit code to {MaskEmail(email)}";
        card.Controls.Add(new Label
        {
            Text = destination,
            Location = new Point(24, 68),
            Size = new Size(360, 32),
            Font = AppTheme.BodyFont,
            ForeColor = AppTheme.Muted,
            TextAlign = ContentAlignment.MiddleCenter
        });

        code = UIHelper.TextBox(74, 118, 260);
        code.Height = 50;
        code.MaxLength = 6;
        code.TextAlign = HorizontalAlignment.Center;
        code.Font = new Font("Segoe UI Semibold", 22, FontStyle.Regular);
        code.KeyPress += RestrictToDigits;
        code.TextChanged += (sender, args) =>
        {
            string digits = new(code.Text.Where(character => character >= '0' && character <= '9').Take(6).ToArray());
            if (code.Text != digits)
            {
                int selectionStart = code.SelectionStart;
                code.Text = digits;
                code.SelectionStart = Math.Min(selectionStart, digits.Length);
            }
            verify.Enabled = codeDelivered && code.Text.Length == 6;
        };
        card.Controls.Add(code);

        expiry = new Label
        {
            Text = "Code expires in --:--",
            Location = new Point(24, 177),
            Size = new Size(360, 24),
            Font = AppTheme.SmallFont,
            ForeColor = AppTheme.Muted,
            TextAlign = ContentAlignment.MiddleCenter
        };
        card.Controls.Add(expiry);

        status = new Label
        {
            Location = new Point(24, 204),
            Size = new Size(360, 42),
            Font = AppTheme.SmallFont,
            ForeColor = AppTheme.Muted,
            TextAlign = ContentAlignment.MiddleCenter
        };
        card.Controls.Add(status);

        verify = UIHelper.Button("Verify", 24, 257, 165);
        verify.Enabled = false;
        verify.Click += Verify;
        card.Controls.Add(verify);

        resend = UIHelper.Button("Resend code", 204, 257, 180);
        resend.Enabled = false;
        resend.Click += async (sender, args) => await SendCodeAsync(true);
        card.Controls.Add(resend);

        retry = UIHelper.Button("Retry sending", 24, 303, 360);
        retry.Visible = false;
        retry.Click += async (sender, args) => await SendCodeAsync(false);
        card.Controls.Add(retry);

        LinkLabel back = new()
        {
            Text = "Cancel / Back to login",
            Location = new Point(24, 350),
            Size = new Size(360, 24),
            TextAlign = ContentAlignment.MiddleCenter,
            LinkColor = AppTheme.Primary,
            ActiveLinkColor = AppTheme.Accent,
            Font = AppTheme.SmallFont
        };
        back.LinkClicked += (sender, args) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        card.Controls.Add(back);

        AcceptButton = verify;
        timer.Tick += (sender, args) => UpdateCountdown();
        timer.Start();
        Shown += async (sender, args) =>
        {
            code.Focus();
            await SendCodeAsync(false);
        };
        FormClosed += (sender, args) => timer.Dispose();
    }

    private async Task SendCodeAsync(bool resendRequest)
    {
        if (sending) return;
        if (resendRequest && service.GetResendCooldownRemaining(userName) > TimeSpan.Zero) return;

        sending = true;
        codeDelivered = false;
        code.Clear();
        code.Enabled = false;
        verify.Enabled = false;
        resend.Enabled = false;
        retry.Visible = false;
        status.ForeColor = AppTheme.Muted;
        status.Text = "Sending code...";
        string generatedCode = service.Generate(userName);

        bool sent;
        string errorMessage = string.Empty;
        if (settings.DemoMode)
        {
            MessageBox.Show(this, $"Demo verification code: {generatedCode}", "OTP", MessageBoxButtons.OK, MessageBoxIcon.Information);
            sent = true;
        }
        else
        {
            EmailSendResult result = await emailService.SendOtpAsync(email, userName, generatedCode);
            sent = result.Success;
            errorMessage = result.ErrorMessage;
        }

        if (sent)
        {
            service.MarkSent(userName);
            codeDelivered = true;
            status.ForeColor = AppTheme.Success;
            status.Text = settings.DemoMode ? "Enter the code shown in the demo message." : "A verification code was sent.";
            code.Focus();
        }
        else
        {
            service.DiscardCode(userName);
            status.ForeColor = AppTheme.Danger;
            status.Text = errorMessage;
            retry.Visible = true;
        }

        sending = false;
        code.Enabled = true;
        UpdateCountdown();
    }

    private void Verify(object sender, EventArgs e)
    {
        OtpVerificationResult result = service.Verify(userName, code.Text.Trim());
        switch (result)
        {
            case OtpVerificationResult.Success:
                DialogResult = DialogResult.OK;
                Close();
                return;
            case OtpVerificationResult.Wrong:
                status.ForeColor = AppTheme.Danger;
                status.Text = "That code is incorrect. Try again.";
                break;
            case OtpVerificationResult.Expired:
                codeDelivered = false;
                status.ForeColor = AppTheme.Danger;
                status.Text = "The code has expired. Request a new one.";
                break;
            case OtpVerificationResult.TooManyAttempts:
                codeDelivered = false;
                status.ForeColor = AppTheme.Danger;
                status.Text = "Too many incorrect attempts. Request a new code.";
                break;
        }

        UpdateCountdown();
    }

    private void UpdateCountdown()
    {
        DateTimeOffset? expiresAt = service.GetExpiresAt(userName);
        if (expiresAt.HasValue)
        {
            TimeSpan remaining = expiresAt.Value - DateTimeOffset.UtcNow;
            if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
            expiry.Text = $"Code expires in {remaining.Minutes:00}:{remaining.Seconds:00}";
        }
        else
        {
            expiry.Text = "Code expires in --:--";
        }

        TimeSpan cooldown = service.GetResendCooldownRemaining(userName);
        int seconds = (int)Math.Ceiling(cooldown.TotalSeconds);
        resend.Text = seconds > 0 ? $"Resend code ({seconds:00})" : "Resend code";
        resend.Enabled = codeDelivered && !sending && seconds == 0;
        verify.Enabled = codeDelivered && code.Text.Length == 6 && !sending;
    }

    private static void RestrictToDigits(object sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9'))
            e.Handled = true;
    }

    private static string MaskEmail(string address)
    {
        if (string.IsNullOrWhiteSpace(address)) return "your registered email";
        int at = address.IndexOf('@');
        if (at <= 0) return "***";
        return $"{address[0]}***{address.Substring(at)}";
    }
}

using MaterialSkin;
using MaterialSkin.Controls;
using RealEstateApp.BL;

namespace RealEstateApp.UI;

public class OtpForm : MaterialForm
{
    private readonly string userName;
    private readonly string email;
    private readonly OtpService service;
    private readonly EmailSettings settings;
    private readonly EmailService emailService;
    private readonly MaterialTextBox code = new();
    private readonly MaterialLabel status = new();
    private readonly MaterialLabel expiry = new();
    private readonly MaterialButton verify = new();
    private readonly MaterialButton resend = new();
    private readonly MaterialButton retry = new();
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

        Text = "Verify your identity";
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(540, 500);
        MinimumSize = new Size(500, 460);
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ThemeSetup.Apply(this);

        Panel scroll = new() { Dock = DockStyle.Fill, AutoScroll = true };
        TableLayoutPanel center = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 3
        };
        center.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        center.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 440));
        center.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        center.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        center.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        center.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        MaterialCard card = new()
        {
            Width = 440,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(24),
            Margin = new Padding(0, 12, 0, 12)
        };

        string destination = settings.DemoMode
            ? "Demo mode: the code will be shown on this device."
            : $"We sent a 6-digit code to {MaskEmail(email)}";
        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 9,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 9; i++) layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        MaterialLabel heading = new()
        {
            Text = "Check your email",
            AutoSize = true,
            HighEmphasis = true,
            Margin = new Padding(0, 0, 0, 8)
        };
        MaterialLabel destinationLabel = new()
        {
            Text = destination,
            AutoSize = true,
            HighEmphasis = false,
            Margin = new Padding(0, 0, 0, 16)
        };
        code.Hint = "6-digit verification code";
        code.UseTallSize = true;
        code.Dock = DockStyle.Fill;
        code.Margin = new Padding(0, 0, 0, 12);
        code.MaxLength = 6;
        code.TextAlign = HorizontalAlignment.Center;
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
        expiry.Text = "Code expires in --:--";
        expiry.AutoSize = true;
        expiry.HighEmphasis = false;
        expiry.TextAlign = ContentAlignment.MiddleCenter;
        expiry.Dock = DockStyle.Fill;
        expiry.Margin = new Padding(0, 0, 0, 8);
        status.AutoSize = true;
        status.HighEmphasis = false;
        status.TextAlign = ContentAlignment.MiddleCenter;
        status.Dock = DockStyle.Fill;
        status.Margin = new Padding(0, 0, 0, 8);
        status.TextChanged += (sender, args) => status.Visible = !string.IsNullOrEmpty(status.Text);
        status.Visible = false;
        verify.Text = "Verify";
        verify.Type = MaterialButtonType.Contained;
        verify.UseAccentColor = true;
        verify.Dock = DockStyle.Fill;
        verify.Margin = new Padding(0, 4, 0, 8);
        verify.Enabled = false;
        verify.Click += Verify;
        resend.Text = "Resend code";
        resend.Type = MaterialButtonType.Outlined;
        resend.Dock = DockStyle.Fill;
        resend.Margin = new Padding(0, 4, 0, 8);
        resend.Enabled = false;
        resend.Click += async (sender, args) => await SendCodeAsync(true);
        retry.Text = "Retry sending";
        retry.Type = MaterialButtonType.Outlined;
        retry.Dock = DockStyle.Fill;
        retry.Visible = false;
        retry.Margin = new Padding(0, 4, 0, 8);
        retry.Click += async (sender, args) => await SendCodeAsync(false);
        MaterialButton back = new()
        {
            Text = "Cancel / Back to login",
            Type = MaterialButtonType.Text,
            Dock = DockStyle.Fill
        };
        back.Click += (sender, args) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(destinationLabel, 0, 1);
        layout.Controls.Add(code, 0, 2);
        layout.Controls.Add(expiry, 0, 3);
        layout.Controls.Add(status, 0, 4);
        layout.Controls.Add(verify, 0, 5);
        layout.Controls.Add(resend, 0, 6);
        layout.Controls.Add(retry, 0, 7);
        layout.Controls.Add(back, 0, 8);
        card.Controls.Add(layout);
        center.Controls.Add(card, 1, 1);
        scroll.Controls.Add(center);
        Controls.Add(scroll);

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

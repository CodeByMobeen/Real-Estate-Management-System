using MaterialSkin;
using MaterialSkin.Controls;
using RealEstateApp.BL;
using RealEstateApp.DL;

namespace RealEstateApp.UI;

public class LoginForm : MaterialForm
{
    private readonly MaterialTextBox username = new();
    private readonly MaterialTextBox password = new();
    private readonly MaterialLabel error = new();
    private readonly MaterialButton loginButton = new();
    private readonly OtpService otp = new();
    private bool passwordVisible;

    public LoginForm()
    {
        Text = "Real Estate Management System | Sign in";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        MinimumSize = new Size(900, 620);
        ClientSize = new Size(1100, 680);
        Sizable = true;
        ThemeSetup.Apply(this);

        TableLayoutPanel split = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));

        Panel brand = BuildBrandPanel();
        Panel right = new() { Dock = DockStyle.Fill, AutoScroll = true };
        TableLayoutPanel center = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 3,
            AutoScroll = false
        };
        center.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        center.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420));
        center.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        center.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        center.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        center.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        center.Controls.Add(BuildLoginCard(), 1, 1);
        right.Controls.Add(center);

        split.Controls.Add(brand, 0, 0);
        split.Controls.Add(right, 1, 0);
        Controls.Add(split);

        AcceptButton = loginButton;
    }

    private Panel BuildBrandPanel()
    {
        Panel panel = new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(30, 48, 73), Padding = new Padding(36) };
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        MaterialLabel brand = new()
        {
            Text = "REAL ESTATE MANAGEMENT",
            AutoSize = true,
            FontType = FontType.Subtitle1,
            ForeColor = Color.White,
            Margin = new Padding(0, 8, 0, 0)
        };
        MaterialLabel headline = new()
        {
            Text = "Manage every property,\nbooking and payment\nin one place.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.White,
            UseAccent = false
        };
        MaterialLabel subtitle = new()
        {
            Text = "A smarter way to manage every property.",
            AutoSize = true,
            ForeColor = Color.Gainsboro,
            Margin = new Padding(0, 0, 0, 12)
        };
        MaterialLabel benefits = new()
        {
            Text = "Secure sign-in with email OTP\nBookings, installments and receipts\nReports and agent commissions",
            AutoSize = true,
            ForeColor = Color.Gainsboro,
            Margin = new Padding(0, 0, 0, 8)
        };
        layout.Controls.Add(brand, 0, 0);
        layout.Controls.Add(headline, 0, 1);
        layout.Controls.Add(subtitle, 0, 2);
        layout.Controls.Add(benefits, 0, 3);
        panel.Controls.Add(layout);
        return panel;
    }

    private MaterialCard BuildLoginCard()
    {
        MaterialCard card = new()
        {
            Width = 420,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(24),
            Margin = new Padding(0, 12, 0, 12)
        };

        TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 9,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < 9; i++)
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        MaterialLabel eyebrow = new() { Text = "WELCOME BACK", AutoSize = true, HighEmphasis = false, Margin = new Padding(0, 0, 0, 8) };
        MaterialLabel heading = new()
        {
            Text = "Sign in to your workspace",
            AutoSize = true,
            MaximumSize = new Size(350, 0),
            HighEmphasis = true,
            Margin = new Padding(0, 0, 0, 8)
        };
        MaterialLabel subtitle = new()
        {
            Text = "Enter your account details to continue.",
            AutoSize = true,
            HighEmphasis = false,
            Margin = new Padding(0, 0, 0, 16)
        };
        MaterialLabel usernameLabel = new() { Text = "Username", AutoSize = true, HighEmphasis = true, Margin = new Padding(0, 0, 0, 4) };
        username.Hint = "Enter your username";
        username.Dock = DockStyle.Fill;
        username.UseTallSize = true;
        username.Margin = new Padding(0, 0, 0, 12);
        username.TextChanged += (sender, args) => ClearError();

        MaterialLabel passwordLabel = new() { Text = "Password", AutoSize = true, HighEmphasis = true, Margin = new Padding(0, 0, 0, 4) };
        password.Hint = "Enter your password";
        password.UseTallSize = true;
        password.UseSystemPasswordChar = true;
        password.Dock = DockStyle.Fill;
        password.Margin = Padding.Empty;
        password.TextChanged += (sender, args) => ClearError();

        TableLayoutPanel passwordRow = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, AutoSize = true, Margin = new Padding(0, 0, 0, 12) };
        passwordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        passwordRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        MaterialButton toggle = new()
        {
            Text = "Show",
            Type = MaterialButtonType.Text,
            AutoSize = true,
            Margin = new Padding(8, 0, 0, 0)
        };
        toggle.Click += (sender, args) =>
        {
            passwordVisible = !passwordVisible;
            password.UseSystemPasswordChar = !passwordVisible;
            toggle.Text = passwordVisible ? "Hide" : "Show";
        };
        passwordRow.Controls.Add(password, 0, 0);
        passwordRow.Controls.Add(toggle, 1, 0);

        error.Text = string.Empty;
        error.Visible = false;
        error.AutoSize = true;
        error.ForeColor = Color.Firebrick;
        error.Margin = new Padding(0, 0, 0, 8);

        loginButton.Text = "Sign in";
        loginButton.Type = MaterialButtonType.Contained;
        loginButton.UseAccentColor = true;
        loginButton.Dock = DockStyle.Fill;
        loginButton.Margin = new Padding(0, 4, 0, 12);
        loginButton.Click += Login;

        MaterialLabel demo = new() { Text = "Demo account: admin / 123", AutoSize = true, HighEmphasis = false, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 8) };
        MaterialLabel footer = new() { Text = "Real Estate Management Team", AutoSize = true, HighEmphasis = false, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill };

        layout.Controls.Add(eyebrow, 0, 0);
        layout.Controls.Add(heading, 0, 1);
        layout.Controls.Add(subtitle, 0, 2);
        layout.Controls.Add(usernameLabel, 0, 3);
        layout.Controls.Add(username, 0, 4);
        layout.Controls.Add(passwordLabel, 0, 5);
        layout.Controls.Add(passwordRow, 0, 6);
        layout.Controls.Add(error, 0, 7);
        layout.Controls.Add(loginButton, 0, 8);
        layout.Controls.Add(demo, 0, 9);
        layout.Controls.Add(footer, 0, 10);
        layout.RowCount = 11;
        for (int i = 9; i < 11; i++)
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        card.Controls.Add(layout);
        return card;
    }

    private void ClearError()
    {
        error.Text = string.Empty;
        error.Visible = false;
    }

    private void Login(object sender, EventArgs e)
    {
        error.Text = "";
        error.Visible = false;
        if (string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(password.Text))
        {
            error.Text = "Enter both username and password.";
            error.Visible = true;
            return;
        }
        User user = UserDL.Authenticate(username.Text.Trim(), password.Text);
        if (user == null)
        {
            error.Text = "Username or password is incorrect.";
            error.Visible = true;
            return;
        }
        if (AppConfig.OtpEnabled)
        {
            EmailSettings settings;
            try
            {
                settings = EmailSettings.Load();
            }
            catch (InvalidOperationException exception)
            {
                error.Text = exception.Message;
                error.Visible = true;
                return;
            }

            if (!settings.DemoMode && string.IsNullOrWhiteSpace(user.Email))
            {
                error.Text = "No email is registered for this user.";
                error.Visible = true;
                return;
            }

            using OtpForm otpForm = new(user.UserName, user.Email, otp, settings);
            if (otpForm.ShowDialog(this) != DialogResult.OK) return;
        }
        Hide();
        using MainForm main = new(user);
        main.ShowDialog(this);
        Show(); password.Clear(); username.Focus();
    }
}

using RealEstateApp.BL;
using RealEstateApp.DL;

namespace RealEstateApp.UI;

public class LoginForm : Form
{
    private readonly TextBox username;
    private readonly TextBox password;
    private readonly Label error;
    private readonly OtpService otp = new();
    private bool passwordVisible;

    public LoginForm()
    {
        UIHelper.StyleForm(this, "Real Estate Management System | Sign in", 1040, 650);
        MinimumSize = MaximumSize = Size;
        MaximizeBox = false;
        MinimizeBox = false;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        BackColor = AppTheme.Surface;

        Panel right = new() { Dock = DockStyle.Fill, BackColor = AppTheme.Surface };
        Panel brand = new() { Dock = DockStyle.Left, Width = 480, BackColor = AppTheme.Primary };
        brand.Paint += DrawBrand;
        Controls.Add(right);
        Controls.Add(brand);

        Panel card = new() { Location = new Point(34, 70), Size = new Size(490, 500), BackColor = AppTheme.Surface };
        AppTheme.StyleCard(card);
        right.Controls.Add(card);

        card.Controls.Add(new Label { Text = "Welcome Back", Location = new Point(42, 30), Size = new Size(405, 40), Font = AppTheme.TitleFont, ForeColor = AppTheme.Primary });
        card.Controls.Add(new Label { Text = "Sign in to continue to your workspace", Location = new Point(43, 74), Size = new Size(405, 26), Font = AppTheme.BodyFont, ForeColor = AppTheme.Muted });
        card.Controls.Add(new Label { Text = "Username", Location = new Point(43, 125), Size = new Size(405, 20), Font = AppTheme.SmallFont, ForeColor = AppTheme.Muted });
        Label usernameIcon = new() { Text = "♙", Location = new Point(43, 150), Size = new Size(25, 42), ForeColor = AppTheme.Accent, Font = AppTheme.IconFont, TextAlign = ContentAlignment.MiddleCenter };
        card.Controls.Add(usernameIcon);
        username = UIHelper.TextBox(74, 150, 374);
        username.Height = 42;
        username.PlaceholderText = "Enter your username";
        card.Controls.Add(username);

        card.Controls.Add(new Label { Text = "Password", Location = new Point(43, 213), Size = new Size(405, 20), Font = AppTheme.SmallFont, ForeColor = AppTheme.Muted });
        Label passwordIcon = new() { Text = "◆", Location = new Point(43, 238), Size = new Size(25, 42), ForeColor = AppTheme.Accent, Font = AppTheme.IconFont, TextAlign = ContentAlignment.MiddleCenter };
        card.Controls.Add(passwordIcon);
        password = UIHelper.TextBox(74, 238, 286, true);
        password.Height = 42;
        password.PlaceholderText = "Enter your password";
        card.Controls.Add(password);
        Button toggle = UIHelper.Button("Show", 370, 242, 78);
        AppTheme.StyleButton(toggle, ButtonKind.Secondary);
        toggle.Click += (s, e) =>
        {
            passwordVisible = !passwordVisible;
            password.UseSystemPasswordChar = !passwordVisible;
            toggle.Text = passwordVisible ? "Hide" : "Show";
        };
        card.Controls.Add(toggle);

        error = new Label { ForeColor = AppTheme.Danger, Location = new Point(43, 291), Size = new Size(405, 28), Font = AppTheme.SmallFont };
        card.Controls.Add(error);
        Button login = UIHelper.Button("Sign in", 43, 333, 405);
        login.Height = 46;
        login.Font = AppTheme.HeadingFont;
        login.Click += Login;
        card.Controls.Add(login);
        card.Controls.Add(new Label { Text = "Demo account: admin / 123", ForeColor = AppTheme.Muted, Location = new Point(43, 395), Size = new Size(405, 24), TextAlign = ContentAlignment.MiddleCenter, Font = AppTheme.SmallFont });
        card.Controls.Add(new Label { Text = "REAL ESTATE MANAGEMENT TEAM", ForeColor = AppTheme.Muted, Location = new Point(43, 450), Size = new Size(405, 20), TextAlign = ContentAlignment.MiddleCenter, Font = AppTheme.SmallFont });
        AcceptButton = login;
        UIHelper.EnableDoubleBuffering(brand);
    }

    private void DrawBrand(object sender, PaintEventArgs e)
    {
        Control brand = sender as Control;
        if (brand == null || brand.Width < 200 || brand.Height < 442) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using Pen gold = new(AppTheme.Accent, 4);
        using Pen softGold = new(AppTheme.BrandAccentSoft, 2);
        using Brush goldBrush = new SolidBrush(AppTheme.Accent);
        int center = brand.Width / 2;
        int top = 88;
        Point[] roof = { new(center - 75, top + 64), new(center, top), new(center + 75, top + 64) };
        e.Graphics.DrawLines(gold, roof);
        e.Graphics.DrawRectangle(gold, center - 54, top + 64, 108, 90);
        e.Graphics.DrawRectangle(softGold, center - 35, top + 80, 23, 24);
        e.Graphics.DrawRectangle(softGold, center + 12, top + 80, 23, 24);
        e.Graphics.DrawRectangle(gold, center - 12, top + 111, 24, 43);
        e.Graphics.FillEllipse(goldBrush, center - 4, top + 128, 5, 5);
        e.Graphics.DrawLine(softGold, center - 90, top + 168, center + 90, top + 168);
        Font titleFont = AppTheme.BrandTitleFont;
        Font subtitleFont = AppTheme.BodyFont;
        using Brush whiteBrush = new SolidBrush(AppTheme.Surface);
        using Brush mutedBrush = new SolidBrush(AppTheme.BrandTextSoft);
        Rectangle titleRect = new(42, 300, brand.Width - 84, 80);
        Rectangle subtitleRect = new(38, 390, brand.Width - 76, 52);
        if (titleRect.Width <= 0 || titleRect.Height <= 0 || subtitleRect.Width <= 0 || subtitleRect.Height <= 0) return;
        using StringFormat titleFormat = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using StringFormat subtitleFormat = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        e.Graphics.DrawString("Real Estate\nManagement System", titleFont, whiteBrush, titleRect, titleFormat);
        e.Graphics.DrawString("A smarter way to manage every property.", subtitleFont, mutedBrush, subtitleRect, subtitleFormat);
    }

    private void Login(object sender, EventArgs e)
    {
        error.Text = "";
        if (string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(password.Text)) { error.Text = "Enter both username and password."; return; }
        User user = UserDL.Authenticate(username.Text.Trim(), password.Text);
        if (user == null) { error.Text = "Username or password is incorrect."; return; }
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
                return;
            }

            if (!settings.DemoMode && string.IsNullOrWhiteSpace(user.Email))
            {
                error.Text = "No email is registered for this user.";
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

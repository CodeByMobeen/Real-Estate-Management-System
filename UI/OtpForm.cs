using RealEstateApp.BL;

namespace RealEstateApp.UI;

public class OtpForm : Form
{
    private readonly string userName;
    private readonly OtpService service;
    private readonly TextBox code;
    private readonly Label message;
    public OtpForm(string userName, OtpService service)
    {
        this.userName = userName; this.service = service;
        UIHelper.StyleForm(this, "Verify sign in", 400, 250); MaximizeBox = false;
        Controls.Add(UIHelper.Label("6-digit verification code", 28, 35, 165)); code = UIHelper.TextBox(195, 35, 160); Controls.Add(code);
        message = new Label { Location = new Point(28, 78), Size = new Size(330, 28), ForeColor = AppTheme.Danger, Font = AppTheme.SmallFont }; Controls.Add(message);
        Button verify = UIHelper.Button("Verify", 28, 125, 150); verify.Click += Verify; Controls.Add(verify);
        Button resend = UIHelper.Button("Resend", 195, 125, 160); resend.Click += (s, e) => { string newCode = service.Generate(userName); MessageBox.Show($"Demo verification code: {newCode}", "OTP"); message.Text = "A new code was generated."; }; Controls.Add(resend);
    }
    private void Verify(object sender, EventArgs e)
    {
        if (service.Verify(userName, code.Text.Trim())) { DialogResult = DialogResult.OK; Close(); }
        else message.Text = "Code is invalid or expired. Request a new code.";
    }
}

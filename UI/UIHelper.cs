namespace RealEstateApp.UI;

public static class UIHelper
{
    public static Color Primary => AppTheme.Primary;
    public static Color Background => AppTheme.Page;
    public static void StyleForm(Form form, string title, int width = 1050, int height = 700)
    {
        form.Text = title; form.StartPosition = FormStartPosition.CenterScreen; form.Size = new Size(width, height); form.MinimumSize = new Size(Math.Min(800, width), Math.Min(550, height)); form.BackColor = AppTheme.Page; form.ForeColor = AppTheme.Text; form.Font = AppTheme.BodyFont; form.AutoScaleMode = AutoScaleMode.Dpi; EnableDoubleBuffering(form);
        if (form is MaterialSkin.Controls.MaterialForm materialForm) ThemeSetup.Apply(materialForm);
    }
    public static Label Label(string text, int x, int y, int width = 140) => new() { Text = text, Location = new Point(x, y), Size = new Size(width, 28), TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true, Font = AppTheme.SmallFont, ForeColor = AppTheme.Muted };
    public static TextBox TextBox(int x, int y, int width = 190, bool password = false)
    {
        TextBox box = new() { Location = new Point(x, y), Size = new Size(width, AppTheme.ControlHeight - 8), UseSystemPasswordChar = password };
        AppTheme.StyleTextBox(box); return box;
    }
    public static ComboBox ComboBox(int x, int y, int width, params string[] items)
    {
        ComboBox box = new() { Location = new Point(x, y), Size = new Size(width, AppTheme.ControlHeight), DropDownStyle = ComboBoxStyle.DropDownList };
        AppTheme.StyleComboBox(box);
        box.Items.AddRange(items); if (box.Items.Count > 0) box.SelectedIndex = 0; return box;
    }
    public static Button Button(string text, int x, int y, int width = 110)
    {
        Button button = new() { Text = text, Location = new Point(x, y), Size = new Size(width, AppTheme.ControlHeight) };
        ButtonKind kind = text.Contains("Delete", StringComparison.OrdinalIgnoreCase) || text.Contains("Cancel", StringComparison.OrdinalIgnoreCase) ? ButtonKind.Danger :
            text.Contains("Clear", StringComparison.OrdinalIgnoreCase) || text.Contains("History", StringComparison.OrdinalIgnoreCase) || text.Contains("Resend", StringComparison.OrdinalIgnoreCase) || text.Contains("Projects", StringComparison.OrdinalIgnoreCase) || text.Contains("Logout", StringComparison.OrdinalIgnoreCase) || text.Contains("Print", StringComparison.OrdinalIgnoreCase) ? ButtonKind.Secondary : ButtonKind.Primary;
        AppTheme.StyleButton(button, kind); return button;
    }
    public static DateTimePicker DatePicker(int x, int y, int width = 190) => new() { Location = new Point(x, y), Size = new Size(width, AppTheme.ControlHeight), Format = DateTimePickerFormat.Short, Font = AppTheme.BodyFont, CalendarForeColor = AppTheme.Text, CalendarMonthBackground = AppTheme.Surface };
    public static DataGridView Grid(int x = 20, int y = 180, int width = 990, int height = 440)
    {
        DataGridView grid = new() { Location = new Point(x, y), Size = new Size(width, height), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
        AppTheme.StyleGrid(grid); EnableDoubleBuffering(grid); return grid;
    }
    public static void AddLabeled(Control form, string label, Control control, int x, int y, int controlWidth = 190)
    {
        form.Controls.Add(Label(label, x, y, 120)); control.Location = new Point(x + 120, y); control.Size = new Size(controlWidth, 28); form.Controls.Add(control);
    }

    public static void EnableDoubleBuffering(Control control)
    {
        typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(control, true);
    }
}

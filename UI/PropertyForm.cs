using RealEstateApp.BL;
using RealEstateApp.DL;
using MaterialSkin.Controls;

namespace RealEstateApp.UI;

public class PropertyForm : MaterialForm
{
    private readonly User user;
    private readonly ComboBox type, status, typeFilter, statusFilter;
    private readonly TextBox cityFilter;
    private readonly TextBox address, city, area, price, extra1, extra2, search, minPrice, maxPrice;
    private readonly ComboBox project;
    private readonly Label extraLabel1, extraLabel2;
    private readonly DataGridView grid;
    private int selectedId;
    public PropertyForm(User user)
    {
        this.user = user; UIHelper.StyleForm(this, "Properties", 1180, 760);
        type = UIHelper.ComboBox(130, 20, 175, "House", "Plot", "Commercial"); type.SelectedIndexChanged += (s, e) => ConfigureExtraFields(); AddField("Type", type, 10, 20);
        project = UIHelper.ComboBox(460, 20, 175, ProjectDL.GetAll().Select(x => x.Name).ToArray()); AddField("Project", project, 340, 20);
        address = UIHelper.TextBox(130, 78, 175); AddField("Address", address, 10, 78);
        city = UIHelper.TextBox(460, 78, 175); AddField("City", city, 340, 78);
        area = UIHelper.TextBox(790, 20, 145); AddField("Area (sqft)", area, 660, 20);
        price = UIHelper.TextBox(790, 78, 145); AddField("Price", price, 660, 78);
        status = UIHelper.ComboBox(1015, 78, 130, "Available", "Booked", "Sold"); status.Enabled = false; AddField("Status", status, 955, 78);
        Button projects = UIHelper.Button("Projects", 970, 18, 145); projects.Visible = user.Role == "Admin"; projects.Click += (s, e) => { using ProjectForm form = new(); form.ShowDialog(FindForm() ?? this); RefreshProjects(); }; Controls.Add(projects);
        extraLabel1 = UIHelper.Label("", 130, 118, 175); extraLabel1.Height = 16; extra1 = UIHelper.TextBox(130, 136, 175); Controls.Add(extraLabel1); Controls.Add(extra1);
        extraLabel2 = UIHelper.Label("", 460, 118, 175); extraLabel2.Height = 16; extra2 = UIHelper.TextBox(460, 136, 175); Controls.Add(extraLabel2); Controls.Add(extra2); ConfigureExtraFields();
        search = UIHelper.TextBox(20, 184, 125); search.TextChanged += (s, e) => RefreshGrid(); Controls.Add(new Label { Text = "Search", Location = new Point(20, 164), Size = new Size(125, 16), ForeColor = AppTheme.Muted, Font = AppTheme.SmallFont }); Controls.Add(search);
        typeFilter = UIHelper.ComboBox(155, 184, 115, "All types", "House", "Plot", "Commercial"); typeFilter.SelectedIndexChanged += (s, e) => RefreshGrid(); Controls.Add(typeFilter);
        cityFilter = UIHelper.TextBox(280, 184, 115); cityFilter.PlaceholderText = "City"; cityFilter.TextChanged += (s, e) => RefreshGrid(); Controls.Add(cityFilter);
        minPrice = UIHelper.TextBox(405, 184, 95); minPrice.PlaceholderText = "Min price"; minPrice.TextChanged += (s, e) => RefreshGrid(); Controls.Add(minPrice);
        maxPrice = UIHelper.TextBox(510, 184, 95); maxPrice.PlaceholderText = "Max price"; maxPrice.TextChanged += (s, e) => RefreshGrid(); Controls.Add(maxPrice);
        statusFilter = UIHelper.ComboBox(615, 184, 120, "All status", "Available", "Booked", "Sold"); statusFilter.SelectedIndexChanged += (s, e) => RefreshGrid(); Controls.Add(statusFilter);
        Controls.Add(UIHelper.Label("Type", 155, 164, 115)); Controls.Add(UIHelper.Label("City", 280, 164, 115)); Controls.Add(UIHelper.Label("Min price", 405, 164, 95)); Controls.Add(UIHelper.Label("Max price", 510, 164, 95)); Controls.Add(UIHelper.Label("Status", 615, 164, 120));
        Button add = UIHelper.Button("Add", 745, 180, 75); add.Click += (s, e) => Save(false); Controls.Add(add);
        Button update = UIHelper.Button("Update", 825, 180, 80); update.Click += (s, e) => Save(true); Controls.Add(update);
        Button delete = UIHelper.Button("Delete", 910, 180, 80); delete.Click += Delete; delete.Visible = user.Role == "Admin"; Controls.Add(delete);
        Button clear = UIHelper.Button("Clear", 995, 180, 75); clear.Click += (s, e) => Clear(); Controls.Add(clear);
        grid = UIHelper.Grid(20, 230, 1120, 470); grid.CellClick += SelectRow; Controls.Add(grid); RefreshGrid();
        if (user.Role == "Accountant") { add.Visible = update.Visible = false; }
    }
    private void AddField(string label, Control control, int x, int y) { Label caption = UIHelper.Label(label, control.Left, control.Top - 18, control.Width); caption.Height = 16; Controls.Add(caption); Controls.Add(control); }
    private void ConfigureExtraFields()
    {
        if (type.Text == "House") { extraLabel1.Text = "Bedrooms"; extraLabel2.Text = "Floors"; }
        else if (type.Text == "Plot") { extraLabel1.Text = "Plot number"; extraLabel2.Text = "Category"; }
        else { extraLabel1.Text = "Unit type"; extraLabel2.Text = "Floor number"; }
    }
    private void RefreshGrid()
    {
        IEnumerable<Property> rows = PropertyDL.GetAll();
        if (!string.IsNullOrWhiteSpace(search?.Text)) rows = rows.Where(x => x.Address.Contains(search.Text, StringComparison.OrdinalIgnoreCase) || x.City.Contains(search.Text, StringComparison.OrdinalIgnoreCase));
        if (typeFilter?.SelectedIndex > 0) rows = rows.Where(x => x.GetTypeName() == typeFilter.Text);
        if (!string.IsNullOrWhiteSpace(cityFilter?.Text)) rows = rows.Where(x => x.City.Contains(cityFilter.Text, StringComparison.OrdinalIgnoreCase));
        if (statusFilter?.SelectedIndex > 0) rows = rows.Where(x => x.Status == statusFilter.Text);
        if (decimal.TryParse(minPrice?.Text, out decimal min)) rows = rows.Where(x => x.Price >= min);
        if (decimal.TryParse(maxPrice?.Text, out decimal max)) rows = rows.Where(x => x.Price <= max);
        if (grid != null) { grid.DataSource = rows.Select(x => new { x.PropertyId, Type = x.GetTypeName(), x.Address, x.City, Area = x.AreaSize, x.Price, x.Status, RegistrationFee = x.CalculateRegistrationFee() }).ToList(); }
    }
    private void Save(bool update)
    {
        if (string.IsNullOrWhiteSpace(address.Text) || string.IsNullOrWhiteSpace(city.Text) || !decimal.TryParse(area.Text, out decimal size) || size <= 0 || !decimal.TryParse(price.Text, out decimal amount) || amount <= 0) { MessageBox.Show("Enter address, city, positive area and a positive price.", "Validation"); return; }
        try
        {
            int projectId = ProjectDL.GetAll().FirstOrDefault(x => x.Name == project.Text)?.ProjectId ?? 1;
            Property value;
            int id = update ? selectedId : 0;
            if (update && id == 0) { MessageBox.Show("Select a property to update."); return; }
            if (type.Text == "House")
            {
                if (!int.TryParse(extra1.Text, out int beds) || !int.TryParse(extra2.Text, out int floors) || beds < 0 || floors < 0) throw new InvalidOperationException("Enter valid bedroom and floor counts.");
                value = new House(id, projectId, address.Text.Trim(), city.Text.Trim(), size, amount, status.Text, beds, floors);
            }
            else if (type.Text == "Plot")
            {
                string category = string.IsNullOrWhiteSpace(extra2.Text) ? "Residential" : extra2.Text.Trim();
                if (category != "Residential" && category != "Commercial") throw new InvalidOperationException("Plot category must be Residential or Commercial.");
                if (string.IsNullOrWhiteSpace(extra1.Text)) throw new InvalidOperationException("Plot number is required.");
                value = new Plot(id, projectId, address.Text.Trim(), city.Text.Trim(), size, amount, status.Text, extra1.Text.Trim(), category);
            }
            else
            {
                if (!int.TryParse(extra2.Text, out int floor)) throw new InvalidOperationException("Enter a valid floor number.");
                string unit = string.IsNullOrWhiteSpace(extra1.Text) ? "Shop" : extra1.Text.Trim();
                if (unit != "Shop" && unit != "Office") throw new InvalidOperationException("Unit type must be Shop or Office.");
                value = new Commercial(id, projectId, address.Text.Trim(), city.Text.Trim(), size, amount, status.Text, unit, floor);
            }
            if (update) PropertyDL.Update(value); else PropertyDL.Add(value);
            selectedId = 0; RefreshGrid(); MessageBox.Show(update ? "Property updated." : "Property added.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Unable to save property", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    private void Delete(object sender, EventArgs e)
    {
        if (selectedId == 0) { MessageBox.Show("Select a property first."); return; }
        if (BookingDL.GetAll().Any(x => x.PropertyId == selectedId && x.Status == "Active")) { MessageBox.Show("An actively booked property cannot be deleted."); return; }
        if (MessageBox.Show("Delete selected property?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { PropertyDL.Delete(selectedId); Clear(); RefreshGrid(); }
    }
    private void SelectRow(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        selectedId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["PropertyId"].Value);
        Property x = PropertyDL.GetById(selectedId); if (x == null) return;
        type.SelectedItem = x.GetTypeName(); address.Text = x.Address; city.Text = x.City; area.Text = x.AreaSize.ToString(); price.Text = x.Price.ToString(); status.SelectedItem = x.Status; project.SelectedItem = ProjectDL.GetById(x.ProjectId)?.Name;
        if (x is House h) { extra1.Text = h.Bedrooms.ToString(); extra2.Text = h.Floors.ToString(); }
        if (x is Plot p) { extra1.Text = p.PlotNumber; extra2.Text = p.Category; }
        if (x is Commercial c) { extra1.Text = c.UnitType; extra2.Text = c.FloorNumber.ToString(); }
    }
    private void Clear() { selectedId = 0; address.Clear(); city.Clear(); area.Clear(); price.Clear(); extra1.Clear(); extra2.Clear(); status.SelectedIndex = 0; }
    private void RefreshProjects()
    {
        string current = project.Text;
        project.DataSource = ProjectDL.GetAll().Select(x => x.Name).ToList();
        if (project.Items.Contains(current)) project.SelectedItem = current;
    }
}

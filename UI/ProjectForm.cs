using RealEstateApp.BL;
using RealEstateApp.DL;
using MaterialSkin.Controls;

namespace RealEstateApp.UI;

public class ProjectForm : MaterialForm
{
    private readonly TextBox name, city, description, search;
    private readonly DataGridView grid;
    private int selectedId;
    public ProjectForm()
    {
        UIHelper.StyleForm(this, "Projects", 950, 620);
        name = UIHelper.TextBox(130, 20, 190); Add("Project name", name, 15, 20);
        city = UIHelper.TextBox(465, 70, 190); Add("City", city, 345, 70);
        description = UIHelper.TextBox(130, 70, 525); Add("Description", description, 15, 70);
        search = UIHelper.TextBox(130, 122, 190); Add("Search", search, 15, 122); search.TextChanged += (s, e) => RefreshGrid();
        Button add = UIHelper.Button("Add", 345, 114, 80); add.Click += (s, e) => Save(false); Controls.Add(add);
        Button update = UIHelper.Button("Update", 430, 114, 85); update.Click += (s, e) => Save(true); Controls.Add(update);
        Button delete = UIHelper.Button("Delete", 520, 114, 85); delete.Click += Delete; Controls.Add(delete);
        Button clear = UIHelper.Button("Clear", 610, 114, 80); clear.Click += (s, e) => Clear(); Controls.Add(clear);
        grid = UIHelper.Grid(20, 170, 890, 385); grid.CellClick += Select; Controls.Add(grid); RefreshGrid();
    }
    private void Add(string label, Control control, int x, int y) { Label caption = UIHelper.Label(label, control.Left, control.Top - 18, control.Width); caption.Height = 16; Controls.Add(caption); Controls.Add(control); }
    private void RefreshGrid() { grid.DataSource = ProjectDL.Search(search.Text).Select(x => new { x.ProjectId, x.Name, x.City, x.Description, PropertyCount = x.Properties.Count }).ToList(); }
    private void Save(bool update)
    {
        if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(city.Text)) { MessageBox.Show("Project name and city are required."); return; }
        Project p = new(update ? selectedId : 0, name.Text.Trim(), city.Text.Trim(), description.Text.Trim());
        if (update) { if (selectedId == 0) { MessageBox.Show("Select a project to update."); return; } ProjectDL.Update(p); }
        else ProjectDL.Add(p);
        Clear(); RefreshGrid(); MessageBox.Show("Project saved.");
    }
    private void Select(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return; selectedId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["ProjectId"].Value); Project p = ProjectDL.GetById(selectedId); name.Text = p.Name; city.Text = p.City; description.Text = p.Description;
    }
    private void Delete(object sender, EventArgs e)
    {
        if (selectedId == 0) { MessageBox.Show("Select a project."); return; }
        if (ProjectDL.GetById(selectedId).Properties.Count > 0) { MessageBox.Show("Projects with properties cannot be deleted."); return; }
        if (MessageBox.Show("Delete selected project?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes) { ProjectDL.Delete(selectedId); Clear(); RefreshGrid(); }
    }
    private void Clear() { selectedId = 0; name.Clear(); city.Clear(); description.Clear(); }
}

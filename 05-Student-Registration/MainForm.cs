namespace Lab05.StudentRegistration;

public partial class MainForm : Form
{
    private sealed record Student(string Name, string Code, string Phone, int Age, DateTime? Birth,
        string StudyTime, string Department, bool? Scholarship, string Courses, string Language, bool IsProfile);
    private bool initialized;
    
    public MainForm()
    {
        InitializeComponent();
        Disposed += (_, _) => photoBox.Image?.Dispose();
    }

    private void LoadProfile(object? sender, EventArgs e)
    {
        if (initialized) return;
        initialized = true;
        birthBox.MaxDate = DateTime.Today;
        birthBox.Checked = true;
        BirthChanged(birthBox, EventArgs.Empty);
        departmentTree.ExpandAll();
        departmentTree.SelectedNode = departmentTree.Nodes.Cast<TreeNode>()
            .FirstOrDefault(node => node.Text == "Мэдээлэл зүйн тэнхим");
        AddStudent(ReadStudent(true));
    }
    
    private void BirthChanged(object? sender, EventArgs e)
    {
        if (!birthBox.Checked) return;
        int age = DateTime.Today.Year - birthBox.Value.Year;
        if (birthBox.Value.Date.AddYears(age) > DateTime.Today) age--;
        ageBox.Value = Math.Clamp(age, 0, 120);
    }

    private Student ReadStudent(bool isProfile = false) => new(
        nameBox.Text.Trim(), codeBox.Text.Trim(), phoneBox.Text, (int)ageBox.Value,
        birthBox.Checked ? birthBox.Value.Date : null,
        dayOption.Checked ? "Өдрийн" : eveningOption.Checked ? "Оройн" : "—",
        departmentTree.SelectedNode?.Text ?? "—",
        scholarshipBox.CheckState == CheckState.Indeterminate ? null : scholarshipBox.Checked,
        string.Join(", ", courseList.CheckedItems.Cast<string>()),
        languageList.Text, isProfile);

    private string ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(nameBox.Text)) return "Овог нэрээ оруулна уу.";
        if (string.IsNullOrWhiteSpace(codeBox.Text)) return "Оюутны кодоо оруулна уу.";
        if (!phoneBox.MaskCompleted) return "Утасны дугаар 8 оронтой байна.";
        return "";
    }

    private void RegisterClick(object? sender, EventArgs e)
    {
        string error = ValidateInput();
        if (error.Length != 0)
        {
            MessageBox.Show(this, error, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var student = ReadStudent();
        var existing = studentGrid.Rows.Cast<DataGridViewRow>().FirstOrDefault(row =>
            row.Tag is Student old && string.Equals(old.Code, student.Code, StringComparison.OrdinalIgnoreCase));
        if (existing is null) AddStudent(student);
        else
        {
            if (existing.Tag is Student old && old.IsProfile) student = student with { IsProfile = true };
            existing.SetValues(student.Name, student.Phone, student.Age);
            existing.Tag = student;
            existing.Selected = true;
            ShowStudent(student);
        }
    }
    
    private void AddStudent(Student student)
    {
        int row = studentGrid.Rows.Add(student.Name, student.Phone, student.Age);
        studentGrid.Rows[row].Tag = student;
        studentGrid.ClearSelection();
        studentGrid.Rows[row].Selected = true;
        countLabel.Text = $"Нийт: {studentGrid.Rows.Count}";
        ShowStudent(student);
    }

    private void StudentSelected(object? sender, EventArgs e)
    {
        if (studentGrid.SelectedRows.Count == 1 && studentGrid.SelectedRows[0].Tag is Student student)
            ShowStudent(student);
    }

    private void ShowStudent(Student student)
    {
        string major = student.IsProfile ? "\nМэргэжил: Мэдээлэл зүйн багш" : "";
        detailsBox.Text = $"Оюутны бүртгэл\nНэр: {student.Name}   Код: {student.Code}\nУтас: {student.Phone}   Нас: {student.Age}{major}\n"
            + $"Төрсөн огноо: {student.Birth?.ToString("yyyy-MM-dd") ?? "—"}   Сургалт: {student.StudyTime}\n"
            + $"Тэнхим: {student.Department}   Тэтгэлэг: {(student.Scholarship is null ? "—" : student.Scholarship.Value ? "Тийм" : "Үгүй")}\n"
            + $"Хичээл: {Blank(student.Courses)}\nХэл: {Blank(student.Language)}";
    }

    private static string Blank(string text) => string.IsNullOrWhiteSpace(text) ? "—" : text;

    private void PhotoClick(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Title = "Оюутны зураг сонгох", Filter = "Зураг|*.jpg;*.jpeg;*.png;*.bmp;*.gif", CheckFileExists = true };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            using var original = Image.FromFile(dialog.FileName);
            var replacement = new Bitmap(original);
            photoBox.Image?.Dispose();
            photoBox.Image = replacement;
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or OutOfMemoryException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Энэ зургийг нээж чадсангүй.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ClearClick(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        codeBox.Clear();
        nameBox.Clear();
        phoneBox.Clear();
        birthBox.Checked = false;
        ageBox.Value = 0;
        dayOption.Checked = eveningOption.Checked = false;
        scholarshipBox.CheckState = CheckState.Indeterminate;
        for (int index = 0; index < courseList.Items.Count; index++) courseList.SetItemChecked(index, false);
        languageList.ClearSelected();
        departmentTree.SelectedNode = null;
        studentGrid.ClearSelection();
        detailsBox.Clear();
        codeBox.Focus();
    }

    internal void Verify()
    {
        LoadProfile(this, EventArgs.Empty);
        if (studentGrid.Rows.Count != 1 || nameBox.Text != "Б.Төгөлдөр" || !phoneBox.MaskCompleted
            || !birthBox.Checked || birthBox.Value.Date != new DateTime(2006, 11, 4) || departmentTree.SelectedNode?.Text != "Мэдээлэл зүйн тэнхим" || photoBox.Image is null || photoBox.Image.Width != 2048
            || !detailsBox.Text.Contains("2006-11-04") || !detailsBox.Text.Contains("Мэдээлэл зүйн тэнхим")) throw new InvalidOperationException("Profile defaults");
        ClearClick(this, new LinkLabelLinkClickedEventArgs(null));
        if (ValidateInput().Length == 0 || studentGrid.Rows.Count != 1) throw new InvalidOperationException("Clear and validate");
        codeBox.Text = "TEST"; nameBox.Text = "Жишээ"; phoneBox.Text = "00000000";
        birthBox.Checked = true;
        birthBox.Value = DateTime.Today.AddYears(-22);
        if (ageBox.Value != 22) throw new InvalidOperationException("Age calculation");
        RegisterClick(this, EventArgs.Empty);
        ageBox.Value = 23;
        RegisterClick(this, EventArgs.Empty);
        if (studentGrid.Rows.Count != 2 || !detailsBox.Text.Contains("23")) throw new InvalidOperationException("Register and update");
    }
}


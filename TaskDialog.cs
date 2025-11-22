namespace kanban;

public class TaskDialog : Form
{
    private Label titleLabel = null!;
    private TextBox titleTextBox = null!;
    private Label descriptionLabel = null!;
    private TextBox descriptionTextBox = null!;
    private Label priorityLabel = null!;
    private ComboBox priorityComboBox = null!;
    private Button okButton = null!;
    private Button cancelButton = null!;

    public string TaskTitle { get; private set; } = string.Empty;
    public string TaskDescription { get; private set; } = string.Empty;
    public TaskPriority TaskPriority { get; private set; } = TaskPriority.Medium;

    public TaskDialog(string title = "", string description = "", TaskPriority priority = TaskPriority.Medium)
    {
        TaskTitle = title;
        TaskDescription = description;
        TaskPriority = priority;
        InitializeComponent();
        if (titleTextBox != null)
            titleTextBox.Text = title;
        if (descriptionTextBox != null)
            descriptionTextBox.Text = description;
        if (priorityComboBox != null)
            priorityComboBox.SelectedIndex = (int)priority;
    }

    private void InitializeComponent()
    {
        this.Text = string.IsNullOrEmpty(TaskTitle) ? "新しいタスク" : "タスクを編集";
        this.Width = 450;
        this.Height = 350;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.StartPosition = FormStartPosition.CenterParent;
        this.MaximizeBox = false;
        this.MinimizeBox = false;

        titleLabel = new Label
        {
            Text = "タイトル:",
            Location = new Point(20, 20),
            Width = 100,
            Height = 20
        };

        titleTextBox = new TextBox
        {
            Location = new Point(20, 45),
            Width = 390,
            Height = 25
        };

        descriptionLabel = new Label
        {
            Text = "説明:",
            Location = new Point(20, 80),
            Width = 100,
            Height = 20
        };

        descriptionTextBox = new TextBox
        {
            Location = new Point(20, 105),
            Width = 390,
            Height = 80,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical
        };

        priorityLabel = new Label
        {
            Text = "優先度:",
            Location = new Point(20, 200),
            Width = 100,
            Height = 20
        };

        priorityComboBox = new ComboBox
        {
            Location = new Point(20, 225),
            Width = 150,
            Height = 25,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        priorityComboBox.Items.Add("低");
        priorityComboBox.Items.Add("中");
        priorityComboBox.Items.Add("高");

        okButton = new Button
        {
            Text = "OK",
            DialogResult = DialogResult.OK,
            Location = new Point(230, 260),
            Width = 80,
            Height = 30
        };
        okButton.Click += OkButton_Click;

        cancelButton = new Button
        {
            Text = "キャンセル",
            DialogResult = DialogResult.Cancel,
            Location = new Point(320, 260),
            Width = 90,
            Height = 30
        };

        this.Controls.Add(titleLabel);
        this.Controls.Add(titleTextBox);
        this.Controls.Add(descriptionLabel);
        this.Controls.Add(descriptionTextBox);
        this.Controls.Add(priorityLabel);
        this.Controls.Add(priorityComboBox);
        this.Controls.Add(okButton);
        this.Controls.Add(cancelButton);

        this.AcceptButton = okButton;
        this.CancelButton = cancelButton;
    }

    private void OkButton_Click(object? sender, EventArgs e)
    {
        TaskTitle = titleTextBox.Text.Trim();
        TaskDescription = descriptionTextBox.Text.Trim();
        TaskPriority = (TaskPriority)priorityComboBox.SelectedIndex;

        if (string.IsNullOrWhiteSpace(TaskTitle))
        {
            MessageBox.Show("タイトルを入力してください。", "入力エラー",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            this.DialogResult = DialogResult.None;
        }
    }
}

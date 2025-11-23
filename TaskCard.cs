namespace kanban;

public class TaskCard : Panel
{
    private Label priorityLabel = null!;
    private Label titleLabel = null!;
    private Label createdDateLabel = null!;
    private Button editButton = null!;
    private Button deleteButton = null!;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public TaskItem Task { get; set; } = null!;
    public event EventHandler? EditClicked;
    public event EventHandler? DeleteClicked;

    public TaskCard(TaskItem task)
    {
        Task = task;
        InitializeComponent();
        UpdateDisplay();
    }

    private void InitializeComponent()
    {
        this.BorderStyle = BorderStyle.FixedSingle;
        this.BackColor = Color.White;
        this.Padding = new Padding(10);
        this.MinimumSize = new Size(250, 145);
        this.Cursor = Cursors.Hand;

        titleLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 90,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        titleLabel.MouseDown += TaskCard_MouseDown;

        priorityLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 20,
            Font = new Font("Segoe UI", 8, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft
        };
        priorityLabel.MouseDown += TaskCard_MouseDown;

        createdDateLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Bottom,
            Height = 40,
            Font = new Font("Segoe UI", 8, FontStyle.Regular),
            TextAlign = ContentAlignment.BottomRight,
            ForeColor = Color.Gray
        };
        createdDateLabel.MouseDown += TaskCard_MouseDown;

        var buttonPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 35,
            Padding = new Padding(0, 10, 0, 0)
        };

        editButton = new Button
        {
            Text = "編集",
            Width = 60,
            Height = 25,
            Location = new Point(0, 0),
            FlatStyle = FlatStyle.Flat
        };
        editButton.Click += (s, e) => EditClicked?.Invoke(this, EventArgs.Empty);

        deleteButton = new Button
        {
            Text = "削除",
            Width = 60,
            Height = 25,
            Location = new Point(70, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightCoral
        };
        deleteButton.Click += (s, e) => DeleteClicked?.Invoke(this, EventArgs.Empty);

        buttonPanel.Controls.Add(editButton);
        buttonPanel.Controls.Add(deleteButton);

        this.Controls.Add(buttonPanel);
        this.Controls.Add(titleLabel);
        this.Controls.Add(priorityLabel);
        this.Controls.Add(createdDateLabel);

        this.Height = 205;

        this.MouseDown += TaskCard_MouseDown;
    }

    private void TaskCard_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            DoDragDrop(this, DragDropEffects.Move);
        }
    }

    public void UpdateDisplay()
    {
        titleLabel.Text = Task.Title;

        string priorityText = "優先度: ";
        Color priorityColor = Color.Black;

        switch (Task.Priority)
        {
            case TaskPriority.Low:
                priorityText += "低";
                priorityColor = Color.Gray;
                break;
            case TaskPriority.Medium:
                priorityText += "中";
                priorityColor = Color.Black;
                break;
            case TaskPriority.High:
                priorityText += "高";
                priorityColor = Color.Red;
                break;
        }

        priorityLabel.Text = priorityText;
        priorityLabel.ForeColor = priorityColor;

        createdDateLabel.Text = $"作成日：\n{Task.CreatedDate:yyyy/MM/dd HH:mm}";
    }
}

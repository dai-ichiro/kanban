namespace kanban;

public class TaskCard : Panel
{
    private Label priorityLabel = null!;
    private Label titleLabel = null!;
    private Label createdDateLabel = null!;
    private Button editButton = null!;
    private Button deleteButton = null!;
    private Panel buttonPanel = null!;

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

        buttonPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 35
        };

        createdDateLabel = new Label
        {
            AutoSize = true,
            Dock = DockStyle.Right,
            Font = new Font("Segoe UI", 7, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = Color.Gray
        };
        createdDateLabel.MouseDown += TaskCard_MouseDown;

        editButton = new Button
        {
            Text = "編集",
            Width = 60,
            Height = 25,
            AutoSize = true,
            MinimumSize = new Size(60, 0),
            Location = new Point(0, 0),
            FlatStyle = FlatStyle.Flat
        };
        editButton.Click += (s, e) => EditClicked?.Invoke(this, EventArgs.Empty);

        deleteButton = new Button
        {
            Text = "削除",
            Width = 60,
            Height = 25,
            AutoSize = true,
            MinimumSize = new Size(60, 0),
            Location = new Point(70, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightCoral
        };
        deleteButton.Click += (s, e) => DeleteClicked?.Invoke(this, EventArgs.Empty);

        buttonPanel.Controls.Add(editButton);
        buttonPanel.Controls.Add(deleteButton);
        buttonPanel.Controls.Add(createdDateLabel);

        this.Controls.Add(buttonPanel);
        this.Controls.Add(titleLabel);
        this.Controls.Add(priorityLabel);

        this.Height = 165;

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

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"作成: {Task.CreatedDate:yyyy/MM/dd HH:mm}");

        int lines = 1;

        if (Task.Status == TaskStatus.InProgress || Task.Status == TaskStatus.Done)
        {
            var started = Task.MoveHistory
                .Where(h => h.ToStatus == TaskStatus.InProgress)
                .OrderByDescending(h => h.MovedDate)
                .FirstOrDefault();

            if (started != null)
            {
                sb.AppendLine($"着手: {started.MovedDate:yyyy/MM/dd HH:mm}");
                lines++;
            }
        }

        if (Task.Status == TaskStatus.Done)
        {
             var completed = Task.MoveHistory
                .Where(h => h.ToStatus == TaskStatus.Done)
                .OrderByDescending(h => h.MovedDate)
                .FirstOrDefault();

             if (completed != null)
             {
                 sb.AppendLine($"完了: {completed.MovedDate:yyyy/MM/dd HH:mm}");
                 lines++;
             }
        }

        createdDateLabel.Text = sb.ToString().TrimEnd();

        // Adjust heights
        int newPanelHeight = 20 + (lines * 15); // Approx 15px per line plus padding
        if (newPanelHeight < 35) newPanelHeight = 35;
        buttonPanel.Height = newPanelHeight;

        // Base height 165 was for 35px panel. Add difference.
        this.Height = 165 + (newPanelHeight - 35);
    }
}

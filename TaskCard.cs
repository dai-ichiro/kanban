namespace kanban;

public class TaskCard : Panel
{
    private Label titleLabel = null!;
    private Label assigneeLabel = null!;
    private TableLayoutPanel timestampsPanel = null!;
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
        this.MinimumSize = new Size(250, 165);
        this.Cursor = Cursors.Hand;

        titleLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 70,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            BackColor = Color.Transparent
        };
        titleLabel.MouseDown += TaskCard_MouseDown;

        assigneeLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 20,
            Font = new Font("Segoe UI", 10, FontStyle.Regular),
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.BottomLeft
        };
        assigneeLabel.MouseDown += TaskCard_MouseDown;

        buttonPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 80,
            BackColor = Color.Transparent
        };

        timestampsPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 360, // 3 * 120
            RowCount = 1,
            ColumnCount = 3,
            Padding = new Padding(0),
            Margin = new Padding(0),
            BackColor = Color.Transparent
        };

        timestampsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        timestampsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        timestampsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));

        timestampsPanel.MouseDown += TaskCard_MouseDown;

        editButton = new Button
        {
            Text = "編集",
            Width = 60,
            Height = 25,
            AutoSize = true,
            MinimumSize = new Size(60, 0),
            Location = new Point(0, 27),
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
            Location = new Point(70, 27),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightCoral
        };
        deleteButton.Click += (s, e) => DeleteClicked?.Invoke(this, EventArgs.Empty);

        buttonPanel.Controls.Add(editButton);
        buttonPanel.Controls.Add(deleteButton);
        buttonPanel.Controls.Add(timestampsPanel);

        this.Controls.Add(buttonPanel);
        this.Controls.Add(assigneeLabel);
        this.Controls.Add(titleLabel);

        this.Height = 190;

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
        titleLabel.Text = $"#{Task.TaskNumber} {Task.Title}";
        assigneeLabel.Text = string.IsNullOrEmpty(Task.Assignee) ? "" : $"担当: {Task.Assignee}";

        switch (Task.Priority)
        {
            case TaskPriority.High:
                this.BackColor = Color.FromArgb(255, 230, 230); // Light Red
                break;
            case TaskPriority.Medium:
                this.BackColor = Color.FromArgb(255, 240, 220); // Light Orange
                break;
            case TaskPriority.Low:
            default:
                this.BackColor = Color.White;
                break;
        }

        // Clean up old controls to prevent leaks
        while (timestampsPanel.Controls.Count > 0)
        {
             var c = timestampsPanel.Controls[0];
             timestampsPanel.Controls.RemoveAt(0);
             c.Dispose();
        }

        Label CreateLabel(string label, DateTime date)
        {
            var l = new Label
            {
                Text = $"{label}\n{date:yyyy/MM/dd}\n{date:HH:mm}",
                AutoSize = false,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.Gray
            };
            l.MouseDown += TaskCard_MouseDown;
            return l;
        }

        // Column 0: Created
        timestampsPanel.Controls.Add(CreateLabel("作成", Task.CreatedDate), 0, 0);

        // Column 1: Started
        if (Task.Status == TaskStatus.InProgress || Task.Status == TaskStatus.Done)
        {
            var started = Task.MoveHistory
                .Where(h => h.ToStatus == TaskStatus.InProgress)
                .OrderByDescending(h => h.MovedDate)
                .FirstOrDefault();

            if (started != null)
            {
                timestampsPanel.Controls.Add(CreateLabel("着手", started.MovedDate), 1, 0);
            }
        }

        // Column 2: Completed
        if (Task.Status == TaskStatus.Done)
        {
             var completed = Task.MoveHistory
                .Where(h => h.ToStatus == TaskStatus.Done)
                .OrderByDescending(h => h.MovedDate)
                .FirstOrDefault();

             if (completed != null)
             {
                 timestampsPanel.Controls.Add(CreateLabel("完了", completed.MovedDate), 2, 0);
             }
        }
    }
}

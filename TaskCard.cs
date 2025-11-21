namespace kanban;

public class TaskCard : Panel
{
    private Label titleLabel = null!;
    private Label descriptionLabel = null!;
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
            Height = 30,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        titleLabel.MouseDown += TaskCard_MouseDown;

        descriptionLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 60,
            Font = new Font("Segoe UI", 9)
        };
        descriptionLabel.MouseDown += TaskCard_MouseDown;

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
        this.Controls.Add(descriptionLabel);
        this.Controls.Add(titleLabel);

        this.Height = 145;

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
        descriptionLabel.Text = Task.Description;
    }
}

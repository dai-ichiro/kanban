namespace kanban;

public enum TaskStatus
{
    Todo,
    InProgress,
    Done
}

public class TaskItem
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public TaskStatus Status { get; set; }
    public DateTime CreatedDate { get; set; }

    public TaskItem()
    {
        Id = Guid.NewGuid().ToString();
        Title = string.Empty;
        Description = string.Empty;
        Status = TaskStatus.Todo;
        CreatedDate = DateTime.Now;
    }

    public TaskItem(string title, string description)
    {
        Id = Guid.NewGuid().ToString();
        Title = title;
        Description = description;
        Status = TaskStatus.Todo;
        CreatedDate = DateTime.Now;
    }
}

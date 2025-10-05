namespace CleanArch.Domain.Entities
{
    public class TodoItem
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Title { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public bool IsCompleted { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

        public TodoItem(string title, string? description = null)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title required", nameof(title));
            Title = title;
            Description = description;
        }

        // Behaviors
        public void MarkComplete() => IsCompleted = true;
        public void Update(string title, string? description)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title required", nameof(title));
            Title = title;
            Description = description;
        }
    }
}

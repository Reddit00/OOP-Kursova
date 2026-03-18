namespace TeamTaskManagementSystem.DTOs
{
    public class TaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? TaskType { get; set; } // Важливо: додайте '?'
        public int Priority { get; set; }
        public DateTime Deadline { get; set; }
        public string? Severity { get; set; }
        public string? FeatureArea { get; set; }
        public int? AssignedToId { get; set; }
    }
}
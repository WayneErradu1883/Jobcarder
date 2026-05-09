using System.ComponentModel.DataAnnotations;

namespace JobCarder.Web.Models;

public class JobCard
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public JobStatus Status { get; set; } = JobStatus.Open;

    [Required]
    public JobPriority Priority { get; set; } = JobPriority.Medium;

    [MaxLength(100)]
    public string AssignedTo { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Location { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? DueDate { get; set; }

    public DateTime? CompletedAt { get; set; }
}

public enum JobStatus
{
    Open,
    InProgress,
    OnHold,
    Completed,
    Cancelled
}

public enum JobPriority
{
    Low,
    Medium,
    High,
    Critical
}

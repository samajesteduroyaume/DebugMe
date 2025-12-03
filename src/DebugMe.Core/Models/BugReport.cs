using System;
using DebugMe.Shared.Enums;

namespace DebugMe.Core.Models;

public class BugReport
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public BugSeverity Severity { get; set; }
    public BugStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public BugReport()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Status = BugStatus.Open;
    }
}

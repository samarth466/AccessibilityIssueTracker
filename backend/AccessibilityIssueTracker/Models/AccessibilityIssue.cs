using System.Text.Json.Serialization;

namespace AccessibilityIssueTracker.Models;

public class AccessibilityIssue {
    
    public int Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public string Category { get; private set; }
    public IssueSeverity Severity { get; private set; }
    public IssueStatus Status { get; private set; }

    [JsonConstructor]
    public AccessibilityIssue(int id, string title, string description, string category, IssueSeverity severity, IssueStatus status = IssueStatus.Open) {
        if (id<=0) throw new ArgumentOutOfRangeException(nameof(id), "Issue ID must be positive.");

        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty.", nameof(title));

        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description cannot be empty.", nameof(description));

        if (string.IsNullOrWhiteSpace(category)) throw new ArgumentException("Category cannot be empty.", nameof(category));

        if (!Enum.IsDefined(severity)) throw new ArgumentOutOfRangeException(nameof(severity), "Invalid severity.");

        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status), "Invalid status.");

        Id = id;
        Title = title.Trim();
        Description = description.Trim();
        Category = category.Trim();
        Severity = severity;
        Status = status;
    }

    public void UpdateDetails(string title, string description, string category, IssueSeverity severity) {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty.", nameof(title));

        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description cannot be empty.", nameof(description));

        if (string.IsNullOrWhiteSpace(category)) throw new ArgumentException("Category cannot be empty.", nameof(category));

        if (!Enum.IsDefined(severity)) throw new ArgumentOutOfRangeException(nameof(severity), "Invalid severity.");

        Title = title.Trim();
        Description = description.Trim();
        Category = category.Trim();
        Severity = severity;
    }

    public void UpdateStatus(IssueStatus status) {
        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status), "Invalid status.");
        Status = status;
    }
}
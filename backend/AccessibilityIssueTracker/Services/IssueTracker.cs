using AccessibilityIssueTracker.Data;
using AccessibilityIssueTracker.Models;

namespace AccessibilityIssueTracker.Services;

public class IssueTracker {
    
    private readonly IssueRepository repository;

    public IssueTracker(IssueRepository repository) {
        this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public AccessibilityIssue CreateIssue(string title, string description, string category, IssueSeverity severity) {
        int id = repository.GetAll().Select(issue => issue.Id).DefaultIfEmpty(0).Max()+1;
        AccessibilityIssue issue = new AccessibilityIssue(id, title, description, category, severity);
        repository.Add(issue);
        repository.Save();
        return issue;
    }

    public AccessibilityIssue? GetIssue(int id) {
        return repository.FindById(id);
    }

    public List<AccessibilityIssue> GetAllIssues() {
        return repository.GetAll();
    }

    public bool UpdateIssue(int id, string title, string description, string category, IssueSeverity severity, IssueStatus status) {
        AccessibilityIssue? issue = repository.FindById(id);
        if (issue==null) return false;
        issue.UpdateDetails(title, description, category, severity);
        issue.UpdateStatus(status);
        repository.Save();
        return true;
    }

    public bool UpdateStatus(int id, IssueStatus status) {
        AccessibilityIssue? issue = repository.FindById(id);
        if (issue==null) return false;
        issue.UpdateStatus(status);
        repository.Save();
        return true;
    }

    public bool DeleteIssue(int id) {
        if (!repository.Remove(id)) return false;
        repository.Save();
        return true;
    }

    public List<AccessibilityIssue> FilterByStatus(IssueStatus status) {
        return repository.GetAll().Where(issue => issue.Status==status).ToList();
    }

    public List<AccessibilityIssue> FilterBySeverity(IssueSeverity severity) {
        return repository.GetAll().Where(issue => issue.Severity==severity).ToList();
    }

    public List<AccessibilityIssue> SearchIssues(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new List<AccessibilityIssue>();
        }
        return repository.GetAll().Where(issue => issue.Title.Contains(query, StringComparison.OrdinalIgnoreCase) || issue.Description.Contains(query, StringComparison.OrdinalIgnoreCase) || issue.Category.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
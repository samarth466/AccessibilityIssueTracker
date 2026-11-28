using AccessibilityIssueTracker.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AccessibilityIssueTracker.Data;

public class IssueRepository {
    
    private readonly List<AccessibilityIssue> issues = new List<AccessibilityIssue>();
    private readonly string filePath;
    private readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions()
    {
        WriteIndented = true,
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };


    public IssueRepository(string filePath = "issues.json")
    {
        this.filePath = filePath;
    }

    public void Add(AccessibilityIssue issue)
    {
        if (issue==null) throw new ArgumentNullException(nameof(issue));

        if (FindById(issue.Id)!=null) throw new InvalidOperationException($"An issue with ID {issue.Id} already exists.");

        issues.Add(issue);
    }

    public bool Remove(int id)
    {
        AccessibilityIssue? issue = FindById(id);

        if (issue==null) return false;

        return issues.Remove(issue);
    }

    public AccessibilityIssue? FindById(int id)
    {
        return issues.FirstOrDefault(issue => issue.Id==id);
    }

    public List<AccessibilityIssue> GetAll()
    {
        return new List<AccessibilityIssue>(issues);
    }

    public void Save()
    {
        string json = JsonSerializer.Serialize(issues, jsonOptions);
        File.WriteAllText(filePath, json);
    }

    public void load()
    {
        if (!File.Exists(filePath)) return;

        string json = File.ReadAllText(filePath);
        List<AccessibilityIssue> loadedIssues = JsonSerializer.Deserialize<List<AccessibilityIssue>>(json, jsonOptions) ?? throw new JsonException("The issue file contains no valid issue collection.");
        HashSet<int> ids = new HashSet<int>();
        foreach (AccessibilityIssue issue in loadedIssues)
        {
            if (issue==null || !ids.Add(issue.Id)) throw new JsonException("The issue file contains an invalid or duplicate issue.");
        }
        issues.Clear();
        issues.AddRange(loadedIssues);
    }
}
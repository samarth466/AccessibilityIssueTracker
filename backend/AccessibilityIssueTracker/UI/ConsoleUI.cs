using AccessibilityIssueTracker.Models;
using AccessibilityIssueTracker.Services;

namespace AccessibilityIssueTracker.UI;

public class ConsoleUI {
    
    private readonly IssueTracker tracker;

    public ConsoleUI(IssueTracker tracker)
    {
        this.tracker = tracker ?? throw new ArgumentNullException(nameof(tracker));
    }

    private void DisplayMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== Accessibility Issue Tracker ===");
        Console.WriteLine("1. Create issue");
        Console.WriteLine("2. View all issues");
        Console.WriteLine("3. Update issue");
        Console.WriteLine("4. Delete issue");
        Console.WriteLine("5. Search issues");
        Console.WriteLine("6. Filter issues");
        Console.WriteLine("0. Exit");
        Console.WriteLine();
        Console.Write("Choose an option: ");
    }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            DisplayMenu();
            string? choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1":
                        CreateIssue();
                        break;
                    case "2":
                        ViewIssues();
                        break;
                    case "3":
                        UpdateIssue();
                        break;
                    case "4":
                        DeleteIssue();
                        break;
                    case "5":
                        SearchIssues();
                        break;
                    case "6":
                        FilterIssues();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Exiting...");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            } catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message}");
            } catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Operation failed: {ex.Message}");
            } catch (System.Text.Json.JsonException ex)
            {
                Console.WriteLine($"Data error: {ex.Message}");
            } catch (System.IO.IOException ex)
            {
                Console.WriteLine($"File error: {ex.Message}");
            } catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"File access denied: {ex.Message}");
            }
        }
    }

    private String ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input==null) throw new EndOfStreamException("Input stream was closed.");
            if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
            Console.WriteLine("This field cannot be empty. Please try again.");
        }
    }

    private string ReadOptionalString(string prompt, string currentValue)
    {
        Console.Write($"{prompt} [{currentValue}]");
        string? input = Console.ReadLine();

        if (input == null) throw new EndOfStreamException("Input stream was closed.");

        return string.IsNullOrWhiteSpace(input) ? currentValue : input.Trim();
    }

    private int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input==null) throw new EndOfStreamException("Input stream was closed.");
            if (int.TryParse(input, out int value) && value>0) return value;
            Console.WriteLine("Please enter a positive whole number.");
        }
    }

    private IssueSeverity ReadSeverity()
    {
        while (true)
        {
            Console.WriteLine("Severity:");
            Console.WriteLine("1. Low");
            Console.WriteLine("2. Medium");
            Console.WriteLine("3. High");
            Console.WriteLine("Choose severity: ");
            string? input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    return IssueSeverity.Low;
                case "2":
                    return IssueSeverity.Medium;
                case "3":
                    return IssueSeverity.High;
                default:
                    Console.WriteLine("Invalid severity. Please try again.");
                    break;
            }
        }
    }

    private IssueSeverity ReadOptionalSeverity(IssueSeverity current)
    {
        while (true)
        {
            Console.Write($"Current severity: {current}");
            Console.Write("New severity (1=Low, 2=Medium, 3=High; Enter to keep): ");
            string? input = Console.ReadLine();

            if (input == null) throw new EndOfStreamException("Input stream was closed.");

            switch (input.Trim())
            {
                case "":
                    return current;
                case "1":
                    return IssueSeverity.Low;
                case "2":
                    return IssueSeverity.Medium;
                case "3":
                    return IssueSeverity.High;
                default:
                    Console.WriteLine("Invalid severity. Please try again.");
                    break;
            }
        }
    }

    private IssueStatus ReadStatus()
    {
        while (true) {
            Console.WriteLine("Status:");
            Console.WriteLine("1. Open");
            Console.WriteLine("2. In Progress");
            Console.WriteLine("3. Resolved");
            Console.Write("Choose status: ");
            string? input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    return IssueStatus.Open;
                case "2":
                    return IssueStatus.InProgress;
                case "3":
                    return IssueStatus.Resolved;
                default:
                    Console.WriteLine("Invalid status. Please try again.");
                    break;
            }
        }
    }

    private IssueStatus ReadOptionalStatus(IssueStatus current)
    {
        while (true)
        {
            Console.WriteLine($"Current status: {current}");
            Console.Write("New status (1=Open, 2=In Progress, 3=Resolved; Enter to keep): ");
            string? input = Console.ReadLine();

            if (input == null) throw new EndOfStreamException("Input stream was closed.");

            switch (input.Trim())
            {
                case "":
                    return current;
                case "1":
                    return IssueStatus.Open;
                case "2":
                    return IssueStatus.InProgress;
                case "3":
                    return IssueStatus.Resolved;
                default:
                    Console.WriteLine("Invalid status. Please try again.");
                    break;
            }
        }
    }

    private void CreateIssue()
    {
        Console.WriteLine();
        Console.WriteLine("=== Create Issue ===");
        string title = ReadRequiredString("Title: ");
        string description = ReadRequiredString("Description: ");
        string category = ReadRequiredString("Category: ");
        IssueSeverity severity = ReadSeverity();
        AccessibilityIssue issue = tracker.CreateIssue(title, description, category, severity);
        Console.WriteLine();
        Console.WriteLine("Issue created successfully.");
        Console.WriteLine($"Assigned ID: {issue.Id}");
    }

    private void DisplayIssue(AccessibilityIssue issue)
    {
        Console.WriteLine();
        Console.WriteLine($"ID: {issue.Id}");
        Console.WriteLine($"Title: {issue.Title}");
        Console.WriteLine($"Description: {issue.Description}");
        Console.WriteLine($"Category: {issue.Category}");
        Console.WriteLine($"Severity: {issue.Severity}");
        Console.WriteLine($"Status: {issue.Status}");
    }

    private void ViewIssues()
    {
        Console.WriteLine();
        Console.WriteLine("=== All Issues ===");
        List<AccessibilityIssue> issues = tracker.GetAllIssues();
        DisplayIssueList(issues);
    }

    private void UpdateIssue()
    {
        Console.WriteLine();
        Console.WriteLine("=== Update Issue ===");

        int id = ReadInt("Enter issue ID: ");
        AccessibilityIssue? issue = tracker.GetIssue(id);

        if (issue == null)
        {
            Console.WriteLine("Issue not found.");
            return;
        }

        Console.WriteLine("Current issue details:");
        DisplayIssue(issue);
        Console.WriteLine();
        Console.WriteLine("Press Enter to keep an existing value.");

        string title = ReadOptionalString("Title", issue.Title);
        string description = ReadOptionalString("Description", issue.Description);
        string category = ReadOptionalString("Category", issue.Category);
        IssueSeverity severity = ReadOptionalSeverity(issue.Severity);
        IssueStatus status = ReadOptionalStatus(issue.Status);

        bool updated = tracker.UpdateIssue(id, title, description, category, severity, status);

        if (updated)
        {
            Console.WriteLine("Issue updated successfully.");
        } else
        {
            Console.WriteLine("Unable to update issue.");
        }
    }

    private void DeleteIssue()
    {
        Console.WriteLine();
        Console.WriteLine("=== Delete Issue ===");

        int id = ReadInt("Enter issue ID: ");
        AccessibilityIssue? issue = tracker.GetIssue(id);

        if (issue == null)
        {
            Console.WriteLine("Issue not found.");
            return;
        }

        Console.WriteLine("Issue to delete:");
        DisplayIssue(issue);

        while (true)
        {
            Console.Write("Are you sure you want to delete this issue? (Y/N): ");
            string? confirmation = Console.ReadLine();

            if (confirmation == null) throw new EndOfStreamException("Input stream was closed.");

            switch (confirmation.Trim().ToUpperInvariant())
            {
                case "Y":
                    bool deleted = tracker.DeleteIssue(id);
                    Console.WriteLine(deleted ? "Issue deleted successfully." : "Unable to delete issue.");
                    return;
                case "N":
                    Console.WriteLine("Deletion cancelled.");
                    return;
                default:
                    Console.WriteLine("Please enter Y or N.");
                    break;
            }
        }
    }

    private void DisplayIssueList(List<AccessibilityIssue> issues)
    {
        if (issues.Count == 0)
        {
            Console.WriteLine("No issues found.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Found {issues.Count} issue(s):");

        foreach (AccessibilityIssue issue in issues)
        {
            Console.WriteLine($"{issue.Id}: {issue.Title} [{issue.Severity}, {issue.Status}]");
        }

        Console.WriteLine();
        Console.Write("Enter an issue Id to view details (0 to return): ");
        
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine(" Invalid issue ID.");
            return;
        }

        if (id == 0)
        {
            return;
        }

        AccessibilityIssue? selectedIssue = issues.FirstOrDefault(issue => issue.Id == id);

        if (selectedIssue == null)
        {
            Console.WriteLine("Issue not found in the displayed results.");
            return;
        }

        DisplayIssue(selectedIssue);
    }

    private void SearchIssues()
    {
        Console.WriteLine();
        Console.WriteLine("=== Search Issues ===");

        string query = ReadRequiredString("Enter search term: ");
        List<AccessibilityIssue> results = tracker.SearchIssues(query);
        DisplayIssueList(results);
    }

    private void FilterIssues()
    {
        Console.WriteLine();
        Console.WriteLine("=== Filter Issues ===");
        Console.WriteLine("1. Filter by status");
        Console.WriteLine("2. Filter by severity");
        Console.WriteLine("0. Return to main menu");
        Console.Write("Choose an option: ");
        string? choice = Console.ReadLine();

        if (choice == null) throw new EndOfStreamException("Input stream was closed.");

        List<AccessibilityIssue> results;

        switch (choice.Trim())
        {
            case "1":
                IssueStatus status = ReadStatus();
                results = tracker.FilterByStatus(status);
                break;
            case "2":
                IssueSeverity severity = ReadSeverity();
                results = tracker.FilterBySeverity(severity);
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Invalid filter option.");
                return;
        }

        DisplayIssueList(results);
    }
}
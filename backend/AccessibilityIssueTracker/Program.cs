using AccessibilityIssueTracker.Data;
using AccessibilityIssueTracker.Services;
using AccessibilityIssueTracker.UI;

IssueRepository repository = new IssueRepository();
repository.load();
IssueTracker tracker = new IssueTracker(repository);
ConsoleUI ui = new ConsoleUI(tracker);
ui.Run();
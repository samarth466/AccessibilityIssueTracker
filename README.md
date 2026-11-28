# Accessibility Issue Tracker

A C# accessibility issue management application being extended into a full-stack application with an ASP.NET Core backend and a Flutter frontend.

## Project status

The original console application implements issue management and local JSON persistence. The ASP.NET Core and Flutter projects are currently boilerplate. Issue-management API endpoints, Flutter screens, and communication between the two applications have not yet been implemented.

## Existing functionality

- Create accessibility issues with a title, description, category, and severity.
- View issue summaries and individual issue details.
- Update issue details and status while retaining unchanged fields.
- Delete issues with confirmation.
- Search titles, descriptions, and categories using case-insensitive matching.
- Filter issues by severity or status.
- Save and load issues using a local JSON file.

Severity levels: Low, Medium, High.

Status values: Open, InProgress, Resolved.

## Project structure

```text
AccessibilityIssueTracker/
├── AccessibilityIssueTracker.sln
├── README.md
├── .gitignore
├── backend/
│   ├── AccessibilityIssueTracker/
│   │   ├── AccessibilityIssueTracker.csproj
│   │   ├── Program.cs
│   │   ├── Data/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── UI/
│   └── AccessibilityIssueTracker.Api/
│       ├── AccessibilityIssueTracker.Api.csproj
│       └── Program.cs
└── frontend/
    └── accessibility_issue_tracker/
        ├── pubspec.yaml
        └── lib/
            └── main.dart
```

Generated platform and configuration files are omitted from this overview.

## Architecture

- **Models:** Define accessibility issues, severity levels, and status values.
- **Data:** Manages issue storage and JSON persistence through `IssueRepository`.
- **Services:** Implements issue-management operations through `IssueTracker`.
- **Console UI:** Handles user input and presents issue information.
- **ASP.NET Core API:** Intended to expose issue-management operations through HTTP and JSON. References the existing C# project.
- **Flutter frontend:** Intended to provide an accessible graphical interface that communicates with the API.

The console application remains independently runnable. The future HTTP connection between the Flutter frontend and API is not yet implemented.

## Prerequisites

- .NET SDK compatible with the target frameworks in the C# project files (the existing project uses .NET 10).
- Flutter SDK and Dart SDK (included with Flutter).
- Git.
- Appropriate Flutter platform tooling for the target device.

Check your environment:

```sh
dotnet --version
flutter --version
flutter doctor
```

## Build the backend

From the repository root:

```sh
dotnet build AccessibilityIssueTracker.sln
```

## Run the console application

From the repository root:

```sh
cd backend/AccessibilityIssueTracker
dotnet run
```

The console menu provides options to create, view, update, delete, search, and filter issues. Enter `0` to exit.

Data is stored in `issues.json` relative to the working directory. Run the application from the same directory each time to access the same data. The file is excluded from Git because it contains local runtime data.

## Run the API boilerplate

From the repository root:

```sh
dotnet run --project backend/AccessibilityIssueTracker.Api
```

Open the local URL printed by ASP.NET Core to verify that the template server starts. No issue-management endpoints are available yet. Press Ctrl+C to stop the server.

## Run the Flutter boilerplate

From the repository root:

```sh
cd frontend/accessibility_issue_tracker
flutter pub get
flutter analyze
flutter run
```

For web development, if Chrome is configured:

```sh
flutter run -d chrome
```

The Flutter application currently uses the generated minimal template and does not connect to the backend.

## Testing

Verify the existing console application's create, view, update, delete, search, and filter operations. Check invalid inputs and confirm that saved changes survive a restart. Use disposable data when testing malformed JSON or file-access failures.

The backend build and Flutter analysis commands above can be used to check the new project scaffolding. This README does not assert that these checks have passed on a particular machine.

## Known limitations

- Issue IDs may be reused after deleting the highest-numbered issue.
- Malformed JSON can cause an unhandled startup exception.
- Failed saves may leave in-memory changes inconsistent with persisted data.
- Filtering currently supports one criterion at a time.
- The API and Flutter frontend are not yet integrated.

## Future development

- Expose existing issue-management operations through REST endpoints.
- Build accessible Flutter screens and interaction flows.
- Connect the frontend to the API using HTTP and JSON.
- Evaluate shared-library extraction, improved persistence, and automated tests as the project grows.

The current scaffolding intentionally avoids additional dependencies, speculative folders, and changes to existing business logic.

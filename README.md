# Dev Context Manager

Dev Context Manager is a local-first Windows desktop application being built to capture and restore development context across multiple tools.

The long-term goal is to save project state, Git state, editor context, browser research tabs, notes, terminals, and related processes so a developer can resume their work later.

**Currently implemented: the project catalog and local SQLite persistence. Checkpoint capture and restoration are not implemented yet.**

## Current Status

M0 foundation and M1 project-catalog functionality are implemented.

The application currently supports:

- Adding projects with a name and an existing root folder.
- Selecting a root folder through the Windows folder picker.
- Listing saved projects and loading them after restarting.
- Selecting a project to populate the editor.
- Updating the selected project's name and root folder.
- Preparing an empty form with New project.
- Removing a project from the catalog after confirmation.
- Rejecting duplicate root folders and nonexistent folder paths.
- Preserving entered values when an operation is rejected.
- Local database initialization and migrations during startup.
- Daily local logs and automated tests.

Removing a project deletes its catalog entry only. It does not delete the project folder or its files.

## Requirements

- Windows.
- .NET 10 SDK, not just the runtime.
- Git to clone the repository.

The application uses C# 14 and WPF. Run the full solution and test suite on Windows because the UI and UI tests target Windows.

## Run Locally

Clone the repository:

```powershell
git clone https://github.com/Harish-1502/dev-context-manager.git
cd dev-context-manager
```

From the repository root:

```powershell
dotnet restore

dotnet run --project `
    .\src\DevContextManager.App\DevContextManager.App.csproj
```

During startup, the application creates its local data directory if needed and applies pending Entity Framework Core migrations before showing the main window.

No separate SQLite server installation or manual database-update command is required to run the existing application.

## Using the Project Catalog

| Action | Behavior |
|---|---|
| New project | Clears the selection and editor fields without saving anything |
| Browse | Opens the Windows folder picker |
| Add project | Saves a new project when no project is selected |
| Select a project | Copies its saved name and root folder into the editor |
| Save changes | Updates the selected project |
| Remove project | Requests confirmation before removing the selected catalog entry |

Add and Save require nonblank name and root-folder fields. The application also validates the folder and checks for duplicate root paths.

Choosing No in the removal confirmation preserves the project, selection, and entered values. The confirmation defaults to No.

## Local Storage

Application data is stored outside the repository, under the current Windows user's local application-data directory.

| Data | Location |
|---|---|
| SQLite database | `%LOCALAPPDATA%\DevContextManager\devcontext.db` |
| Log directory | `%LOCALAPPDATA%\DevContextManager\logs` |

Logs use filenames such as `dev-context-manager-20260828.log`. They roll daily, with up to 14 log files retained.

The database is initialized through `DatabaseInitializer`, which calls Entity Framework Core's `MigrateAsync()` during startup.

If database initialization fails, the application displays an error and exits. Check the local logs for details.

## Build and Test

Run from the repository root:

```powershell
dotnet build
dotnet test
```

To run only the ViewModel tests:

```powershell
dotnet test `
    .\tests\DevContextManager.App.Tests\DevContextManager.App.Tests.csproj
```

GitHub Actions also builds and tests the solution.

## Architecture

The application separates domain rules, application workflows, persistence, and UI behavior.

| Project | Responsibility |
|---|---|
| `DevContextManager.Domain` | Core models and business rules |
| `DevContextManager.Application` | Project-catalog workflows and interfaces |
| `DevContextManager.Infrastructure` | SQLite persistence, migrations, and infrastructure implementations |
| `DevContextManager.App` | WPF views, ViewModels, Windows dialogs, and application startup |
| `DevContextManager.Domain.Tests` | Domain behavior and dependency-boundary tests |
| `DevContextManager.Application.Tests` | Application workflows and dependency-boundary tests |
| `DevContextManager.Infrastructure.Tests` | Persistence and storage behavior |
| `DevContextManager.App.Tests` | ViewModel selection, commands, and confirmation behavior |

The Application layer depends on Domain. Infrastructure implements the application interfaces. The App layer composes these services through dependency injection.

The .NET Generic Host manages application services and lifetime. Serilog writes local logs, and the MVVM Toolkit supplies observable properties and commands.

## M1 Verification

Verification snapshot: August 28, 2026.

- All 58 automated tests passed.
- GitHub Actions completed successfully for commit `9d1e768`.
- Project editing and removal persisted after restarting.
- Removal affected only the selected catalog entry and left project files untouched.
- Declining removal preserved the selection and entered values.
- Blank required fields disabled Add and Save.
- Nonexistent and duplicate root folders were rejected.
- Invalid edits left the saved project unchanged and preserved the entered values.
- Correcting invalid input allowed the operation to succeed.

## Planned V1 Capabilities

The following features are planned and are not part of the current project-catalog implementation:

- Capture Git branch, commit, and working-tree state.
- Attach project and checkpoint notes.
- Capture and reopen VS Code project context.
- Detect differences between saved context and current project state.
- Capture and restore browser research tabs through a local browser extension.
- Capture terminal and related process context.
- Provide a unified Capture and Resume workflow.
- Store checkpoint history locally, including names and pinned checkpoints.
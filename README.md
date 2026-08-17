# Dev Context Manager

Dev Context Manager is a local-first desktop application for capturing and restoring development context across multiple tools.

The long-term goal is to let a developer save what they are currently working on—including project state, Git state, editor context, browser research tabs, notes, terminals, and related processes—and resume that context later.

## Current Status

M0 foundation is implemented.

The current application includes:

- A Windows desktop application built with C# 14, .NET 10, and WPF.
- Layered Domain, Application, Infrastructure, and UI projects.
- Dependency injection and application lifetime management through the .NET Generic Host.
- Daily local log files using Serilog.
- Centralized compiler and code-analysis rules.
- xUnit architecture tests that protect dependency boundaries.
- A minimal MVVM application shell.

Checkpoint capture and restoration features have not been implemented yet.

## Planned V1 Capabilities

- Register and manage development projects.
- Store project and checkpoint information locally with SQLite.
- Capture Git branch, commit, and working-tree state.
- Attach project and checkpoint notes.
- Capture and reopen VS Code project context.
- Detect when saved context has diverged from current project state.
- Capture and restore browser research tabs through a local browser extension.
- Provide a unified Capture and Resume workflow.
- Manage checkpoint history, names, and pinned checkpoints.

## Architecture

| Project | Responsibility |
|---|---|
| `DevContextManager.Domain` | Core models and business rules |
| `DevContextManager.Application` | Application workflows and interfaces |
| `DevContextManager.Infrastructure` | Persistence and external-tool implementations |
| `DevContextManager.App` | WPF user interface and application startup |
| `DevContextManager.Domain.Tests` | Domain and dependency-boundary tests |
| `DevContextManager.Application.Tests` | Application and dependency-boundary tests |

The intended dependency direction is:

```text
App → Application → Domain
App → Infrastructure → Application/Domain
# Simple School Management System

A console-based C# school management project for practicing object-oriented programming concepts progressively in .NET 10.

## Project Goal

Build a simple school management system while applying core OOP principles one phase at a time:

- Classes and objects
- Constructors, fields, and properties
- Encapsulation and validation
- Inheritance
- Polymorphism
- Abstraction
- Interfaces
- Object relationships
- Service classes
- Console application integration
- Testing and refactoring

## Current Progress

| Phase | Topic | Tasks | Status |
|---|---|---:|---|
| 1 | Project Setup and Classes | 5 | Complete |
| 2 | Encapsulation | 5 | In progress |
| 3 | Inheritance | 5 | Not started |
| 4 | Polymorphism | 5 | Not started |
| 5 | Abstraction | 4 | Not started |
| 6 | Interfaces | 6 | Not started |
| 7 | Object Relationships | 5 | Not started |
| 8 | Service Classes | 6 | Not started |
| 9 | Application Integration | 5 | Not started |
| 10 | Testing and Refactoring | 5 | Not started |

See [docs/PROGRESS.md](docs/PROGRESS.md) for the detailed task-by-task progress log.

## Project Structure

```text
.
├── Models/
│   ├── Student.cs
│   └── Teacher.cs
├── Interfaces/
├── Menus/
├── Services/
├── Program.cs
└── Simple School Management System.csproj
```

The folders are prepared for later phases. Implementations are added only when their phase requires them.

## Project Conventions

- Target framework: .NET 10
- Use one shared `School` instance when the school workflow is introduced.
- IDs are positive integers.
- Names cannot be blank.
- Models own validation.
- Services own workflows.
- Console input and output stays in the menu layer.
- Sample names and identifiers are fictional.

## Phase 1 Summary

Phase 1 established the console project and the first model classes:

- Created the .NET console project.
- Added the `Models`, `Services`, `Interfaces`, and `Menus` folders.
- Added the `Student` model with identity, name, and age properties.
- Added the `Student` constructor.
- Added the `Teacher` model with identity, name, and subject specialty properties.
- Added the `Teacher` constructor.
- Added temporary object creation and property output in `Program.cs`.

## Phase 2 Summary

Phase 2 introduces encapsulation and validation for the student and teacher models. The current working tree contains the Phase 2 exercises and temporary validation checks in `Program.cs`. This phase remains in progress until all requirements and verification checks are completed.

## Development Commands

Run these commands from the project directory:

```powershell
dotnet build
dotnet run
```

## Git Milestones

Completed milestone:

```text
feat: complete phase 1 - project-setup-and-classes
```

Future milestones will follow the phase roadmap, for example:

```text
feat: complete phase 2 - encapsulation
```

Generated files such as `.vs/`, `bin/`, and `obj/` should not be committed.

# Learning Progress Log

## Project

**Simple School Management System**
**Target framework:** .NET 10
**Current branch:** `main`

This document records the implementation progress for the OOP practice roadmap. It is a progress reference, not a replacement for the task specifications.

## Overall Status

- Completed phases: 3 of 10
- Current phase: Phase 3 — Inheritance
- Remaining phases: 4 through 10

## Phase 1 — Project Setup and Classes

**Status: Complete**

### Completed Tasks

- [x] Task 1 — Created the console project.
- [x] Task 2 — Created the `Models`, `Services`, `Interfaces`, and `Menus` folders.
- [x] Task 3 — Defined the `Student` class.
- [x] Task 4 — Added the `Student` constructor.
- [x] Task 5 — Defined the `Teacher` class and constructor.

### Implemented Files

- `Models/Student.cs`
- `Models/Teacher.cs`
- `Program.cs`
- `Simple School Management System.csproj`

### Concepts Practiced

- Public classes
- Auto-properties
- Constructors
- Object instantiation
- Reading property values
- Basic console output

### Milestone

```text
feat: complete phase 1 - project-setup-and-classes
```

## Phase 2 — Encapsulation

**Status: Complete**

### Tasks

- [x] Task 6 — Protect student identity.
- [x] Task 7 — Validate student names.
- [x] Task 8 — Validate student ages.
- [x] Task 9 — Encapsulate teacher details.
- [x] Task 10 — Verify encapsulation boundaries.

### Current Work

The completed Phase 2 implementation includes:

- Constructor checks for positive identifiers.
- Private setters for selected model properties.
- Student rename and age-update methods.
- Teacher rename and specialty-update methods.
- Temporary valid and invalid operation checks in `Program.cs`.

Phase 2 validation was carried forward into the inheritance refactor.

## Future Phases

## Phase 3 — Inheritance

**Status: Complete**

### Completed Tasks

- [x] Task 11 — Created the concrete `Person` base class.
- [x] Task 12 — Defined `Student` as a derived class of `Person`.
- [x] Task 13 — Defined `Teacher` as a derived class of `Person`.
- [x] Task 14 — Used base-class `Person` references.
- [x] Task 15 — Practiced safe type checks with pattern matching.

### Concepts Practiced

- Base and derived classes
- Shared model ownership
- IS-A relationships
- Base-class references
- `is` pattern matching

### Milestone

```text
feat: complete phase 3 - inheritance
```

## Phase 4 — Polymorphism

**Status: Not started**

Planned focus:

- `virtual` members
- `override` members
- Method overloading

### Phase 5 — Abstraction

**Status: Not started**

Planned focus:

- Abstract classes
- Abstract members
- Shared abstractions

### Phase 6 — Interfaces

**Status: Not started**

Planned focus:

- Interface contracts
- Multiple interfaces
- CAN-DO behavior

### Phase 7 — Object Relationships

**Status: Not started**

Planned focus:

- IS-A relationships
- HAS-A relationships
- Composition
- Object collaboration

### Phase 8 — Service Classes

**Status: Not started**

Planned focus:

- Collections
- Separation of responsibilities
- Service-owned workflows

### Phase 9 — Application Integration

**Status: Not started**

Planned focus:

- Menus
- Console input and output
- Input validation
- End-to-end workflow

### Phase 10 — Testing and Refactoring

**Status: Not started**

Planned focus:

- Integration checks
- Maintainability
- Refactoring
- Final project review

## Working Conventions

- Use one shared `School` instance.
- Keep IDs as positive integers.
- Reject blank names.
- Keep validation in models.
- Keep workflows in services.
- Keep console input and output in menus.
- Use fictional sample names and identifiers.
- Do not commit secrets, `.vs/`, `bin/`, or `obj/`.

## Documentation Update Rule

Update this file when a task or phase is completed. Keep the status accurate to the implementation in the working tree and the corresponding Git milestone.

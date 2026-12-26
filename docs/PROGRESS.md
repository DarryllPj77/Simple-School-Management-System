# Learning Progress Log

## Project

**Simple School Management System**
**Target framework:** .NET 10
**Current branch:** `main`

This document records the implementation progress for the OOP practice roadmap. It is a progress reference, not a replacement for the task specifications.

## Overall Status

- Completed phases: 7 of 10
- Current phase: Phase 8 — Service Classes
- Remaining phases: 8 through 10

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

**Status: Complete**

### Completed Tasks

- [x] Task 16 — Added virtual `Person.GetDetails()` behavior.
- [x] Task 17 — Overrode details for `Student`.
- [x] Task 18 — Overrode details for `Teacher`.
- [x] Task 19 — Added the overloaded `Student` constructor with constructor chaining.
- [x] Task 20 — Demonstrated runtime dispatch through a `List<Person>`.

### Concepts Practiced

- `virtual` and `override` methods
- Constructor overloading and chaining
- Runtime polymorphism through base-class references

### Milestone

```text
feat: complete phase 4 - polymorphism
```

## Phase 5 — Abstraction

**Status: Complete**

### Completed Tasks

- [x] Task 21 — Made `Person` abstract with a protected constructor.
- [x] Task 22 — Declared abstract `Person.GetRole()`.
- [x] Task 23 — Implemented `GetRole()` in `Student` and `Teacher`.
- [x] Task 24 — Tested abstract and virtual polymorphism through a `List<Person>`.

### Concepts Practiced

- Abstract classes and protected constructors
- Abstract method contracts
- Concrete overrides in derived classes
- Polymorphic calls through base-class references

### Milestone

```text
feat: complete tasks 21-24 in phase 5 - abstraction
```

## Phase 6 — Interfaces

**Status: Complete**

### Completed Tasks

- [x] Task 25 — Created the `IDisplayInfo` display contract.
- [x] Task 26 — Implemented and demonstrated `IDisplayInfo` for students and teachers.
- [x] Task 27 — Created the `IEnrollable` enrollment contract.
- [x] Task 28 — Implemented student course enrollment with duplicate and invalid-ID checks.
- [x] Task 29 — Created the `ITeachCourse` contract for assigning courses to teachers.
- [x] Task 30 — Demonstrated a teacher through `IDisplayInfo` and `ITeachCourse` references, including duplicate assignment behavior.

### Concepts Practiced

- Interface contracts and CAN-DO behavior
- Implementing multiple interfaces on a class
- Using interface references to access shared behavior
- Encapsulating enrollment state and returning read-only snapshots
- Independent teacher course assignments and duplicate prevention

### Milestone

```text
feat: complete phase 6 - interfaces
```

### Phase 7 — Object Relationships

**Status: Complete**

### Completed Tasks

- [x] Task 31 — Created the `Course` entity with a validated ID and renameable name.
- [x] Task 32 — Linked a course to a teacher and supported replacing the assigned teacher.
- [x] Task 33 — Created an immutable `Enrollment` association holding student, course, and enrollment date references.
- [x] Task 34 — Created the `School` aggregate with defensive collection snapshots and duplicate-safe add operations.
- [x] Task 35 — Integrated students, teachers, courses, and enrollments in the school workflow.

### Concepts Practiced

- HAS-A relationships and object references
- Association entities and immutable relationships
- Aggregate ownership and defensive snapshots
- Duplicate-safe collection management
- End-to-end object collaboration

### Milestone

```text
feat: complete phase 7 - object relationships
```

### Phase 8 — Service Classes

**Status: In progress**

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

# F# Samples: Tasks 1–9


## Overview of F# concepts implemented

- Syntax & Basics: values, types, tuples, records, modules, immutability, piping.
- Control Flow: if/then/else, match expressions, pattern matching with tuples/records/DUs, for/while loops.
- Functions: basic functions, recursion, higher-order functions, currying and partial application.
- Strings, Options, Immutable Data: string manipulation, Option type usage, lists/arrays/Maps as immutable collections.
- Pattern Matching: discriminated unions, exhaustive matching, active patterns (examples).
- Async & Parallel: async workflows, Task/Task.Run, combining async tasks and cancellation.
- OOP Interop: classes, interfaces, object expressions, consuming/producing .NET types.
- Database Access: basic CRUD samples for SQLite/SQL Server and MongoDB (configurable via env vars).
- Data Querying: F# query expressions, filtering, grouping, joins (LINQ-like and seq/query).

## Installation (Windows / PowerShell)

1. Install .NET SDK 8.0 or later:
   - Download: https://dotnet.microsoft.com/download
2. Verify installation:
   ```powershell
   dotnet --version
   # expect: 8.0.x or later
   ```
3. Clone or open this repo in VS Code (or use File Explorer):
   ```powershell
   cd d:\
   git clone <your-repo-url> go_assigment_2
   cd go_assigment_2\fsharp-samples\src
   ```
4. Restore and run:
   ```powershell
   dotnet restore
   dotnet run --project FSharpSamples.fsproj
   ```

## Expected output (trimmed)

When you run the project you'll see clearly separated sections per task. Example:

=== F# Samples: Tasks 1-9 ===

--- Task 1: F# Syntax & Basics ---
Types: int, string, float
Tuple example: (1, "one")
Record: { Name = "Alice"; Age = 30 }

--- Task 2: Control Flow ---
Grading: Excellent
Loop example: 1 2 3 4 5

--- Task 3: Functions ---
greet: Hello, F#
fibonacci(6) = 8
addFive 10 = 15

... (other tasks follow similarly, each with a header)

All tasks completed.

## Screenshots


![alt text](screenshots/image_1.png)
![alt text](screenshots/image_2.png)
![alt text](screenshots/image_3.png)



## Summary of functional vs OOP features used

Functional features:
- First-class functions, higher-order functions, currying, immutability, pattern matching, discriminated unions, sequences, lists, maps.

OOP/.NET interop:
- Defining and instantiating classes and interfaces, using .NET libraries (System.*, ADO.NET, MongoDB driver), object expressions for quick interface implementations.

---

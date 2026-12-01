# C# Implementation

This directory contains C# implementations of AdventOfCode, LeetCode, and HackerRank.

## Structure

```
csharp/
├── AdventOfCode/                AdventOfCode solution project
│   ├── AdventOfCode.csproj
│   ├── ChallengeNameAttribute.cs
│   ├── ScreenText.cs
│   ├── Y2015/
│   │   ├── Challenges/          Solver classes + input files
│   │   └── Year2015Tests.cs     Consolidated year tests
│   ├── Y2016/
│   │   ├── Challenges/
│   │   └── Year2016Tests.cs
│   ├── ...
├── HackerRank/                  HackerRank solution project
│   ├── HackerRank.csproj
│   ├── ProblemSolving/
│   └── SoftwareEngineerPrepKit/
├── LeetCode/                    LeetCode solution project
│   ├── LeetCode.csproj
│   └── Problems/
├── Coding-Challenges.sln        Visual Studio solution
├── Directory.Build.props        Centralized build settings
├── global.json                  .NET SDK version pinning
└── README.md                    This file
```

## Prerequisites

- .NET SDK 10.0 or later
- Linux, macOS, or Windows

## Build

```bash
dotnet build csharp/Coding-Challenges.sln
```

## Run

### AdventOfCode

```bash
dotnet run --project csharp/AdventOfCode -- --year 2024 --day 1
```

### AdventOfCode Tests (Single Year)

```bash
dotnet test csharp/AdventOfCode/AdventOfCode.csproj --filter FullyQualifiedName~Year2015Tests
```

### LeetCode

```bash
dotnet run --project csharp/LeetCode -- --problem AddTwoNumbers
```

### HackerRank

```bash
dotnet run --project csharp/HackerRank -- --problem ProblemName
```

## Architecture

- Each platform is a separate C# project under `csharp/`
- `Directory.Build.props` centralizes build settings for all C# projects
- `Coding-Challenges.sln` ties the projects together for IDE and CLI use
- AdventOfCode solutions are organized by year using `Y####/Challenges` solver folders
- AdventOfCode test coverage is consolidated by year in `Year####Tests.cs` files
- LeetCode and HackerRank solutions live in their respective project folders

## Notes

- AdventOfCode challenge input files are named to match solver class names and copied to output at build/test time
- Source files are grouped by year for AdventOfCode and by problem area for LeetCode/HackerRank

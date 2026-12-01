# Coding Challenges

This repository contains coding challenge solutions across multiple platforms and languages.

## Purpose

This repo is organized to:

- Collect algorithmic problem solutions for AdventOfCode, LeetCode, and HackerRank
- Keep implementations in multiple languages
- Preserve a consistent project organization across those languages
- Support Go and Rust implementations

## Repository Structure

```
coding-challenges/
├── csharp/
│   ├── AdventOfCode/             C# AdventOfCode solution project
│   │   ├── Y2015/                Year 2015 challenges + inputs
│   │   ├── Y2016/                Year 2016 challenges + inputs
│   │   └── ...
│   ├── HackerRank/               C# HackerRank solution project
│   ├── LeetCode/                 C# LeetCode solution project
│   ├── Coding-Challenges.sln     .NET solution file
│   ├── Directory.Build.props     Centralized C# build configuration
│   ├── global.json               .NET SDK version pinning
│   └── README.md                 C# implementation overview
├── cpp/
│   ├── CMakeLists.txt            CMake build definition
│   ├── include/                  Shared C++ headers
│   ├── src/                      C++ runner source files
│   └── README.md                 C++ implementation overview
├── go/                          Go implementation
│   ├── AdventOfCode/            Go AdventOfCode solution project
│   │   ├── go.mod               Go module definition
│   │   ├── Y2026/               Year 2026 challenges + inputs
│   │   │   ├── day01/           Day 1 solution package
│   │   │   └── ...
│   │   └── README.md            Go implementation overview
│   └── README.md                Go implementation overview
├── rust/                        Rust implementation placeholder
│   └── README.md
├── LICENSE                      Repository license
└── README.md                    This file
```

## Quick Start

### C# - AdventOfCode

```bash
dotnet run --project csharp/AdventOfCode -- --year 2024 --day 1
```

### C# - LeetCode

```bash
dotnet run --project csharp/LeetCode -- --problem AddTwoNumbers
```

### C# - HackerRank

```bash
dotnet run --project csharp/HackerRank -- --problem ProblemName
```

### C++

```bash
cmake -S cpp -B cpp/cmake-build-debug
cmake --build cpp/cmake-build-debug
./cpp/cmake-build-debug/bin/AdventOfCode --year 2024 --day 1
```

### Go - AdventOfCode

```bash
cd go/AdventOfCode
go test ./Y2026/day01/
```

## Languages

- **C#**: Implemented and available under `csharp/`
- **C++**: Implemented and available under `cpp/`
- **Go**: Implemented and available under `go/AdventOfCode/`
- **Rust**: Placeholder directory with planned implementation

## Notes

- C# projects are organized as separate solution projects under `csharp/`
- C++ uses a CMake-based runner structure in `cpp/`
- Go uses a standard module layout under `go/AdventOfCode/` with each day
  as its own package under `Y####/dayNN/`
- `rust/` currently contains planned placeholder documentation only
- AdventOfCode C# solutions are currently organized around `Y####/Challenges`
  plus consolidated `Year####Tests`
- AdventOfCode challenge inputs are copied to output via patterns in
  `csharp/AdventOfCode/AdventOfCode.csproj`
- Go AdventOfCode inputs are read directly from `input.txt` in each day's
  package directory

## License

See `LICENSE` for details.

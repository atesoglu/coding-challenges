# Coding Challenges - Multi-Language Repository

This repository contains coding challenge solutions across multiple platforms and languages.

## About This Repository

This repository was reorganized into a fresh, single-commit history to consolidate a previously long and verbose commit history. All existing source code and project files were preserved across C++, C#, Go, and Rust, along with the LICENSE, README.md, and .gitignore.

## Purpose

This repo is organized to:

- Collect algorithmic problem solutions for AdventOfCode, LeetCode, and HackerRank
- Keep implementations in multiple languages
- Preserve a consistent project organization across those languages
- Support future Go and Rust implementations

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
├── go/                          Go implementation placeholder
│   └── README.md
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

## Languages

- **C#**: Implemented and available under `csharp/`
- **C++**: Implemented and available under `cpp/`
- **Go**: Placeholder directory with planned implementation
- **Rust**: Placeholder directory with planned implementation

## Notes

- C# projects are organized as separate solution projects under `csharp/`
- C++ uses a CMake-based runner structure in `cpp/`
- `go/` and `rust/` currently contain planned placeholder documentation only
- AdventOfCode C# solutions are currently organized around `Y####/Challenges` plus consolidated `Year####Tests`
- AdventOfCode challenge inputs are copied to output via patterns in `csharp/AdventOfCode/AdventOfCode.csproj`

## License

See `LICENSE` for details.

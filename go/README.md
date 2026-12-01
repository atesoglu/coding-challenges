# Go Implementation

This directory contains Go implementations of Advent of Code solutions.

## Structure

```
go/AdventOfCode/
├── go.mod                  Go module definition
├── Y2026/
│   ├── day01/
│   │   ├── day01.go        Solution logic (PartOne, PartTwo)
│   │   ├── day01_test.go   Tests verifying against expected answers
│   │   └── input.txt       Puzzle input (download from adventofcode.com)
│   └── ...
└── README.md               This file
```

Each year lives under `Y####/`, and each day is its own package under `dayNN/`
containing the solution, tests, and input file — mirroring the C# project
layout under `csharp/AdventOfCode/Y####/`.

## Prerequisites

- Go 1.21 or later (tested with Go 1.27)

## Build and Test

Run all tests for a specific day:

```bash
cd go/AdventOfCode
go test ./Y2026/day01/
```

Run all tests across all days:

```bash
go test ./...
```

Run a specific day's solution:

```bash
go run ./Y2026/day01/
```

## Adding a New Day

1. Create a new package under `Y2026/dayNN/`
2. Add `dayNN.go` with `PartOne` and `PartTwo` functions
3. Add `dayNN_test.go` with tests and expected answers
4. Add `input.txt` with your puzzle input from adventofcode.com

## Notes

- Go module path: `github.com/atesoglu/coding-challenges/go/AdventOfCode`
- Input files are not committed with real puzzle data — download them from
  adventofcode.com and place them in the corresponding `dayNN/` folder.

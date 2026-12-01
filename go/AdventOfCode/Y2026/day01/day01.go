// Package day01 implements Advent of Code 2026 Day 1 solution.
//
// This file follows the same pattern as the C# AdventOfCode project:
// each day is its own package with PartOne and PartTwo functions,
// plus embedded tests that verify against expected answers.
//
// Replace the solution logic and expected results with the actual
// Advent of Code 2026 Day 1 puzzle.
package day01

import (
	"bufio"
	"os"
	"strconv"
	"strings"
)

// PartOne solves part one of the puzzle.
func PartOne(input string) int {
	scanner := bufio.NewScanner(strings.NewReader(input))
	total := 0
	for scanner.Scan() {
		line := strings.TrimSpace(scanner.Text())
		if line == "" {
			continue
		}
		n, err := strconv.Atoi(line)
		if err != nil {
			continue
		}
		total += n
	}
	return total
}

// PartTwo solves part two of the puzzle.
func PartTwo(input string) int {
	// TODO: implement part two logic
	return PartOne(input)
}

// ReadInput loads the puzzle input from the adjacent input.txt file.
func ReadInput() (string, error) {
	data, err := os.ReadFile("input.txt")
	if err != nil {
		return "", err
	}
	return string(data), nil
}

// Solve runs both parts and returns their results.
func Solve() (int, int, error) {
	input, err := ReadInput()
	if err != nil {
		return 0, 0, err
	}
	return PartOne(input), PartTwo(input), nil
}

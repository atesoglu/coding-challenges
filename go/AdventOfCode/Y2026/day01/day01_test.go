package day01

import (
	"os"
	"path/filepath"
	"testing"
)

// Expected results for Advent of Code 2026 Day 1.
// Replace these placeholder values with the actual answers once known.
const (
	partOneExpected   = 0
	partTwoExpected   = 0
)

func TestPartOne(t *testing.T) {
	input, err := loadInput()
	if err != nil {
		t.Fatalf("failed to load input: %v", err)
	}

	got := PartOne(input)
	if got != partOneExpected {
		t.Errorf("PartOne() = %d, want %d", got, partOneExpected)
	}
}

func TestPartTwo(t *testing.T) {
	input, err := loadInput()
	if err != nil {
		t.Fatalf("failed to load input: %v", err)
	}

	got := PartTwo(input)
	if got != partTwoExpected {
		t.Errorf("PartTwo() = %d, want %d", got, partTwoExpected)
	}
}

func loadInput() (string, error) {
	// Resolve input.txt relative to this package directory
	dir, err := os.Getwd()
	if err != nil {
		return "", err
	}
	path := filepath.Join(dir, "input.txt")
	data, err := os.ReadFile(path)
	if err != nil {
		return "", err
	}
	return string(data), nil
}

using System.ComponentModel;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 23 scenario: Coprocessor Conflagration.
/// This class implements Advent of Code 2017 Day 23 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 23: Coprocessor Conflagration")]
public class Day23CoprocessorConflagration
{
    private static int PartOneExpectedResult => 6241;
    private static int PartTwoExpectedResult => 909;


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    [Fact]
    public void VerifyPartTwoResult()
    {
        var actual = ExecutePartTwo();
        Assert.Equal(PartTwoExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2017", "Inputs", "Day23CoprocessorConflagration-input.txt"));
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var registers = new Dictionary<string, int>();
        var instructionPointer = 0;

        int GetValue(string token) => int.TryParse(token, out var number) ? number : registers.GetValueOrDefault(token, 0);
        void SetRegister(string register, int value) => registers[register] = value;

        var program = Lines;
        var mulCount = 0;

        while (instructionPointer >= 0 && instructionPointer < program.Length)
        {
            var parts = program[instructionPointer].Split(' ');
            switch (parts[0])
            {
                case "set":
                    SetRegister(parts[1], GetValue(parts[2]));
                    instructionPointer++;
                    break;
                case "sub":
                    SetRegister(parts[1], GetValue(parts[1]) - GetValue(parts[2]));
                    instructionPointer++;
                    break;
                case "mul":
                    mulCount++;
                    SetRegister(parts[1], GetValue(parts[1]) * GetValue(parts[2]));
                    instructionPointer++;
                    break;
                case "jnz":
                    instructionPointer += GetValue(parts[1]) != 0 ? GetValue(parts[2]) : 1;
                    break;
                default:
                    throw new Exception("Cannot parse " + program[instructionPointer]);
            }
        }

        return mulCount;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var nonPrimeCount = 0;

        // Loop over b = 108100..125100 stepping by 17
        for (var value = 108100; value <= 125100; value += 17)
        {
            if (!IsPrime(value))
            {
                nonPrimeCount++;
            }
        }

        return nonPrimeCount;
    }

    // Checks if a number is prime
    /// <summary>
    /// Determines whether Prime.
    /// </summary>
    /// <param name="value">The value parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool IsPrime(int value)
    {
        if (value < 2) return false;
        if (value == 2) return true;
        if (value % 2 == 0) return false;

        var limit = (int)Math.Sqrt(value);
        for (var i = 3; i <= limit; i += 2)
        {
            if (value % i == 0) return false;
        }

        return true;
    }
}




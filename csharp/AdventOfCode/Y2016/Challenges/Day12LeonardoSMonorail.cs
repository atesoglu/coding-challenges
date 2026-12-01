using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 12 scenario: Leonardo S Monorail.
/// This class implements Advent of Code 2016 Day 12 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 12: Leonardo S Monorail")]
public class Day12LeonardoSMonorail
{
    private static int PartOneExpectedResult => 318009;
    private static int PartTwoExpectedResult => 9227663;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2016", "Inputs", "Day12LeonardoSMonorail-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = ExecuteBootSequence(0);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = ExecuteBootSequence(1);
        return output;
    }


    /// <param name="initialIgnitionKey">The initial value for register 'c', representing the ignition key.</param>
    /// <returns>The value left in register 'a' after execution (the monorail password).</returns>
    private static int ExecuteBootSequence(int initialIgnitionKey)
    {
        // Registers are named with single letters, and register 'c' may be initialized to the ignition key.
        var registers = new Dictionary<string, int> { ["c"] = initialIgnitionKey };
        var instructionPointer = 0;

        while (instructionPointer >= 0 && instructionPointer < Lines.Length)
        {
            var instructionParts = Lines[instructionPointer].Split(' ');
            var operation = instructionParts[0];

            switch (operation)
            {
                case "cpy": // copy value x into register y
                    registers[instructionParts[2]] = GetValue(instructionParts[1]);
                    instructionPointer++;
                    break;

                case "inc": // increment register x by 1
                    registers[instructionParts[1]] = GetValue(instructionParts[1]) + 1;
                    instructionPointer++;
                    break;

                case "dec": // decrement register x by 1
                    registers[instructionParts[1]] = GetValue(instructionParts[1]) - 1;
                    instructionPointer++;
                    break;

                case "jnz": // jump relative offset if x is not zero
                    instructionPointer += GetValue(instructionParts[1]) != 0 ? GetValue(instructionParts[2]) : 1;
                    break;

                default:
                    throw new InvalidOperationException($"Unknown assembunny instruction: {Lines[instructionPointer]}");
            }
        }

        // The password is the final value in register 'a'
        return registers.GetValueOrDefault("a");

        // Helper: fetch the integer value from either a literal or a register
        int GetValue(string token) => int.TryParse(token, out var number) ? number : registers.GetValueOrDefault(token);
    }
}




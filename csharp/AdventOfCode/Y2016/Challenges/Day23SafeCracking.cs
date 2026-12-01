using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 23 scenario: Safe Cracking.
/// This class implements Advent of Code 2016 Day 23 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 23: Safe Cracking")]
public class Day23SafeCracking
{
    private static int PartOneExpectedResult => 12703;
    private static int PartTwoExpectedResult => 479009263;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2016", "Inputs", "Day23SafeCracking-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = ExecuteSafeProgram(7);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = ExecuteSafeProgram(12);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Execute Safe Program.
    /// </summary>
    /// <param name="initialEggs">The initialEggs parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int ExecuteSafeProgram(int initialEggs)
    {
        var instructions = ParseProgram(PatchProgram(Lines));
        var registers = new Dictionary<string, int> { ["a"] = initialEggs };
        var instructionPointer = 0;

        while (instructionPointer >= 0 && instructionPointer < instructions.Length)
        {
            var parts = instructions[instructionPointer];
            var operation = parts[0];

            switch (operation)
            {
                case "cpy":
                    SetRegister(registers, parts[2], GetValue(registers, parts[1]));
                    instructionPointer++;
                    break;

                case "inc":
                    SetRegister(registers, parts[1], GetValue(registers, parts[1]) + 1);
                    instructionPointer++;
                    break;

                case "dec":
                    SetRegister(registers, parts[1], GetValue(registers, parts[1]) - 1);
                    instructionPointer++;
                    break;

                case "mul":
                    SetRegister(registers, parts[2], GetValue(registers, parts[1]) * GetValue(registers, parts[2]));
                    instructionPointer++;
                    break;

                case "jnz":
                    instructionPointer += GetValue(registers, parts[1]) != 0 ? GetValue(registers, parts[2]) : 1;
                    break;

                case "tgl":
                    var targetIndex = instructionPointer + GetValue(registers, parts[1]);
                    if (targetIndex >= 0 && targetIndex < instructions.Length)
                    {
                        ToggleInstruction(instructions[targetIndex]);
                    }

                    instructionPointer++;
                    break;

                default:
                    throw new InvalidOperationException($"Unknown assembunny instruction: {string.Join(" ", parts)}");
            }
        }

        return registers.GetValueOrDefault("a");
    }

    // Helper: get value from register or literal
    /// <summary>
    /// Gets value.
    /// </summary>
    /// <param name="string">The string parameter.</param>
    /// <param name="registers">The registers parameter.</param>
    /// <param name="token">The token parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int GetValue(Dictionary<string, int> registers, string token) => int.TryParse(token, out var parsedNumber) ? parsedNumber : registers.GetValueOrDefault(token);

    // Helper: set register value
    /// <summary>
    /// Executes helper logic for Set Register.
    /// </summary>
    /// <param name="string">The string parameter.</param>
    /// <param name="registers">The registers parameter.</param>
    /// <param name="register">The register parameter.</param>
    /// <param name="value">The value parameter.</param>
    private static void SetRegister(Dictionary<string, int> registers, string register, int value)
    {
        if (!int.TryParse(register, out _))
            registers[register] = value;
    }

    // Helper: toggle assembunny instruction
    /// <summary>
    /// Executes helper logic for Toggle Instruction.
    /// </summary>
    /// <param name="instruction">The instruction parameter.</param>
    private static void ToggleInstruction(string[] instruction)
    {
        instruction[0] = instruction[0] switch
        {
            "cpy" => "jnz",
            "inc" => "dec",
            "dec" => "inc",
            "jnz" => "cpy",
            "tgl" => "inc",
            _ => instruction[0]
        };
    }

    // Patch program to optimize multiplication
    /// <summary>
    /// Executes helper logic for Patch Program.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>string[]</c>.</returns>
    private static string[] PatchProgram(string[] lines)
    {
        lines[5] = "cpy c a";
        lines[6] = "mul d a";
        lines[7] = "cpy 0 d";
        lines[8] = "cpy 0 c";
        return lines;
    }

    // Parse program into instructions
    /// <summary>
    /// Parses program.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>string[][]</c>.</returns>
    private static string[][] ParseProgram(string[] lines) => lines.Select(line => line.Split(' ')).ToArray();
}





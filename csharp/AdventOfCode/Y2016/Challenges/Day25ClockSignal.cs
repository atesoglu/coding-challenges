using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 25 scenario: Clock Signal.
/// This class implements Advent of Code 2016 Day 25 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 25: Clock Signal")]
public class Day25ClockSignal
{
    private static int PartOneExpectedResult => 196;


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2016", "Inputs", "Day25ClockSignal-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = FindLowestInputForClockSignal(Lines, signalLength: 100);
        return output;
    }

    /// <summary>
    /// Finds lowest Input For Clock Signal.
    /// </summary>
    /// <param name="program">The program parameter.</param>
    /// <param name="signalLength">The signalLength parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int FindLowestInputForClockSignal(string[] program, int signalLength)
    {
        for (var input = 0;; input++)
        {
            var expectedBit = 0;
            var matchedLength = 0;

            foreach (var actualBit in RunClockSignal(program, input).Take(signalLength))
            {
                if (actualBit != expectedBit)
                    break;

                expectedBit = 1 - expectedBit;
                matchedLength++;
            }

            if (matchedLength == signalLength)
                return input;
        }
    }

    /// <summary>
    /// Runs clock Signal.
    /// </summary>
    /// <param name="programLines">The programLines parameter.</param>
    /// <param name="initialA">The initialA parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> RunClockSignal(string[] programLines, int initialA)
    {
        var instructions = programLines.Select(line => line.Split(' ')).ToArray();
        var registers = new Dictionary<string, int> { ["a"] = initialA };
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

                case "jnz":
                    instructionPointer += GetValue(registers, parts[1]) != 0 ? GetValue(registers, parts[2]) : 1;
                    break;

                case "out":
                    yield return GetValue(registers, parts[1]);
                    instructionPointer++;
                    break;

                default:
                    throw new InvalidOperationException($"Unknown assembunny instruction: {string.Join(" ", parts)}");
            }
        }
    }

    /// <summary>
    /// Gets value.
    /// </summary>
    /// <param name="string">The string parameter.</param>
    /// <param name="registers">The registers parameter.</param>
    /// <param name="token">The token parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int GetValue(Dictionary<string, int> registers, string token) => int.TryParse(token, out var parsedNumber) ? parsedNumber : registers.GetValueOrDefault(token);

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
}





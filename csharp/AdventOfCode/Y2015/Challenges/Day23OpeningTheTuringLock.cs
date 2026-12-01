using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 23 scenario: execute a simple register machine program with jump instructions.
/// Part 1 starts from default register values; Part 2 starts with register a initialized to 1.
/// </summary>
[DisplayName("Day 23: Opening the Turing Lock")]
public class Day23OpeningTheTuringLock
{
    private static long PartOneExpectedResult => 184;
    private static long PartTwoExpectedResult => 231;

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

    private static readonly string Input;

    static Day23OpeningTheTuringLock()
    {
        Input = File.ReadAllText(Path.Combine("Y2015", "Inputs", "Day23OpeningTheTuringLock-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Executes the program instructions for the "Part One" scenario, initializing the
    /// register 'a' with a value of 0. The instructions are processed using a virtual register
    /// machine that interprets and executes operations such as jumps and conditional logic.
    /// </summary>
    /// <returns>The final value of register 'b' after processing all instructions for Part One.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if an unknown instruction is encountered during execution.
    /// </exception>
    private static long ExecutePartOne()
    {
        return ExecuteInstructions(Input, initialA: 0);
    }

    /// <summary>
    /// Executes the program instructions for the "Part Two" scenario, initializing the
    /// register 'a' with a value of 1. The instructions are processed using a virtual register
    /// machine, which supports a variety of operations including jumps and conditional logic.
    /// </summary>
    /// <returns>The final value of register 'b' after processing all instructions for Part Two.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if an unknown instruction is encountered during execution.
    /// </exception>
    private static long ExecutePartTwo()
    {
        return ExecuteInstructions(Input, initialA: 1);
    }

    /// <summary>
    /// Executes a series of instructions on a virtual register machine, starting with
    /// the provided initial value for register 'a'.
    /// </summary>
    /// <param name="input">The set of instructions to execute, separated by newlines.</param>
    /// <param name="initialA">The initial value of register 'a'.</param>
    /// <returns>The final value of register 'b' after executing all instructions.</returns>
    /// <exception cref="InvalidOperationException">Thrown if an unknown instruction is encountered.</exception>
    private static long ExecuteInstructions(string input, long initialA)
    {
        var registers = new Dictionary<string, long>
        {
            ["a"] = initialA,
            ["b"] = 0
        };

        var instructions = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        long instructionPointer = 0;

        while (instructionPointer >= 0 && instructionPointer < instructions.Length)
        {
            var parts = instructions[instructionPointer].Replace(",", "").Split(' ');

            switch (parts[0])
            {
                case "hlf":
                    registers[parts[1]] /= 2;
                    instructionPointer++;
                    break;

                case "tpl":
                    registers[parts[1]] *= 3;
                    instructionPointer++;
                    break;

                case "inc":
                    registers[parts[1]]++;
                    instructionPointer++;
                    break;

                case "jmp":
                    instructionPointer += ReadRegister(parts[1], registers);
                    break;

                case "jie":
                    instructionPointer += ReadRegister(parts[1], registers) % 2 == 0 ? ReadRegister(parts[2], registers) : 1;
                    break;

                case "jio":
                    instructionPointer += ReadRegister(parts[1], registers) == 1 ? ReadRegister(parts[2], registers) : 1;
                    break;

                default:
                    throw new InvalidOperationException($"Unknown instruction: {instructions[instructionPointer]}");
            }
        }

        return registers["b"];
    }

    /// <summary>
    /// Reads the value of a register or parses a numeric literal.
    /// </summary>
    /// <param name="name">The name of the register or a string representing a numeric literal.</param>
    /// <param name="registers">A dictionary containing the current register values.</param>
    /// <returns>The numeric value of the register or the parsed literal. Returns 0 if the register is not found.</returns>
    private static long ReadRegister(string name, Dictionary<string, long>? registers)
    {
        return long.TryParse(name, out var value) ? value : registers.GetValueOrDefault(name, 0);
    }
}
using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 17 scenario: Chronospatial Computer.
/// This class implements Advent of Code 2024 Day 17 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 17: Chronospatial Computer")]
public class Day17ChronospatialComputer
{
    private static string PartOneExpectedResult => "6,0,6,3,0,2,3,1,6";
    private static long PartTwoExpectedResult => 236539226447469;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2024", "Inputs", "Day17ChronospatialComputer-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var (state, program) = ParseInput(Input);
        var output = string.Join(",", ExecuteProgram(state, program));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var (_, program) = ParseInput(Input);
        var output = FindValidRegisters(program, program).Min();
        return output;
    }


    private enum Opcode
    {
        Adv,
        Bxl,
        Bst,
        Jnz,
        Bxc,
        Out,
        Bdv,
        Cdv
    }

    /// <summary>
    /// Executes helper logic for Execute Program.
    /// </summary>
    /// <param name="state">The state parameter.</param>
    /// <param name="program">The program parameter.</param>
    /// <returns>Returns the computed value as <c>List<long></c>.</returns>
    private static List<long> ExecuteProgram(List<long> state, List<long> program)
    {
        var getOperand = (int operand) => operand < 4 ? operand : state[operand - 4];
        var output = new List<long>();
        for (var instructionPointer = 0; instructionPointer < program.Count; instructionPointer += 2)
        {
            switch ((Opcode)program[instructionPointer], (int)program[instructionPointer + 1])
            {
                case (Opcode.Adv, var operand): state[0] = state[0] >> (int)getOperand(operand); break;
                case (Opcode.Bdv, var operand): state[1] = state[0] >> (int)getOperand(operand); break;
                case (Opcode.Cdv, var operand): state[2] = state[0] >> (int)getOperand(operand); break;
                case (Opcode.Bxl, var operand): state[1] = state[1] ^ operand; break;
                case (Opcode.Bst, var operand): state[1] = getOperand(operand) % 8; break;
                case (Opcode.Jnz, var operand): instructionPointer = state[0] == 0 ? instructionPointer : operand - 2; break;
                case (Opcode.Bxc, var operand): state[1] = state[1] ^ state[2]; break;
                case (Opcode.Out, var operand): output.Add(getOperand(operand) % 8); break;
            }
        }

        return output;
    }

    /// <summary>
    /// Finds valid Registers.
    /// </summary>
    /// <param name="program">The program parameter.</param>
    /// <param name="expectedOutput">The expectedOutput parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> FindValidRegisters(List<long> program, List<long> expectedOutput)
    {
        if (!expectedOutput.Any())
        {
            yield return 0;
            yield break;
        }

        foreach (var highBits in FindValidRegisters(program, expectedOutput[1..]))
        {
            for (var lowBits = 0; lowBits < 8; lowBits++)
            {
                var registerA = highBits * 8 + lowBits;
                if (ExecuteProgram([registerA, 0, 0], program).SequenceEqual(expectedOutput))
                {
                    yield return registerA;
                }
            }
        }
    }

    /// <summary>
    /// Parses input.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(List<long> state, List<long> program)</c>.</returns>
    private static (List<long> state, List<long> program) ParseInput(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = input.Split("\n\n").Select(ParseNumbers).ToArray();
        return (blocks[0], blocks[1]);
    }

    /// <summary>
    /// Parses numbers.
    /// </summary>
    /// <param name="text">The text parameter.</param>
    /// <returns>Returns the computed value as <c>List<long></c>.</returns>
    private static List<long> ParseNumbers(string text) =>
        Regex.Matches(text, @"\d+", RegexOptions.Multiline)
            .Select(match => long.Parse(match.Value))
            .ToList();
}





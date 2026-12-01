using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 8 scenario: Handheld Halting.
/// This class implements Advent of Code 2020 Day 8 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 8: Handheld Halting")]
public class Day08HandheldHalting
{
    private static int PartOneExpectedResult => 1859;
    private static int PartTwoExpectedResult => 1235;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day08HandheldHalting-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Run(Parse(Input)).acc;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Patches(Parse(Input))
            .Select(Run)
            .First(res => res.terminated).acc;
        return output;
    }


    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Stm[]</c>.</returns>
    private static Stm[] Parse(string input) =>
        input.Split("\n")
            .Select(line => line.Split(" "))
            .Select(parts => new Stm(parts[0], int.Parse(parts[1])))
            .ToArray();

    /// <summary>
    /// Executes helper logic for Patches.
    /// </summary>
    /// <param name="program">The program parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Stm[]></c>.</returns>
    private static IEnumerable<Stm[]> Patches(Stm[] program) =>
        Enumerable.Range(0, program.Length)
            .Where(line => program[line].Op != "acc")
            .Select(lineToPatch =>
                program.Select((stm, line) =>
                    line != lineToPatch ? stm :
                    stm.Op == "jmp" ? stm with { Op = "nop" } :
                    stm.Op == "nop" ? stm with { Op = "jmp" } :
                    throw new Exception()
                ).ToArray()
            );

    /// <summary>
    /// Runs this helper operation.
    /// </summary>
    /// <param name="program">The program parameter.</param>
    /// <returns>Returns the computed value as <c>(int acc, bool terminated)</c>.</returns>
    private static (int acc, bool terminated) Run(Stm[] program)
    {
        var (ip, acc, seen) = (0, 0, new HashSet<int>());

        while (true)
        {
            if (ip >= program.Length)
            {
                return (acc, true);
            }
            else if (seen.Contains(ip))
            {
                return (acc, false);
            }
            else
            {
                seen.Add(ip);
                var stm = program[ip];
                switch (stm.Op)
                {
                    case "nop": ip++; break;
                    case "acc":
                        ip++;
                        acc += stm.Arg;
                        break;
                    case "jmp": ip += stm.Arg; break;
                }

                ;
            }
        }
    }
}

internal record Stm(string Op, int Arg);





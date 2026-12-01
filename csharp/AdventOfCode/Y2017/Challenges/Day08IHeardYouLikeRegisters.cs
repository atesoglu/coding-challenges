using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 8 scenario: I Heard You Like Registers.
/// This class implements Advent of Code 2017 Day 8 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 8: I Heard You Like Registers")]
public class Day08IHeardYouLikeRegisters
{
    private static int PartOneExpectedResult => 5102;
    private static int PartTwoExpectedResult => 6056;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day08IHeardYouLikeRegisters-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Run(Input).lastMax;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Run(Input).runningMax;
        return output;
    }


    /// <summary>
    /// Runs this helper operation.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(int runningMax, int lastMax)</c>.</returns>
    private static (int runningMax, int lastMax) Run(string input)
    {
        var regs = new Dictionary<string, int>();
        var runningMax = 0;
        foreach (var line in input.Split('\n'))
        {
            //hsv inc 472 if hsv >= 4637
            var words = line.Split(' ');
            var (regDst, op, num, regCond, cond, condNum) = (words[0], words[1], int.Parse(words[2]), words[4], words[5], int.Parse(words[6]));
            if (!regs.ContainsKey(regDst))
            {
                regs[regDst] = 0;
            }

            if (!regs.ContainsKey(regCond))
            {
                regs[regCond] = 0;
            }

            var conditionHolds = cond switch
            {
                ">=" => regs[regCond] >= condNum,
                "<=" => regs[regCond] <= condNum,
                "==" => regs[regCond] == condNum,
                "!=" => regs[regCond] != condNum,
                ">" => regs[regCond] > condNum,
                "<" => regs[regCond] < condNum,
                _ => throw new NotImplementedException(cond)
            };
            if (conditionHolds)
            {
                regs[regDst] +=
                    op == "inc" ? num :
                    op == "dec" ? -num :
                    throw new NotImplementedException(op);
            }

            runningMax = Math.Max(runningMax, regs[regDst]);
        }

        return (runningMax, regs.Values.Max());
    }
}




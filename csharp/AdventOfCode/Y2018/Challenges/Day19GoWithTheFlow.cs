using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 19 scenario: Go With The Flow.
/// This class implements Advent of Code 2018 Day 19 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 19: Go With The Flow")]
public class Day19GoWithTheFlow
{
    private static int PartOneExpectedResult => 1344;


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static string _input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day19GoWithTheFlow-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
// Normalize line endings to just "\n"
        _input = _input.Replace("\r\n", "\n").TrimEnd();

        var ip = 0;
        var ipReg = int.Parse(_input.Split("\n").First().Substring("#ip ".Length));
        var prg = _input.Split("\n").Skip(1).ToArray();
        var regs = new int[6];
        while (ip >= 0 && ip < prg.Length)
        {
            var args = prg[ip].Split(" ");
            regs[ipReg] = ip;
            regs = Step(regs, args[0], args.Skip(1).Select(int.Parse).ToArray());
            ip = regs[ipReg];
            ip++;
        }

        var output = regs[0];
        return output;
    }

    [Fact]
    public void PartTwo()
    {
        _input = NormalizeInput(_input);

        var ipReg = int.Parse(_input.Split("\n").First().Substring("#ip ".Length));
        var prg = _input.Split("\n").Skip(1).ToArray();
        var regs = new int[6];
        regs[0] = 1; // <-- Important: Part 2 starts with register 0 = 1
        var ip = 0;

        // Run until setup phase finishes (before the long divisor loop)
        var safety = 1000; // should be enough to build the target number
        while (ip >= 0 && ip < prg.Length && safety-- > 0)
        {
            var args = prg[ip].Split(" ");
            regs[ipReg] = ip;
            regs = Step(regs, args[0], args.Skip(1).Select(int.Parse).ToArray());
            ip = regs[ipReg];
            ip++;
        }

        // Now regs[4] holds the large target number
        var target = regs[4];

        // Compute sum of divisors of target
        var r0 = 0;
        for (var x = 1; x <= target; x++)
        {
            if (target % x == 0)
                r0 += x;
        }

        var output = r0;

        Assert.Equal(16078144, output); // Adjust if AoC gives you a different answer
    }


    /// <summary>
    /// Executes helper logic for Step.
    /// </summary>
    /// <param name="regs">The regs parameter.</param>
    /// <param name="op">The op parameter.</param>
    /// <param name="stm">The stm parameter.</param>
    /// <returns>Returns the computed value as <c>int[]</c>.</returns>
    private static int[] Step(int[] regs, string op, int[] stm)
    {
        // No need to clone array
        regs[stm[2]] = op switch
        {
            "addr" => regs[stm[0]] + regs[stm[1]],
            "addi" => regs[stm[0]] + stm[1],
            "mulr" => regs[stm[0]] * regs[stm[1]],
            "muli" => regs[stm[0]] * stm[1],
            "banr" => regs[stm[0]] & regs[stm[1]],
            "bani" => regs[stm[0]] & stm[1],
            "borr" => regs[stm[0]] | regs[stm[1]],
            "bori" => regs[stm[0]] | stm[1],
            "setr" => regs[stm[0]],
            "seti" => stm[0],
            "gtir" => stm[0] > regs[stm[1]] ? 1 : 0,
            "gtri" => regs[stm[0]] > stm[1] ? 1 : 0,
            "gtrr" => regs[stm[0]] > regs[stm[1]] ? 1 : 0,
            "eqir" => stm[0] == regs[stm[1]] ? 1 : 0,
            "eqri" => regs[stm[0]] == stm[1] ? 1 : 0,
            "eqrr" => regs[stm[0]] == regs[stm[1]] ? 1 : 0,
            _ => throw new ArgumentException()
        };
        return regs;
    }

    private static string NormalizeInput(string input) => input.Replace("\r\n", "\n").TrimEnd();
}





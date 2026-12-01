using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 16 scenario: Chronal Classification.
/// This class implements Advent of Code 2018 Day 16 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 16: Chronal Classification")]
public class Day16ChronalClassification
{
    private static int PartOneExpectedResult => 646;
    private static int PartTwoExpectedResult => 681;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day16ChronalClassification-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var res = 0;
        var (testCases, prg) = Parse(Input);
        foreach (var testCase in testCases)
        {
            var match = 0;
            for (var i = 0; i < 16; i++)
            {
                testCase.Stm[0] = i;
                var regsActual = Step(testCase.RegsBefore, testCase.Stm);
                if (Enumerable.Range(0, 4).All(ireg => regsActual[ireg] == testCase.RegsAfter[ireg]))
                {
                    match++;
                }
            }

            if (match >= 3)
            {
                res++;
            }
        }

        var output = res;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var constraints = Enumerable.Range(0, 16).ToDictionary(i => i, i => Enumerable.Range(0, 16).ToList());
        var (testCases, prg) = Parse(Input);
        foreach (var testCase in testCases)
        {
            var op = testCase.Stm[0];
            var oldMapping = constraints[op];
            var newMapping = new List<int>();
            foreach (var i in oldMapping)
            {
                testCase.Stm[0] = i;
                var regsActual = Step(testCase.RegsBefore, testCase.Stm);
                if (Enumerable.Range(0, 4).All(ireg => regsActual[ireg] == testCase.RegsAfter[ireg]))
                {
                    newMapping.Add(i);
                }
            }

            constraints[op] = newMapping;
        }

        var mapping = WorkOutMapping(constraints, new bool[16], new Dictionary<int, int>());
        var regs = new int[4];
        foreach (var stm in prg)
        {
            stm[0] = mapping[stm[0]];
            regs = Step(regs, stm);
        }

        var output = regs[0];
        return output;
    }

    /// <summary>
    /// Executes helper logic for Work Out Mapping.
    /// </summary>
    /// <param name="int">The int parameter.</param>
    /// <param name="constaints">The constaints parameter.</param>
    /// <param name="used">The used parameter.</param>
    /// <param name="int">The int parameter.</param>
    /// <param name="res">The res parameter.</param>
    /// <returns>Returns the computed value as <c>Dictionary<int, int></c>.</returns>
    private static Dictionary<int, int> WorkOutMapping(Dictionary<int, List<int>> constaints, bool[] used, Dictionary<int, int> res)
    {
        var op = res.Count;
        if (op == 16)
        {
            return res;
        }

        foreach (var i in constaints[op])
        {
            if (!used[i])
            {
                used[i] = true;
                res[op] = i;
                var x = WorkOutMapping(constaints, used, res);
                if (x != null)
                {
                    return x;
                }

                res.Remove(op);
                used[i] = false;
            }
        }

        return null;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(List<TestCase> testCases, List<int[]> prg)</c>.</returns>
    private static (List<TestCase> testCases, List<int[]> prg) Parse(string input)
    {
        var lines = input.Split("\n").ToList();
        var iline = 0;

        var testCases = new List<TestCase>();
        while (Ints(@"Before: \[(\d+), (\d+), (\d+), (\d+)\]", out var regsBefore))
        {
            Ints(@"(\d+) (\d+) (\d+) (\d+)", out var stm);
            Ints(@"After:  \[(\d+), (\d+), (\d+), (\d+)\]", out var regsAfter);
            iline++;
            testCases.Add(new TestCase() { RegsBefore = regsBefore, RegsAfter = regsAfter, Stm = stm });
        }

        iline++;
        iline++;
        var prg = new List<int[]>();
        while (Ints(@"(\d+) (\d+) (\d+) (\d+)", out var stm))
        {
            prg.Add(stm);
        }

        bool Ints(string pattern, out int[] r)
        {
            r = null;
            if (iline >= lines.Count)
            {
                return false;
            }

            var match = Regex.Match(lines[iline], pattern);
            if (match.Success)
            {
                iline++;
                r = match.Groups.Values.Skip(1).Select(x => int.Parse(x.Value)).ToArray();
            }

            return match.Success;
        }

        return (testCases, prg);
    }

    /// <summary>
    /// Executes helper logic for Step.
    /// </summary>
    /// <param name="regs">The regs parameter.</param>
    /// <param name="stm">The stm parameter.</param>
    /// <returns>Returns the computed value as <c>int[]</c>.</returns>
    private static int[] Step(int[] regs, int[] stm)
    {
        regs = regs.ToArray();
        regs[stm[3]] = stm[0] switch
        {
            0 => regs[stm[1]] + regs[stm[2]],
            1 => regs[stm[1]] + stm[2],
            2 => regs[stm[1]] * regs[stm[2]],
            3 => regs[stm[1]] * stm[2],
            4 => regs[stm[1]] & regs[stm[2]],
            5 => regs[stm[1]] & stm[2],
            6 => regs[stm[1]] | regs[stm[2]],
            7 => regs[stm[1]] | stm[2],
            8 => regs[stm[1]],
            9 => stm[1],
            10 => stm[1] > regs[stm[2]] ? 1 : 0,
            11 => regs[stm[1]] > stm[2] ? 1 : 0,
            12 => regs[stm[1]] > regs[stm[2]] ? 1 : 0,
            13 => stm[1] == regs[stm[2]] ? 1 : 0,
            14 => regs[stm[1]] == stm[2] ? 1 : 0,
            15 => regs[stm[1]] == regs[stm[2]] ? 1 : 0,
            _ => throw new ArgumentException()
        };
        return regs;
    }
}

internal class TestCase
{
    public int[] RegsBefore;
    public int[] RegsAfter;
    public int[] Stm;
}





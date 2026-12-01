using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 7 scenario: Amplification Circuit.
/// This class implements Advent of Code 2019 Day 7 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 7: Amplification Circuit")]
public class Day07AmplificationCircuit
{
    private static int PartOneExpectedResult => 21760;
    private static int PartTwoExpectedResult => 69816958;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day07AmplificationCircuit-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, false, new[] { 0, 1, 2, 3, 4 });
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, true, new[] { 5, 6, 7, 8, 9 });
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="prg">The prg parameter.</param>
    /// <param name="loop">The loop parameter.</param>
    /// <param name="prgids">The prgids parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string prg, bool loop, int[] prgids)
    {
        var amps = Enumerable.Range(0, 5).Select(x => new IntCodeMachine(prg)).ToArray();
        var max = 0L;

        foreach (var perm in Permutations(prgids))
        {
            max = Math.Max(max, ExecAmps(amps, perm, loop));
        }

        return max;
    }

    /// <summary>
    /// Executes helper logic for Exec Amps.
    /// </summary>
    /// <param name="amps">The amps parameter.</param>
    /// <param name="prgid">The prgid parameter.</param>
    /// <param name="loop">The loop parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long ExecAmps(IntCodeMachine[] amps, int[] prgid, bool loop)
    {
        for (var i = 0; i < amps.Length; i++)
        {
            amps[i].Reset();
            amps[i].Input.Enqueue(prgid[i]);
        }

        var data = new[] { 0L };

        while (true)
        {
            for (var i = 0; i < amps.Length; i++)
            {
                data = amps[i].Run(data).ToArray();
            }

            if (amps.All(amp => amp.Halted()))
            {
                return data.Last();
            }

            if (!loop)
            {
                data = new long[0];
            }
        }
    }

    private static IEnumerable<T[]> Permutations<T>(T[] rgt)
    {
        IEnumerable<T[]> PermutationsRec(int i)
        {
            if (i == rgt.Length)
            {
                yield return rgt.ToArray();
            }

            for (var j = i; j < rgt.Length; j++)
            {
                (rgt[i], rgt[j]) = (rgt[j], rgt[i]);
                foreach (var perm in PermutationsRec(i + 1))
                {
                    yield return perm;
                }

                (rgt[i], rgt[j]) = (rgt[j], rgt[i]);
            }
        }

        return PermutationsRec(0);
    }
}





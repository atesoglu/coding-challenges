using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 15 scenario: Timing Is Everything.
/// This class implements Advent of Code 2016 Day 15 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 15: Timing Is Everything")]
public class Day15TimingIsEverything
{
    private static int PartOneExpectedResult => 376777;
    private static int PartTwoExpectedResult => 3903937;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day15TimingIsEverything-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Iterate(Parse(Input)).First(candidate => candidate.isAligned).time;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Iterate(Parse(Input).Concat(new[] { (pos: 0, mod: 11) }).ToArray()).First(candidate => candidate.isAligned).time;
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(int pos, int mod)[]</c>.</returns>
    private static (int pos, int mod)[] Parse(string input) => (
        from line in input.Split('\n')
        let m = Regex.Match(line, @"Disc #\d has (\d+) positions; at time=0, it is at position (\d+).")
        select (pos: int.Parse(m.Groups[2].Value), mod: int.Parse(m.Groups[1].Value))
    ).ToArray();

    /// <summary>
    /// Executes helper logic for Iterate.
    /// </summary>
    /// <param name="pos">The pos parameter.</param>
    /// <param name="discs">The discs parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(int time, bool isAligned)></c>.</returns>
    private static IEnumerable<(int time, bool isAligned)> Iterate((int pos, int mod)[] discs)
    {
        for (var time = 0;; time++)
        {
            var isAligned = Enumerable.Range(0, discs.Length)
                .All(index => (discs[index].pos + time + index + 1) % discs[index].mod == 0);
            yield return (time, isAligned);
        }
    }
}





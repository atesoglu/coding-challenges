using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 20 scenario: Grove Positioning System.
/// This class implements Advent of Code 2022 Day 20 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 20: Grove Positioning System")]
public class Day20GrovePositioningSystem
{
    private static int PartOneExpectedResult => 7395;
    private static long PartTwoExpectedResult => 1640221678213;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day20GrovePositioningSystem-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = GetGrooveCoordinates(Mix(Parse(Input, 1)));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var data = Parse(Input, 811589153L);
        for (var i = 0; i < 10; i++)
        {
            data = Mix(data);
        }

        var output = GetGrooveCoordinates(data);
        return output;
    }


    private record Data(int Idx, long Num);

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="multiplier">The multiplier parameter.</param>
    /// <returns>Returns the computed value as <c>List<Data></c>.</returns>
    private static List<Data> Parse(string input, long multiplier) =>
        input
            .Split("\n")
            .Select((line, idx) => new Data(idx, long.Parse(line) * multiplier))
            .ToList();

    /// <summary>
    /// Executes helper logic for Mix.
    /// </summary>
    /// <param name="numsWithIdx">The numsWithIdx parameter.</param>
    /// <returns>Returns the computed value as <c>List<Data></c>.</returns>
    private static List<Data> Mix(List<Data> numsWithIdx)
    {
        var mod = numsWithIdx.Count - 1;
        for (var idx = 0; idx < numsWithIdx.Count; idx++)
        {
            var srcIdx = numsWithIdx.FindIndex(x => x.Idx == idx);
            var num = numsWithIdx[srcIdx];

            var dstIdx = (srcIdx + num.Num) % mod;
            if (dstIdx < 0)
            {
                dstIdx += mod;
            }

            numsWithIdx.RemoveAt(srcIdx);
            numsWithIdx.Insert((int)dstIdx, num);
        }

        return numsWithIdx;
    }

    /// <summary>
    /// Gets groove Coordinates.
    /// </summary>
    /// <param name="numsWithIdx">The numsWithIdx parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long GetGrooveCoordinates(List<Data> numsWithIdx)
    {
        var idx = numsWithIdx.FindIndex(x => x.Num == 0);
        return numsWithIdx[(idx + 1000) % numsWithIdx.Count].Num +
               numsWithIdx[(idx + 2000) % numsWithIdx.Count].Num +
               numsWithIdx[(idx + 3000) % numsWithIdx.Count].Num;
    }
}





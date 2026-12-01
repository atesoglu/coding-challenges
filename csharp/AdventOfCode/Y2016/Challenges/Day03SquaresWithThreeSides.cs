using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 3 scenario: Squares With Three Sides.
/// This class implements Advent of Code 2016 Day 3 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 3: Squares With Three Sides")]
public class Day03SquaresWithThreeSides
{
    private static int PartOneExpectedResult => 993;
    private static int PartTwoExpectedResult => 1849;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day03SquaresWithThreeSides-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = ValidTriangles(Parse(Input));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var tripplets = new List<IEnumerable<int>>();

        foreach (var lineT in Transpose(Parse(Input)))
        {
            IEnumerable<int> line = lineT;
            while (line.Any())
            {
                tripplets.Add(line.Take(3));
                line = line.Skip(3);
            }
        }

        var output = ValidTriangles(tripplets);
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>int[][]</c>.</returns>
    private static int[][] Parse(string input) => (
        from line in input.Split('\n')
        select Regex.Matches(line, @"\d+").Select(m => int.Parse(m.Value)).ToArray()
    ).ToArray();

    /// <summary>
    /// Executes helper logic for Valid Triangles.
    /// </summary>
    /// <param name="tripplets">The tripplets parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int ValidTriangles(IEnumerable<IEnumerable<int>> tripplets) =>
        tripplets.Count(tripplet =>
        {
            var nums = tripplet.OrderBy(x => x).ToArray();
            return nums[0] + nums[1] > nums[2];
        });

    /// <summary>
    /// Executes helper logic for Transpose.
    /// </summary>
    /// <param name="src">The src parameter.</param>
    /// <returns>Returns the computed value as <c>int[][]</c>.</returns>
    private static int[][] Transpose(int[][] src)
    {
        var crowDst = src[0].Length;
        var ccolDst = src.Length;
        var dst = new int[crowDst][];
        for (var irowDst = 0; irowDst < crowDst; irowDst++)
        {
            dst[irowDst] = new int[ccolDst];
            for (var icolDst = 0; icolDst < ccolDst; icolDst++)
            {
                dst[irowDst][icolDst] = src[icolDst][irowDst];
            }
        }

        return dst;
    }
}





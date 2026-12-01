using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 3 scenario: No Matter How You Slice It.
/// This class implements Advent of Code 2018 Day 3 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 3: No Matter How You Slice It")]
public class Day03NoMatterHowYouSliceIt
{
    private static int PartOneExpectedResult => 113576;
    private static int PartTwoExpectedResult => 825;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day03NoMatterHowYouSliceIt-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Decorate(Input).overlapArea;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Decorate(Input).intactId;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Decorate.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(int overlapArea, int intactId)</c>.</returns>
    private static (int overlapArea, int intactId) Decorate(string input)
    {
        // #1 @ 55,885: 22x10
        var parser = new Regex(@"(?<id>\d+) @ (?<x>\d+),(?<y>\d+): (?<width>\d+)x(?<height>\d+)");
        var mtx = new int[1000, 1000];

        var overlapArea = 0;

        var ids = new HashSet<int>();
        foreach (var line in input.Split("\n"))
        {
            var parts = parser.Match(line);
            var id = int.Parse(parts.Groups["id"].Value);
            var x = int.Parse(parts.Groups["x"].Value);
            var y = int.Parse(parts.Groups["y"].Value);
            var width = int.Parse(parts.Groups["width"].Value);
            var height = int.Parse(parts.Groups["height"].Value);

            ids.Add(id);

            for (var i = 0; i < width; i++)
            {
                for (var j = 0; j < height; j++)
                {
                    if (mtx[x + i, y + j] == 0)
                    {
                        mtx[x + i, y + j] = id;
                    }
                    else if (mtx[x + i, y + j] == -1)
                    {
                        ids.Remove(id);
                    }
                    else
                    {
                        ids.Remove(mtx[x + i, y + j]);
                        ids.Remove(id);
                        overlapArea++;

                        mtx[x + i, y + j] = -1;
                    }
                }
            }
        }

        return (overlapArea, ids.Single());
    }
}





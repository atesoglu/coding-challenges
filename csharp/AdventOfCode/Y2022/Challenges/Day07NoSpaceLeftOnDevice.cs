using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 7 scenario: No Space Left On Device.
/// This class implements Advent of Code 2022 Day 7 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 7: No Space Left On Device")]
public class Day07NoSpaceLeftOnDevice
{
    private static int PartOneExpectedResult => 1391690;
    private static int PartTwoExpectedResult => 5469168;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day07NoSpaceLeftOnDevice-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetDirectorySizes(Input).Where(size => size < 100000).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var directorySizes = GetDirectorySizes(Input);
        var freeSpace = 70000000 - directorySizes.Max();

        var output = directorySizes.Where(size => size + freeSpace >= 30000000).Min();
        return output;
    }

    /// <summary>
    /// Gets directory Sizes.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>List<int></c>.</returns>
    private static List<int> GetDirectorySizes(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var path = new Stack<string>();
        var sizes = new Dictionary<string, int>();
        foreach (var line in input.Split("\n"))
        {
            if (line == "$ cd ..")
            {
                path.Pop();
            }
            else if (line.StartsWith("$ cd"))
            {
                path.Push(string.Join("", path) + line.Split(" ")[2]);
            }
            else if (Regex.Match(line, @"\d+").Success)
            {
                var size = int.Parse(line.Split(" ")[0]);
                foreach (var dir in path)
                {
                    sizes[dir] = sizes.GetValueOrDefault(dir) + size;
                }
            }
        }

        return sizes.Values.ToList();
    }
}




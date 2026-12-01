using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 14 scenario: Chocolate Charts.
/// This class implements Advent of Code 2018 Day 14 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 14: Chocolate Charts")]
public class Day14ChocolateCharts
{
    private static string PartOneExpectedResult => "2688510125";
    private static int PartTwoExpectedResult => 20188250;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day14ChocolateCharts-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = Window(10).ElementAt(int.Parse(Input)).window;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Window(Input.Length).First(item => item.window == Input).index;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Window.
    /// </summary>
    /// <param name="windowSize">The windowSize parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(int index, string window)></c>.</returns>
    private static IEnumerable<(int index, string window)> Window(int windowSize)
    {
        var window = "";
        var index = 0;
        foreach (var score in Scores())
        {
            index++;
            window += score;
            if (window.Length > windowSize)
            {
                window = window.Substring(window.Length - windowSize);
            }

            if (window.Length == windowSize)
            {
                yield return (index - windowSize, window);
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Scores.
    /// </summary>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> Scores()
    {
        var scores = new List<int>();
        Func<int, int> add = (i) =>
        {
            scores.Add(i);
            return i;
        };

        var elf1 = 0;
        var elf2 = 1;

        yield return add(3);
        yield return add(7);

        while (true)
        {
            var sum = scores[elf1] + scores[elf2];
            if (sum >= 10)
            {
                yield return add(sum / 10);
            }

            yield return add(sum % 10);

            elf1 = (elf1 + scores[elf1] + 1) % scores.Count;
            elf2 = (elf2 + scores[elf2] + 1) % scores.Count;
        }
    }
}





using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 6 scenario: Memory Reallocation.
/// This class implements Advent of Code 2017 Day 6 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 6: Memory Reallocation")]
public class Day06MemoryReallocation
{
    private static int PartOneExpectedResult => 3156;
    private static int PartTwoExpectedResult => 1610;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day06MemoryReallocation-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetStepCount(Parse(Input));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var numbers = Parse(Input);
        GetStepCount(numbers);

        var output = GetStepCount(numbers);
        return output;
    }


    private static List<int> Parse(string input) => input.Split('\t').Select(int.Parse).ToList();

    /// <summary>
    /// Gets step Count.
    /// </summary>
    /// <param name="numbers">The numbers parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int GetStepCount(List<int> numbers)
    {
        var stepCount = 0;
        var seen = new HashSet<string>();
        while (true)
        {
            var key = string.Join(";", numbers.Select(x => x.ToString()));
            if (seen.Contains(key))
            {
                return stepCount;
            }

            seen.Add(key);
            Redistribute(numbers);
            stepCount++;
        }
    }

    /// <summary>
    /// Executes helper logic for Redistribute.
    /// </summary>
    /// <param name="numbers">The numbers parameter.</param>
    private static void Redistribute(List<int> numbers)
    {
        var max = numbers.Max();
        var i = numbers.IndexOf(max);
        numbers[i] = 0;
        while (max > 0)
        {
            i++;
            numbers[i % numbers.Count]++;
            max--;
        }
    }
}





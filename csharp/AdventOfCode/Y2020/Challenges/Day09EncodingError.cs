using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 9 scenario: Encoding Error.
/// This class implements Advent of Code 2020 Day 9 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 9: Encoding Error")]
public class Day09EncodingError
{
    private static long PartOneExpectedResult => 530627549L;
    private static long PartTwoExpectedResult => 77730285L;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day09EncodingError-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = SolvePartOne(Input);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = SolvePartTwo(Input);
        return output;
    }


    private static IEnumerable<int> Range(int min, int lim) => Enumerable.Range(min, lim - min);

    /// <summary>
    /// Executes helper logic for Solve Part One.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long SolvePartOne(string input)
    {
        var numbers = input.Split("\n").Select(long.Parse).ToArray();

        bool Mismatch(int i) => (
            from j in Range(i - 25, i)
            from k in Range(j + 1, i)
            select numbers[j] + numbers[k]
        ).All(sum => sum != numbers[i]);

        return numbers[Range(25, input.Length).First(Mismatch)];
    }

    /// <summary>
    /// Executes helper logic for Solve Part Two.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long SolvePartTwo(string input)
    {
        var targetValue = (long)SolvePartOne(input);
        var lines = input.Split("\n").Select(long.Parse).ToList();

        foreach (var j in Range(0, lines.Count))
        {
            var runningSum = lines[j];
            foreach (var k in Range(j + 1, lines.Count))
            {
                runningSum += lines[k];
                if (runningSum > targetValue)
                {
                    break;
                }
                else if (runningSum == targetValue)
                {
                    var range = lines.GetRange(j, k - j + 1);
                    return range.Min() + range.Max();
                }
            }
        }

        throw new Exception();
    }
}





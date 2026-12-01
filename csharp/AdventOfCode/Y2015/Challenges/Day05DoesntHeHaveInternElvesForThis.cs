using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 5 scenario: classify strings as nice or naughty using two different rule sets.
/// Part 1 checks vowels, doubled letters, and forbidden pairs; Part 2 checks repeating pairs and repeating letters with one character between.
/// </summary>
[DisplayName("Day 5: Doesn't He Have Intern-Elves For This?")]
public class Day05DoesntHeHaveInternElvesForThis
{
    private static int PartOneExpectedResult => 238;
    private static int PartTwoExpectedResult => 69;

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

    private static readonly IEnumerable<string> Lines;

    private static readonly HashSet<char> Vowels = ['a', 'e', 'i', 'o', 'u'];
    private static readonly string[] Forbidden = ["ab", "cd", "pq", "xy"];
    
    static Day05DoesntHeHaveInternElvesForThis()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day05DoesntHeHaveInternElvesForThis-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Executes the logic to solve the first part of the challenge
    /// "Day 5: Doesn't He Have Intern-Elves For This?" from the Advent of Code 2015.
    /// It processes a set of input strings to determine the number of "nice" strings
    /// based on specific criteria: at least three vowels, at least one letter appearing
    /// twice in a row, and no forbidden character pairs.
    /// </summary>
    /// <returns>The number of "nice" strings based on the defined criteria.</returns>
    private static int ExecutePartOne()
    {
        var output = 0;
        foreach (var line in Lines)
        {
            var vowelCount = line.Count(c => Vowels.Contains(c));
            var hasDouble = line.Where((t, i) => i > 0 && t == line[i - 1]).Any();
            var hasForbidden = Forbidden.Any(line.Contains);
            var isNice = vowelCount >= 3 && hasDouble && !hasForbidden;

            output += isNice ? 1 : 0;
        }

        return output;
    }

    /// <summary>
    /// Executes the logic to solve the second part of the challenge
    /// "Day 5: Doesn't He Have Intern-Elves For This?" from the Advent of Code 2015.
    /// It processes a set of input strings to determine the number of "nice" strings
    /// based on specific criteria: the presence of a pair of repeating characters
    /// without overlap and a character repeating with exactly one character in
    /// between.
    /// </summary>
    /// <returns>The number of "nice" strings based on the given criteria.</returns>
    private static int ExecutePartTwo()
    {
        var output = 0;
        foreach (var line in Lines)
        {
            var pairs = new Dictionary<string, int>();
            var hasPair = false;
            var repeats = false;

            for (var i = 0; i < line.Length - 1; i++)
            {
                var pair = line.Substring(i, 2);
                if (pairs.TryGetValue(pair, out var lastIndex))
                {
                    hasPair = i - lastIndex >= 2 || hasPair;
                }
                else
                {
                    pairs[pair] = i;
                }

                repeats = i < line.Length - 2 && line[i] == line[i + 2] || repeats;
            }

            var isNice = hasPair && repeats;

            output += isNice ? 1 : 0;
        }

        return output;
    }
}
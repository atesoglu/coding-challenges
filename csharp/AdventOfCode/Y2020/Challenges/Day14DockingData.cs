using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 14 scenario: Docking Data.
/// This class implements Advent of Code 2020 Day 14 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 14: Docking Data")]
public class Day14DockingData
{
    private static long PartOneExpectedResult => 10885823581193;
    private static long PartTwoExpectedResult => 3816594901962;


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

    private static string _input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day14DockingData-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
// Normalize line endings to just "\n"
        _input = _input.Replace("\r\n", "\n").TrimEnd();

        var mem = new Dictionary<long, long>();
        var orMask = 0L;
        var andMask = 0xffffffffffffffL;
        foreach (var line in _input.Split("\n"))
        {
            if (line.StartsWith("mask"))
            {
                var mask = line.Split(" = ")[1];
                andMask = Convert.ToInt64(mask.Replace("X", "1"), 2);
                orMask = Convert.ToInt64(mask.Replace("X", "0"), 2);
            }
            else
            {
                var num = Regex.Matches(line, "\\d+").Select(match => long.Parse(match.Value)).ToArray();
                mem[num[0]] = num[1] & andMask | orMask;
            }
        }

        var output = mem.Values.Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var mem = new Dictionary<long, long>();
        var mask = "";
        foreach (var line in _input.Split("\n"))
        {
            if (line.StartsWith("mask"))
            {
                mask = line.Split(" = ")[1];
            }
            else
            {
                var num = Regex.Matches(line, "\\d+").Select(match => long.Parse(match.Value)).ToArray();
                var (baseAddr, value) = (num[0], num[1]);
                foreach (var addr in Addresses(baseAddr, mask, 35))
                {
                    mem[addr] = value;
                }
            }
        }

        var output = mem.Values.Sum();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Addresses.
    /// </summary>
    /// <param name="baseAddr">The baseAddr parameter.</param>
    /// <param name="mask">The mask parameter.</param>
    /// <param name="i">The i parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> Addresses(long baseAddr, string mask, int i)
    {
        if (i == -1)
        {
            yield return 0;
        }
        else
        {
            foreach (var prefix in Addresses(baseAddr, mask, i - 1))
            {
                if (mask[i] == '0')
                {
                    yield return (prefix << 1) + ((baseAddr >> 35 - i) & 1);
                }
                else if (mask[i] == '1')
                {
                    yield return (prefix << 1) + 1;
                }
                else
                {
                    yield return prefix << 1;
                    yield return (prefix << 1) + 1;
                }
            }
        }
    }
}





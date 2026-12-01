using System.Collections.Immutable;
using System.ComponentModel;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using Rules = System.Collections.Generic.Dictionary<string, string>;
using Cube = System.Collections.Immutable.ImmutableArray<AdventOfCode.Y2023.Challenges.Day19Aplenty.Range>;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 19 scenario: Aplenty.
/// This class implements Advent of Code 2023 Day 19 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 19: Aplenty")]
public class Day19Aplenty
{
    private static int PartOneExpectedResult => 399284;

    private static BigInteger PartTwoExpectedResult => 121964982771486;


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

    private static string _input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day19Aplenty-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        _input = _input.Replace("\r\n", "\n").TrimEnd();

        var parts = _input.Split("\n\n");
        var rules = ParseRules(parts[0]);

        return ParseUnitCube(parts[1]).Where(cube => AcceptedVolume(rules, cube) == 1).Sum(cube => cube.Select(r => r.Begin).Sum());
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>BigInteger</c>.</returns>
    private static BigInteger ExecutePartTwo()
    {
        _input = _input.Replace("\r\n", "\n").TrimEnd();

        var parts = _input.Split("\n\n");
        var rules = ParseRules(parts[0]);
        var cube = Enumerable.Repeat(new Range(1, 4000), 4).ToImmutableArray();

        var output = AcceptedVolume(rules, cube);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Accepted Volume.
    /// </summary>
    /// <param name="rules">The rules parameter.</param>
    /// <param name="cube">The cube parameter.</param>
    /// <returns>Returns the computed value as <c>BigInteger</c>.</returns>
    private static BigInteger AcceptedVolume(Rules rules, Cube cube)
    {
        var queue = new Queue<(Cube cube, string state)>();
        queue.Enqueue((cube, "in"));

        BigInteger acceptedVolume = 0;
        while (queue.Any())
        {
            (cube, var state) = queue.Dequeue();
            if (cube.Any(coord => coord.End < coord.Begin))
            {
                continue; // cube is empty
            }
            else if (state == "R")
            {
                continue; // cube is rejected
            }
            else if (state == "A")
            {
                acceptedVolume += Volume(cube); // cube is accepted
            }
            else
            {
                foreach (var statement in rules[state].Split(","))
                {
                    var cond = TryParseCond(statement);
                    if (cond == null)
                    {
                        queue.Enqueue((cube, statement));
                    }
                    else if (cond.Op == '<')
                    {
                        var (cube1, cube2) = CutCube(cube, cond.Dim, cond.Num - 1);
                        queue.Enqueue((cube1, cond.State));
                        cube = cube2;
                    }
                    else if (cond?.Op == '>')
                    {
                        var (cube1, cube2) = CutCube(cube, cond.Dim, cond.Num);
                        cube = cube1;
                        queue.Enqueue((cube2, cond.State));
                    }
                }
            }
        }

        return acceptedVolume;
    }

    private static BigInteger Volume(Cube cube) => cube.Aggregate(BigInteger.One, (volume, range) => volume * (range.End - range.Begin + 1));

    // Cuts a cube along the specified dimension, other dimensions are unaffected.
    /// <summary>
    /// Executes helper logic for Cut Cube.
    /// </summary>
    /// <param name="cube">The cube parameter.</param>
    /// <param name="dim">The dim parameter.</param>
    /// <param name="num">The num parameter.</param>
    /// <returns>Returns the computed value as <c>(Cube lowerCube, Cube upperCube)</c>.</returns>
    private static (Cube lowerCube, Cube upperCube) CutCube(Cube cube, int dim, int num)
    {
        var r = cube[dim];
        return (
            cube.SetItem(dim, r with { End = Math.Min(num, r.End) }),
            cube.SetItem(dim, r with { Begin = Math.Max(r.Begin, num + 1) })
        );
    }

    private static Cond TryParseCond(string statement) => statement.Split('<', '>', ':') switch
    {
        ["x", var num, var state] => new Cond(0, statement[1], int.Parse(num), state),
        ["m", var num, var state] => new Cond(1, statement[1], int.Parse(num), state),
        ["a", var num, var state] => new Cond(2, statement[1], int.Parse(num), state),
        ["s", var num, var state] => new Cond(3, statement[1], int.Parse(num), state),
        _ => null
    };

    /// <summary>
    /// Parses rules.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Rules</c>.</returns>
    private static Rules ParseRules(string input)
    {
        input = input.Replace("\r\n", "\n").TrimEnd();

        return (
            from line in input.Split('\n')
            let parts = line.Split('{', '}')
            select new KeyValuePair<string, string>(parts[0], parts[1])
        ).ToDictionary();
    }

    private static IEnumerable<Cube> ParseUnitCube(string input) => input.Split('\n').Select(line => new { line, values = Regex.Matches(line, @"\d+").Select(match => int.Parse(match.Value)) }).Select(parsedLine => parsedLine.values.Select(value => new Range(value, value)).ToImmutableArray());

    internal record Range(int Begin, int End);

    private record Cond(int Dim, char Op, int Num, string State);
}





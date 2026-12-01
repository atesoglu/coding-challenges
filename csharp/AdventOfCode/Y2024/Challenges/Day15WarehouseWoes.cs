using System.Collections.Immutable;
using System.ComponentModel;
using System.Numerics;
using System.Text;
using Map = System.Collections.Immutable.IImmutableDictionary<System.Numerics.Complex, char>;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 15 scenario: Warehouse Woes.
/// This class implements Advent of Code 2024 Day 15 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 15: Warehouse Woes")]
public class Day15WarehouseWoes
{
    private static double PartOneExpectedResult => 1511865;

    private static double PartTwoExpectedResult => 1519991;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2024", "Inputs", "Day15WarehouseWoes-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>double</c>.</returns>
    private static double ExecutePartOne()
    {
        var output = CalculateScore(Input);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>double</c>.</returns>
    private static double ExecutePartTwo()
    {
        var output = CalculateScore(ScaleUpMap(Input));
        return output;
    }


    private static Complex _up = -Complex.ImaginaryOne;

    private static Complex _down = Complex.ImaginaryOne;

    private static Complex _left = -1;

    private static Complex _right = 1;

    /// <summary>
    /// Calculates score.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>double</c>.</returns>
    private static double CalculateScore(string input)
    {
        var (map, steps) = ParseMapAndSteps(input);

        var robotPosition = map.Keys.Single(key => map[key] == '@');
        foreach (var direction in steps)
        {
            if (TryMoveRobot(ref map, robotPosition, direction))
            {
                robotPosition += direction;
            }
        }

        return map.Keys
            .Where(key => map[key] == '[' || map[key] == 'O')
            .Sum(box => box.Real + 100 * box.Imaginary);
    }

    /// <summary>
    /// Attempts to Move Robot.
    /// </summary>
    /// <param name="map">The map parameter.</param>
    /// <param name="position">The position parameter.</param>
    /// <param name="direction">The direction parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool TryMoveRobot(ref Map map, Complex position, Complex direction)
    {
        var originalMap = map;

        if (map[position] == '.')
        {
            return true;
        }
        else if (map[position] == 'O' || map[position] == '@')
        {
            if (TryMoveRobot(ref map, position + direction, direction))
            {
                map = map
                    .SetItem(position + direction, map[position])
                    .SetItem(position, '.');
                return true;
            }
        }
        else if (map[position] == ']')
        {
            return TryMoveRobot(ref map, position + _left, direction);
        }
        else if (map[position] == '[')
        {
            if (direction == _left)
            {
                if (TryMoveRobot(ref map, position + _left, direction))
                {
                    map = map
                        .SetItem(position + _left, '[')
                        .SetItem(position, ']')
                        .SetItem(position + _right, '.');
                    return true;
                }
            }
            else if (direction == _right)
            {
                if (TryMoveRobot(ref map, position + 2 * _right, direction))
                {
                    map = map
                        .SetItem(position, '.')
                        .SetItem(position + _right, '[')
                        .SetItem(position + 2 * _right, ']');
                    return true;
                }
            }
            else
            {
                if (TryMoveRobot(ref map, position + direction, direction) && TryMoveRobot(ref map, position + _right + direction, direction))
                {
                    map = map
                        .SetItem(position, '.')
                        .SetItem(position + _right, '.')
                        .SetItem(position + direction, '[')
                        .SetItem(position + direction + _right, ']');
                    return true;
                }
            }
        }

        map = originalMap;
        return false;
    }

    /// <summary>
    /// Executes helper logic for Scale Up Map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string ScaleUpMap(string input) =>
        input.Replace("#", "##").Replace(".", "..").Replace("O", "[]").Replace("@", "@.");

    /// <summary>
    /// Parses map And Steps.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>(Map, Complex[])</c>.</returns>
    private static (Map, Complex[]) ParseMapAndSteps(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = input.Split("\n\n");
        var lines = blocks[0].Split("\n");
        var map = (
            from y in Enumerable.Range(0, lines.Length)
            from x in Enumerable.Range(0, lines[0].Length)
            select new KeyValuePair<Complex, char>(x + y * _down, lines[y][x])
        ).ToImmutableDictionary();

        var steps = blocks[1].ReplaceLineEndings("").Select(character =>
            character switch
            {
                '^' => _up,
                '<' => _left,
                '>' => _right,
                'v' => _down,
                _ => throw new Exception()
            });

        return (map, steps.ToArray());
    }
}





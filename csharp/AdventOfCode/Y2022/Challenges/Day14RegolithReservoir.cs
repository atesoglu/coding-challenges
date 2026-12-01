using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 14 scenario: Regolith Reservoir.
/// This class implements Advent of Code 2022 Day 14 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 14: Regolith Reservoir")]
public class Day14RegolithReservoir
{
    private static int PartOneExpectedResult => 961;
    private static int PartTwoExpectedResult => 26375;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day14RegolithReservoir-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = new Cave(Input, hasFloor: false).FillWithSand(new Complex(500, 0));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = new Cave(Input, hasFloor: true).FillWithSand(new Complex(500, 0));
        return output;
    }
}

internal class Cave
{
    private readonly bool _hasFloor;

    private readonly Dictionary<Complex, char> _map;
    private readonly int _maxImaginary;

    public Cave(string input, bool hasFloor)
    {
        _hasFloor = hasFloor;
        _map = new Dictionary<Complex, char>();

        foreach (var line in input.Split("\n"))
        {
            var steps = line.Split(" -> ").Select(step => step.Split(",")).Select(parts => new Complex(int.Parse(parts[0]), int.Parse(parts[1]))).ToArray();

            for (var i = 1; i < steps.Length; i++)
            {
                FillWithRocks(steps[i - 1], steps[i]);
            }
        }

        _maxImaginary = (int)_map.Keys.Select(pos => pos.Imaginary).Max();
    }

    public int FillWithSand(Complex sandSource)
    {
        while (true)
        {
            var location = SimulateFallingSand(sandSource);

            if (_map.ContainsKey(location))
            {
                break;
            }

            if (!_hasFloor && location.Imaginary == _maxImaginary + 1)
            {
                break;
            }

            _map[location] = 'o';
        }

        return _map.Values.Count(x => x == 'o');
    }

    private void FillWithRocks(Complex fromPoint, Complex toPoint)
    {
        var dir = new Complex(Math.Sign(toPoint.Real - fromPoint.Real), Math.Sign(toPoint.Imaginary - fromPoint.Imaginary));

        for (var pos = fromPoint; pos != toPoint + dir; pos += dir)
        {
            _map[pos] = '#';
        }
    }

    private Complex SimulateFallingSand(Complex sand)
    {
        var down = new Complex(0, 1);
        var left = new Complex(-1, 1);
        var right = new Complex(1, 1);

        while (sand.Imaginary < _maxImaginary + 1)
        {
            if (!_map.ContainsKey(sand + down))
            {
                sand += down;
            }
            else if (!_map.ContainsKey(sand + left))
            {
                sand += left;
            }
            else if (!_map.ContainsKey(sand + right))
            {
                sand += right;
            }
            else
            {
                break;
            }
        }

        return sand;
    }
}



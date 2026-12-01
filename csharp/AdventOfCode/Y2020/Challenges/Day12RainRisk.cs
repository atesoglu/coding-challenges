using System.ComponentModel;
using System.Numerics;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 12 scenario: Rain Risk.
/// This class implements Advent of Code 2020 Day 12 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 12: Rain Risk")]
public class Day12RainRisk
{
    private static int PartOneExpectedResult => 2879;
    private static int PartTwoExpectedResult => 178986;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day12RainRisk-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>double</c>.</returns>
    private static double ExecutePartOne()
    {
        var output = MoveShip(Input, true);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>double</c>.</returns>
    private static double ExecutePartTwo()
    {
        var output = MoveShip(Input, false);
        return output;
    }

    /// <summary>
    /// Moves ship.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="part1">The part1 parameter.</param>
    /// <returns>Returns the computed value as <c>double</c>.</returns>
    private static double MoveShip(string input, bool part1) =>
        input
            .Split("\n")
            .Select(line => (line[0], int.Parse(line.Substring(1))))
            .Aggregate(
                new State(Pos: Complex.Zero, Dir: part1 ? Complex.One : new Complex(10, 1)),
                (state, line) =>
                    line switch
                    {
                        ('N', var arg) when part1 => state with { Pos = state.Pos + arg * Complex.ImaginaryOne },
                        ('N', var arg) => state with { Dir = state.Dir + arg * Complex.ImaginaryOne },
                        ('S', var arg) when part1 => state with { Pos = state.Pos - arg * Complex.ImaginaryOne },
                        ('S', var arg) => state with { Dir = state.Dir - arg * Complex.ImaginaryOne },
                        ('E', var arg) when part1 => state with { Pos = state.Pos + arg },
                        ('E', var arg) => state with { Dir = state.Dir + arg },
                        ('W', var arg) when part1 => state with { Pos = state.Pos - arg },
                        ('W', var arg) => state with { Dir = state.Dir - arg },
                        ('F', var arg) => state with { Pos = state.Pos + arg * state.Dir },
                        ('L', 90) or ('R', 270) => state with { Dir = state.Dir * Complex.ImaginaryOne },
                        ('L', 270) or ('R', 90) => state with { Dir = -state.Dir * Complex.ImaginaryOne },
                        ('L', 180) or ('R', 180) => state with { Dir = -state.Dir },
                        _ => throw new Exception()
                    },
                state => Math.Abs(state.Pos.Imaginary) + Math.Abs(state.Pos.Real));
}

internal record State(Complex Pos, Complex Dir);




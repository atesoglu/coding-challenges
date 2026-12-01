using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 22 scenario: Sporifica Virus.
/// This class implements Advent of Code 2017 Day 22 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 22: Sporifica Virus")]
public class Day22SporificaVirus
{
    private static int PartOneExpectedResult => 5339;
    private static int PartTwoExpectedResult => 2512380;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2017", "Inputs", "Day22SporificaVirus-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Iterate(10000, (state, drow, dcol) =>
            state switch
            {
                State.Clean => (State.Infected, -dcol, drow),
                State.Infected => (State.Clean, dcol, -drow),
                _ => throw new ArgumentException()
            }
        );
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Iterate(10000000, (state, drow, dcol) =>
            state switch
            {
                State.Clean => (State.Weakened, -dcol, drow),
                State.Weakened => (State.Infected, drow, dcol),
                State.Infected => (State.Flagged, dcol, -drow),
                State.Flagged => (State.Clean, -drow, -dcol),
                _ => throw new ArgumentException()
            }
        );
        return output;
    }

    /// <summary>
    /// Executes helper logic for Iterate.
    /// </summary>
    /// <param name="iterations">The iterations parameter.</param>
    /// <param name="State">The State parameter.</param>
    /// <param name="int">The int parameter.</param>
    /// <param name="int">The int parameter.</param>
    /// <param name="State">The State parameter.</param>
    /// <param name="irow">The irow parameter.</param>
    /// <param name="update">The update parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Iterate(int iterations, Func<State, int, int, (State State, int irow, int icol)> update)
    {
        var crow = Lines.Length;
        var ccol = Lines[0].Length;
        var cells = new Dictionary<(int irow, int icol), State>();
        for (var irowT = 0; irowT < crow; irowT++)
        {
            for (var icolT = 0; icolT < ccol; icolT++)
            {
                if (Lines[irowT][icolT] == '#')
                {
                    cells.Add((irowT, icolT), State.Infected);
                }
            }
        }

        var (irow, icol) = (crow / 2, ccol / 2);
        var (drow, dcol) = (-1, 0);
        var infections = 0;
        for (var i = 0; i < iterations; i++)
        {
            var state = cells.GetValueOrDefault((irow, icol), State.Clean);

            (state, drow, dcol) = update(state, drow, dcol);

            if (state == State.Infected)
            {
                infections++;
            }

            if (state == State.Clean)
            {
                cells.Remove((irow, icol));
            }
            else
            {
                cells[(irow, icol)] = state;
            }

            (irow, icol) = (irow + drow, icol + dcol);
        }

        return infections;
    }

    private enum State
    {
        Clean,
        Weakened,
        Infected,
        Flagged
    }
}





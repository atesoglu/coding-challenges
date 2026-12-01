using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 11 scenario: Seating System.
/// This class implements Advent of Code 2020 Day 11 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 11: Seating System")]
public class Day11SeatingSystem
{
    private static int PartOneExpectedResult => 2412;
    private static int PartTwoExpectedResult => 2176;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day11SeatingSystem-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Input, 4, _ => true);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Input, 5, place => place != '.');
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="occupiedLimit">The occupiedLimit parameter.</param>
    /// <param name="char">The char parameter.</param>
    /// <param name="placeToCheck">The placeToCheck parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(string input, int occupiedLimit, Func<char, bool> placeToCheck)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var (crow, ccol) = (input.Split('\n').Length, input.IndexOf('\n'));

        char PlaceInDirection(char[] st, int idx, int drow, int dcol)
        {
            var (irow, icol) = (idx / ccol, idx % ccol);
            while (true)
            {
                (irow, icol) = (irow + drow, icol + dcol);
                var place =
                    irow < 0 || irow >= crow ? 'L' :
                    icol < 0 || icol >= ccol ? 'L' :
                    st[irow * ccol + icol];
                if (placeToCheck(place))
                {
                    return place;
                }
            }
        }

        int OccupiedPlacesAround(char[] st, int idx)
        {
            var directions = new[] { (0, -1), (0, 1), (-1, 0), (1, 0), (-1, -1), (-1, 1), (1, -1), (1, 1) };
            var occupied = 0;
            foreach (var (drow, dcol) in directions)
            {
                if (PlaceInDirection(st, idx, drow, dcol) == '#')
                {
                    occupied++;
                }
            }

            return occupied;
        }

        var prevState = Array.Empty<char>();
        var state = input.Replace("\n", "").Replace("L", "#").ToArray();
        while (!prevState.SequenceEqual(state))
        {
            prevState = state;
            state = state.Select((place, i) =>
                    place == '#' && OccupiedPlacesAround(state, i) >= occupiedLimit ? 'L' :
                    place == 'L' && OccupiedPlacesAround(state, i) == 0 ? '#' :
                    place /*otherwise*/
            ).ToArray();
        }

        return state.Count(place => place == '#');
    }
}





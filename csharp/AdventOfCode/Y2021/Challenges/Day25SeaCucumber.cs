using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 25 scenario: Sea Cucumber.
/// This class implements Advent of Code 2021 Day 25 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 25: Sea Cucumber")]
public class Day25SeaCucumber
{
    private static int PartOneExpectedResult => 489;


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day25SeaCucumber-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = SolvePartOne(Input);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve Part One.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int SolvePartOne(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var map = input.Split('\n');
        var (ccol, crow) = (map[0].Length, map.Length);

        int Right(int icol) => (icol + 1) % ccol;
        int Left(int icol) => (icol - 1 + ccol) % ccol;
        int Up(int irow) => (irow - 1 + crow) % crow;
        int Down(int irow) => (irow + 1) % crow;

        bool MovesRight(int irow, int icol) =>
            map[irow][icol] == '>' && map[irow][Right(icol)] == '.';

        bool MovesDown(int irow, int icol) =>
            map[irow][icol] == 'v' && map[Down(irow)][icol] == '.';

        for (var steps = 1;; steps++)
        {
            var anyMoves = false;

            var newMap = new List<string>();
            for (var irow = 0; irow < crow; irow++)
            {
                var rowText = "";
                for (var icol = 0; icol < ccol; icol++)
                {
                    anyMoves |= MovesRight(irow, icol);
                    rowText +=
                        MovesRight(irow, icol) ? '.' :
                        MovesRight(irow, Left(icol)) ? '>' :
                        map[irow][icol];
                }

                newMap.Add(rowText);
            }

            map = newMap.ToArray();
            newMap.Clear();

            for (var irow = 0; irow < crow; irow++)
            {
                var rowText = "";
                for (var icol = 0; icol < ccol; icol++)
                {
                    anyMoves |= MovesDown(irow, icol);
                    rowText +=
                        MovesDown(irow, icol) ? '.' :
                        MovesDown(Up(irow), icol) ? 'v' :
                        map[irow][icol];
                }

                newMap.Add(rowText);
            }

            map = newMap.ToArray();

            if (!anyMoves)
            {
                return steps;
            }
        }
    }
}





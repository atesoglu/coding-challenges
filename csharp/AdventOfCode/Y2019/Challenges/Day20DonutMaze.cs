using System.ComponentModel;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 20 scenario: Donut Maze.
/// This class implements Advent of Code 2019 Day 20 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 20: Donut Maze")]
public class Day20DonutMaze
{
    private static int PartOneExpectedResult => 668;
    private static int PartTwoExpectedResult => 7778;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2019", "Inputs", "Day20DonutMaze-input.txt"));
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(false);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(true);
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="part2">The part2 parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(bool part2)
    {
        var grid = Lines.Select(line => line.ToCharArray()).ToArray();

        var (portals, start, end) = Explore(grid);

        var queue = new Queue<(Pos3 pos, int dist)>();
        var seen = new HashSet<Pos3>();
        queue.Enqueue((start, 0));
        seen.Add(start);

        IEnumerable<Pos3> Neighbours(Pos3 pos)
        {
            foreach (var (drow, dcol) in new[] { (0, -1), (0, 1), (-1, 0), (1, 0) })
            {
                var nextRow = pos.Irow + drow;
                var nextCol = pos.Icol + dcol;
                if (nextRow >= 0 && nextRow < grid.Length && nextCol >= 0 && nextCol < grid[nextRow].Length)
                    yield return new Pos3(nextRow, nextCol, pos.Level);
            }

            if (portals.TryGetValue(new Pos2(pos.Irow, pos.Icol), out var portal))
            {
                var dlevel = part2 ? portal.Dlevel : 0;
                var newLevel = pos.Level + dlevel;
                if (newLevel >= 0)
                    yield return new Pos3(portal.Irow, portal.Icol, newLevel);
            }
        }

        while (queue.Count > 0)
        {
            var (pos, dist) = queue.Dequeue();
            if (pos == end)
                return dist;

            foreach (var nxt in Neighbours(pos))
            {
                if (!seen.Contains(nxt) && grid[nxt.Irow][nxt.Icol] == '.')
                {
                    seen.Add(nxt);
                    queue.Enqueue((nxt, dist + 1));
                }
            }
        }

        throw new Exception("No path found");
    }

    /// <summary>
    /// Executes helper logic for Explore.
    /// </summary>
    /// <param name="grid">The grid parameter.</param>
    /// <returns>Returns the computed value as <c>(Dictionary<Pos2, PosD> portals, Pos3 start, Pos3 goal)</c>.</returns>
    private static (Dictionary<Pos2, PosD> portals, Pos3 start, Pos3 goal) Explore(char[][] grid)
    {
        var portals = new Dictionary<Pos2, PosD>();
        var portalsByLabel = new Dictionary<string, Pos2>();
        var rows = grid.Length;
        var cols = grid.Max(row => row.Length);

        for (var irow = 0; irow < rows; irow++)
        {
            for (var icol = 0; icol < grid[irow].Length; icol++)
            {
                foreach (var (dr, dc) in new[] { (0, 1), (1, 0) })
                {
                    var nextRow = irow + dr;
                    var nextCol = icol + dc;
                    if (nextRow >= rows || nextCol >= grid[nextRow].Length) continue;

                    var c1 = grid[irow][icol];
                    var c2 = grid[nextRow][nextCol];
                    if (!char.IsLetter(c1) || !char.IsLetter(c2)) continue;

                    Pos2 portal = default;
                    if (irow - dr >= 0 && irow - dr < rows && icol - dc >= 0 && icol - dc < grid[irow - dr].Length && grid[irow - dr][icol - dc] == '.')
                        portal = new Pos2(irow - dr, icol - dc);
                    else if (nextRow + dr < rows && nextCol + dc < grid[nextRow + dr].Length && grid[nextRow + dr][nextCol + dc] == '.')
                        portal = new Pos2(nextRow + dr, nextCol + dc);
                    else
                        continue;

                    var label = $"{c1}{c2}";
                    if (portalsByLabel.ContainsKey(label))
                    {
                        // outer/inner
                        var outer = portal.Irow <= 2 || portal.Irow >= rows - 3 || portal.Icol <= 2 || portal.Icol >= cols - 3;
                        var dlevel = outer ? -1 : 1;

                        portals[portal] = new PosD(portalsByLabel[label].Irow, portalsByLabel[label].Icol, dlevel);
                        portals[portalsByLabel[label]] = new PosD(portal.Irow, portal.Icol, -dlevel);
                    }
                    else
                    {
                        portalsByLabel[label] = portal;
                    }

                    grid[irow][icol] = ' ';
                    grid[nextRow][nextCol] = ' ';
                }
            }
        }

        return (portals,
            new Pos3(portalsByLabel["AA"].Irow, portalsByLabel["AA"].Icol, 0),
            new Pos3(portalsByLabel["ZZ"].Irow, portalsByLabel["ZZ"].Icol, 0));
    }
}

internal record Pos2(int Irow, int Icol);

internal record Pos3(int Irow, int Icol, int Level);

internal record PosD(int Irow, int Icol, int Dlevel);





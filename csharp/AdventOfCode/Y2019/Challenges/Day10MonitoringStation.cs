using System.ComponentModel;
using System.Text;
using AsteroidsByDir = System.Collections.Generic.Dictionary<(int drow, int dcol), System.Collections.Generic.List<(int irow, int icol)>>;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 10 scenario: Monitoring Station.
/// This class implements Advent of Code 2019 Day 10 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 10: Monitoring Station")]
public class Day10MonitoringStation
{
    private static int PartOneExpectedResult => 256;
    private static int PartTwoExpectedResult => 1707;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2019", "Inputs", "Day10MonitoringStation-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = SelectStationPosition().asteroidsByDir.Count;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var asteroid = Destroy().ElementAt(199);

        var output = asteroid.icol * 100 + asteroid.irow;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Destroy.
    /// </summary>
    /// <returns>Returns the computed value as <c>IEnumerable<(int irow, int icol)></c>.</returns>
    private static IEnumerable<(int irow, int icol)> Destroy()
    {
        var (station, asteroidsByDir) = SelectStationPosition();

        foreach (var dir in asteroidsByDir.Keys.ToArray())
        {
            asteroidsByDir[dir] = asteroidsByDir[dir]
                .OrderBy(a => Math.Abs(a.irow - station.irow) + Math.Abs(a.icol - station.icol))
                .ToList();
        }

        foreach (var dir in Rotate(asteroidsByDir.Keys))
        {
            if (asteroidsByDir.ContainsKey(dir))
            {
                var asteroid = asteroidsByDir[dir].First();
                asteroidsByDir[dir].RemoveAt(0);

                yield return asteroid;

                if (!asteroidsByDir[dir].Any())
                {
                    asteroidsByDir.Remove(dir);
                }
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Rotate.
    /// </summary>
    /// <param name="drow">The drow parameter.</param>
    /// <param name="dirs">The dirs parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(int drow, int dcol)></c>.</returns>
    private static IEnumerable<(int drow, int dcol)> Rotate(IEnumerable<(int drow, int dcol)> dirs)
    {
        var ordered = dirs.OrderBy(dir => -Math.Atan2(dir.dcol, dir.drow)).ToList();
        for (var i = 0;; i++)
        {
            yield return ordered[i % ordered.Count];
        }
    }

    /// <summary>
    /// Executes helper logic for Select Station Position.
    /// </summary>
    /// <returns>Returns the computed value as <c>((int irow, int icol) station, AsteroidsByDir asteroidsByDir)</c>.</returns>
    private static ((int irow, int icol) station, AsteroidsByDir asteroidsByDir) SelectStationPosition()
    {
        var bestStation = ((0, 0), asteroidsByDir: new AsteroidsByDir());
        var asteroids = Asteroids();

        foreach (var station in asteroids)
        {
            var asteroidsByDir = new AsteroidsByDir();
            foreach (var asteroid in asteroids)
            {
                if (station != asteroid)
                {
                    var (rowDir, colDir) = (asteroid.irow - station.irow, asteroid.icol - station.icol);
                    var gcd = Math.Abs(Gcd(rowDir, colDir));
                    var dir = (rowDir / gcd, colDir / gcd);

                    if (!asteroidsByDir.ContainsKey(dir))
                    {
                        asteroidsByDir[dir] = new List<(int irow, int icol)>();
                    }

                    asteroidsByDir[dir].Add(asteroid);
                }
            }

            if (asteroidsByDir.Count > bestStation.asteroidsByDir.Count)
            {
                bestStation = (station, asteroidsByDir);
            }
        }

        return bestStation;
    }

    /// <summary>
    /// Executes helper logic for Asteroids.
    /// </summary>
    /// <returns>Returns the computed value as <c>List<(int irow, int icol)></c>.</returns>
    private static List<(int irow, int icol)> Asteroids()
    {
        var (rowCount, columnCount) = (Lines.Length, Lines[0].Length);

        return (
            from row in Enumerable.Range(0, rowCount)
            from column in Enumerable.Range(0, columnCount)
            where Lines[row][column] == '#'
            select (row, column)
        ).ToList();
    }

    private static int Gcd(int left, int right) => right == 0 ? left : Gcd(right, left % right);
}





using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 19 scenario: Beacon Scanner.
/// This class implements Advent of Code 2021 Day 19 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 19: Beacon Scanner")]
public class Day19BeaconScanner
{
    private static int PartOneExpectedResult => 436;
    private static int PartTwoExpectedResult => 10918;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day19BeaconScanner-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = LocateScanners(Input)
            .SelectMany(scanner => scanner.GetBeaconsInWorld())
            .Distinct()
            .Count();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var scanners = LocateScanners(Input);

        var output = (
            from sA in scanners
            from sB in scanners
            where sA != sB
            select
                Math.Abs(sA.Center.X - sB.Center.X) +
                Math.Abs(sA.Center.Y - sB.Center.Y) +
                Math.Abs(sA.Center.Z - sB.Center.Z)
        ).Max();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Locate Scanners.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>HashSet<Scanner></c>.</returns>
    private static HashSet<Scanner> LocateScanners(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var scanners = new HashSet<Scanner>(Parse(input));
        var locatedScanners = new HashSet<Scanner>();
        var queue = new Queue<Scanner>();

        // when a scanner is located, it gets into the queue so that we can
        // explore its neighbours.

        locatedScanners.Add(scanners.First());
        queue.Enqueue(scanners.First());

        scanners.Remove(scanners.First());

        while (queue.Any())
        {
            var scannerA = queue.Dequeue();
            foreach (var scannerB in scanners.ToArray())
            {
                var maybeLocatedScanner = TryToLocate(scannerA, scannerB);
                if (maybeLocatedScanner != null)
                {
                    locatedScanners.Add(maybeLocatedScanner);
                    queue.Enqueue(maybeLocatedScanner);

                    scanners.Remove(scannerB); // sic! 
                }
            }
        }

        return locatedScanners;
    }

    /// <summary>
    /// Attempts to To Locate.
    /// </summary>
    /// <param name="scannerA">The scannerA parameter.</param>
    /// <param name="scannerB">The scannerB parameter.</param>
    /// <returns>Returns the computed value as <c>Scanner</c>.</returns>
    private static Scanner TryToLocate(Scanner scannerA, Scanner scannerB)
    {
        var beaconsInA = scannerA.GetBeaconsInWorld().ToArray();

        foreach (var (beaconInA, beaconInB) in PotentialMatchingBeacons(scannerA, scannerB))
        {
            // now try to find the orientation for B:
            var rotatedB = scannerB;
            for (var rotation = 0; rotation < 24; rotation++, rotatedB = rotatedB.Rotate())
            {
                // Moving the rotated scanner so that beaconA and beaconB overlaps. Are there 12 matches? 
                var beaconInRotatedB = rotatedB.Transform(beaconInB);

                var locatedB = rotatedB.Translate(new Coord(
                    beaconInA.X - beaconInRotatedB.X,
                    beaconInA.Y - beaconInRotatedB.Y,
                    beaconInA.Z - beaconInRotatedB.Z
                ));

                if (locatedB.GetBeaconsInWorld().Intersect(beaconsInA).Count() >= 12)
                {
                    return locatedB;
                }
            }
        }

        // no luck
        return null;
    }

    /// <summary>
    /// Executes helper logic for Potential Matching Beacons.
    /// </summary>
    /// <param name="scannerA">The scannerA parameter.</param>
    /// <param name="scannerB">The scannerB parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(Coord beaconInA, Coord beaconInB)></c>.</returns>
    private static IEnumerable<(Coord beaconInA, Coord beaconInB)> PotentialMatchingBeacons(Scanner scannerA, Scanner scannerB)
    {
        // If we had a matching beaconInA and beaconInB and moved the center
        // of the scanners to these then we would find at least 12 beacons 
        // with the same coordinates.

        // The only problem is that the rotation of scannerB is not fixed yet.

        // We need to make our check invariant to that:

        // After the translation, we could form a set from each scanner 
        // taking the absolute values of the x y and z coordinates of their beacons 
        // and compare those. 

        IEnumerable<int> AbsCoordinates(Scanner scanner) =>
            from coord in scanner.GetBeaconsInWorld()
            from value in new[] { coord.X, coord.Y, coord.Z }
            select Math.Abs(value);

        // This is the same no matter how we rotate scannerB, so the two sets should 
        // have at least 3 * 12 common values (with multiplicity).

        // ðŸ¦ We can also considerably speed up the search with the pigeonhole principle 
        // which says that it's enough to take all but 11 beacons from A and B. 
        // If there is no match amongst those, there cannot be 12 matching pairs:
        IEnumerable<T> Pick<T>(IEnumerable<T> values) => values.Take(values.Count() - 11);

        foreach (var beaconInA in Pick(scannerA.GetBeaconsInWorld()))
        {
            var absA = AbsCoordinates(
                scannerA.Translate(new Coord(-beaconInA.X, -beaconInA.Y, -beaconInA.Z))
            ).ToHashSet();

            foreach (var beaconInB in Pick(scannerB.GetBeaconsInWorld()))
            {
                var absB = AbsCoordinates(
                    scannerB.Translate(new Coord(-beaconInB.X, -beaconInB.Y, -beaconInB.Z))
                );

                if (absB.Count(d => absA.Contains(d)) >= 3 * 12)
                {
                    yield return (beaconInA, beaconInB);
                }
            }
        }
    }

    private static Scanner[] Parse(string input) => (
        from block in input.Split("\n\n")
        let beacons =
            from line in block.Split("\n").Skip(1)
            let parts = line.Split(",").Select(int.Parse).ToArray()
            select new Coord(parts[0], parts[1], parts[2])
        select new Scanner(new Coord(0, 0, 0), 0, beacons.ToList())
    ).ToArray();
}

internal record Coord(int X, int Y, int Z);

internal record Scanner(Coord Center, int Rotation, List<Coord> BeaconsInLocal)
{
    public Scanner Rotate() => new Scanner(Center, Rotation + 1, BeaconsInLocal);

    public Scanner Translate(Coord offset) => new Scanner(
        new Coord(Center.X + offset.X, Center.Y + offset.Y, Center.Z + offset.Z), Rotation, BeaconsInLocal);

    public Coord Transform(Coord coord)
    {
        var (x, y, z) = coord;

#pragma warning disable 1717
        // rotate coordinate system so that x-axis points in the possible 6 directions
        switch (Rotation % 6)
        {
            case 0: (x, y, z) = (x, y, z); break;
            case 1: (x, y, z) = (-x, y, -z); break;
            case 2: (x, y, z) = (y, -x, z); break;
            case 3: (x, y, z) = (-y, x, z); break;
            case 4: (x, y, z) = (z, y, -x); break;
            case 5: (x, y, z) = (-z, y, x); break;
        }

        // rotate around x-axis:
        switch (Rotation / 6 % 4)
        {
            case 0: (x, y, z) = (x, y, z); break;
            case 1: (x, y, z) = (x, -z, y); break;
            case 2: (x, y, z) = (x, -y, -z); break;
            case 3: (x, y, z) = (x, z, -y); break;
        }
#pragma warning restore

        return new Coord(Center.X + x, Center.Y + y, Center.Z + z);
    }

    public IEnumerable<Coord> GetBeaconsInWorld()
    {
        return BeaconsInLocal.Select(Transform);
    }
}





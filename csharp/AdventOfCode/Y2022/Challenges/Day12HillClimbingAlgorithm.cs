using System.Collections.Immutable;
using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 12 scenario: Hill Climbing Algorithm.
/// This class implements Advent of Code 2022 Day 12 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 12: Hill Climbing Algorithm")]
public class Day12HillClimbingAlgorithm
{
    private static int PartOneExpectedResult => 380;
    private static int PartTwoExpectedResult => 375;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day12HillClimbingAlgorithm-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetPois(Input)
            .Single(poi => poi.Symbol == _startSymbol)
            .DistanceFromGoal;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = GetPois(Input)
            .Where(poi => poi.Elevation == _lowestElevation)
            .Select(poi => poi.DistanceFromGoal)
            .Min();
        return output;
    }


    // I feel like a cartographer today
    private record struct Coord(int Lat, int Lon);

    // we have two 'char' like things, let's introduce wrappers to keep them well separated in code
    private record struct Symbol(char Value);

    private record struct Elevation(char Value);

    // locations on the map will be represented by the following structure of points-of-interests.
    private record struct Poi(Symbol Symbol, Elevation Elevation, int DistanceFromGoal);

    private static Symbol _startSymbol = new Symbol('S');

    private static Symbol _goalSymbol = new Symbol('E');

    private static Elevation _lowestElevation = new Elevation('a');

    private static Elevation _highestElevation = new Elevation('z');


    /// <summary>
    /// Gets pois.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Poi></c>.</returns>
    private static IEnumerable<Poi> GetPois(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var map = ParseMap(input);
        var goal = map.Keys.Single(point => map[point] == _goalSymbol);

        // starting from the goal symbol compute shortest paths for each point of 
        // the map using a breadth-first search.
        var poiByCoord = new Dictionary<Coord, Poi>()
        {
            { goal, new Poi(_goalSymbol, GetElevation(_goalSymbol), 0) }
        };

        var queue = new Queue<Coord>();
        queue.Enqueue(goal);
        while (queue.Any())
        {
            var thisCoord = queue.Dequeue();
            var thisPoi = poiByCoord[thisCoord];

            foreach (var nextCoord in Neighbours(thisCoord).Where(map.ContainsKey))
            {
                if (poiByCoord.ContainsKey(nextCoord))
                {
                    continue;
                }

                var nextSymbol = map[nextCoord];
                var nextElevation = GetElevation(nextSymbol);

                if (thisPoi.Elevation.Value - nextElevation.Value <= 1)
                {
                    poiByCoord[nextCoord] = new Poi(
                        Symbol: nextSymbol,
                        Elevation: nextElevation,
                        DistanceFromGoal: thisPoi.DistanceFromGoal + 1
                    );
                    queue.Enqueue(nextCoord);
                }
            }
        }

        return poiByCoord.Values;
    }

    /// <summary>
    /// Gets elevation.
    /// </summary>
    /// <param name="symbol">The symbol parameter.</param>
    /// <returns>Returns the computed value as <c>Elevation</c>.</returns>
    private static Elevation GetElevation(Symbol symbol) =>
        symbol.Value switch
        {
            'S' => _lowestElevation,
            'E' => _highestElevation,
            _ => new Elevation(symbol.Value)
        };

    // locations are parsed into a dictionary so that valid coordinates and
    // neighbours are easy to deal with
    /// <summary>
    /// Parses map.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>ImmutableDictionary<Coord, Symbol></c>.</returns>
    private static ImmutableDictionary<Coord, Symbol> ParseMap(string input)
    {
        var lines = input.Split("\n");
        return (
            from y in Enumerable.Range(0, lines.Length)
            from x in Enumerable.Range(0, lines[0].Length)
            select new KeyValuePair<Coord, Symbol>(
                new Coord(x, y), new Symbol(lines[y][x])
            )
        ).ToImmutableDictionary();
    }

    /// <summary>
    /// Executes helper logic for Neighbours.
    /// </summary>
    /// <param name="coord">The coord parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Coord></c>.</returns>
    private static IEnumerable<Coord> Neighbours(Coord coord) =>
        new[]
        {
            coord with { Lat = coord.Lat + 1 },
            coord with { Lat = coord.Lat - 1 },
            coord with { Lon = coord.Lon + 1 },
            coord with { Lon = coord.Lon - 1 },
        };
}





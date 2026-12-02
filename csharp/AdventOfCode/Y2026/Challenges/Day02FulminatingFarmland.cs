using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2026.Challenges;

/// <summary>
/// Day 2 scenario: Fulminating Farmland.
/// This class implements Advent of Code 2026 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: Fulminating Farmland")]
public class Day02FulminatingFarmland
{
    private static int PartOneExpectedResult => 3341;
    private static int PartTwoExpectedResult => 5497;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2026", "Inputs", "Day02FulminatingFarmland-input.txt"), Encoding.UTF8);
    private static readonly char[] Waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
    private static readonly char[] ExpensiveRoute = ['r', 'v', 'b', 'g', 'y', 'o'];
    private static IReadOnlyCollection<char> _commands = [];

    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        ParseCommands();

        var output = CalculateDistance(_commands);
        return output;
    }

    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        ParseCommands();
        
        var sortedCommands = new List<char>();
        foreach (var route in ExpensiveRoute)
        {
            sortedCommands.AddRange(_commands.Where(w => w == route));
        }

        var output = CalculateDistance(sortedCommands);
        return output;
    }

    private static int CalculateDistance(IReadOnlyCollection<char> commands)
    {
        var totalDistance = 0;
        var lastIndex = 0;
        foreach (var command in commands)
        {
            var index = Waypoints.IndexOf(command);
            totalDistance +=  index - lastIndex + (index > lastIndex ? 0 : Waypoints.Length);
            lastIndex = index;
        }
        
        return totalDistance;
    }

    private static void ParseCommands()
    {
        if (_commands.Count != 0)
        {
            return;
        }
        
        _commands = Input.Trim().ToCharArray().ToList();
    }
}



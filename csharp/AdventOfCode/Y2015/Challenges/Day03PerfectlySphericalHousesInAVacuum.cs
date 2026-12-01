using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 3 scenario: directions (^, v, <, >) move Santa on a grid while delivering presents.
/// Part 1 counts houses visited by Santa alone; Part 2 alternates moves between Santa and Robo-Santa and counts unique houses visited.
/// </summary>
[DisplayName("Day 3: Perfectly Spherical Houses in a Vacuum")]
public class Day03PerfectlySphericalHousesInAVacuum
{
    private static int PartOneExpectedResult => 2565;
    private static int PartTwoExpectedResult => 2639;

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

    private static readonly string Input;

    static Day03PerfectlySphericalHousesInAVacuum()
    {
        Input = File.ReadAllText(Path.Combine("Y2015", "Inputs", "Day03PerfectlySphericalHousesInAVacuum-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Executes the logic for Part One of Day 3's challenge, which calculates
    /// the total number of houses that receive at least one present from Santa
    /// based on the input directions.
    /// </summary>
    /// <returns>The total count of houses visited by Santa delivering presents alone.</returns>
    private static int ExecutePartOne()
    {
        var output = CountVisitedHouses(Input, numberOfDeliverers: 1);

        return output;
    }

    /// <summary>
    /// Executes the logic for Part Two of Day 3's challenge, which involves
    /// alternating movement between Santa and Robo-Santa to deliver presents.
    /// Returns the total number of unique houses visited based on the input directions.
    /// </summary>
    /// <returns>The total count of unique houses visited when alternating deliverers.</returns>
    private static int ExecutePartTwo()
    {
        var output = CountVisitedHouses(Input, numberOfDeliverers: 2);

        return output;
    }
    
    private readonly record struct Position(int Row, int Column);

    /// <summary>
    /// Calculates the total number of unique houses visited by the specified number of deliverers
    /// (Santa and optionally Robo-Santa) based on the input movement directions.
    /// </summary>
    /// <param name="directions">A string representing the movement directions, where each character
    /// (^, v, <, >) indicates a movement on the grid.</param>
    /// <param name="numberOfDeliverers">The number of deliverers (e.g., 1 for Santa alone, 2 for Santa and Robo-Santa)
    /// that alternate moves to deliver presents.</param>
    /// <returns>The total count of unique houses visited by the deliverers.</returns>
    private static int CountVisitedHouses(string directions, int numberOfDeliverers)
    {
        var visited = new HashSet<Position>();
        var positions = Enumerable.Repeat(new Position(0, 0), numberOfDeliverers).ToArray();

        visited.Add(new Position(0, 0));

        var currentDeliverer = 0;
        foreach (var move in directions)
        {
            positions[currentDeliverer] = Move(positions[currentDeliverer], move);
            visited.Add(positions[currentDeliverer]);

            currentDeliverer = (currentDeliverer + 1) % numberOfDeliverers;
        }

        return visited.Count;
    }

    /// <summary>
    /// Moves the given position on a grid based on the specified direction.
    /// Updates the row or column of the position depending on the direction
    /// provided ('^', 'v', '<', '>').
    /// </summary>
    /// <param name="position">The current position on the grid before the move.</param>
    /// <param name="direction">The character representing the direction to move ('^' for up, 'v' for down, '<' for left, '>' for right).</param>
    /// <returns>The updated position after applying the movement in the specified direction.</returns>
    private static Position Move(Position position, char direction) => direction switch
    {
        '^' => position with { Row = position.Row - 1 },
        'v' => position with { Row = position.Row + 1 },
        '<' => position with { Column = position.Column - 1 },
        '>' => position with { Column = position.Column + 1 },
        _ => position
    };
}
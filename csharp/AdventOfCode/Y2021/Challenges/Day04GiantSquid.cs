using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 4 scenario: Giant Squid.
/// This class implements Advent of Code 2021 Day 4 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 4: Giant Squid")]
public class Day04GiantSquid
{
    private static int PartOneExpectedResult => 39984;
    private static int PartTwoExpectedResult => 8468;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day04GiantSquid-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = BoardsInOrderOfCompletion(Input).First().Score;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = BoardsInOrderOfCompletion(Input).Last().Score;
        return output;
    }


    /// <summary>
    /// Executes helper logic for Boards In Order Of Completion.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<BingoBoard></c>.</returns>
    private static IEnumerable<BingoBoard> BoardsInOrderOfCompletion(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        var blocks = input.Split("\n\n");

        var numbers = blocks[0].Split(",");
        var boards = (from block in blocks.Skip(1) select new BingoBoard(block)).ToHashSet();

        // let's play the game
        foreach (var number in numbers)
        {
            foreach (var board in boards.ToArray())
            {
                board.AddNumber(number);
                if (board.Score > 0)
                {
                    yield return board;
                    boards.Remove(board);
                }
            }
        }
    }
}

internal record Cell(string Number, bool Marked = false);

// Let's be ho-ho-hoOOP this time.
internal class BingoBoard
{
    public int Score { get; private set; }
    private readonly List<Cell> _cells;

    private IEnumerable<Cell> CellsInRow(int row) => Enumerable.Range(0, 5).Select(column => _cells[row * 5 + column]);

    private IEnumerable<Cell> CellsInCol(int column) => Enumerable.Range(0, 5).Select(row => _cells[row * 5 + column]);

    public BingoBoard(string inputText)
    {
        // split the input into words & read them numbers into cells
        var list = inputText.Split(" \n".ToArray(), StringSplitOptions.RemoveEmptyEntries).Select(word => new Cell(word)).ToList();

        _cells = list;
    }

    public void AddNumber(string number)
    {
        var cellIndex = _cells.FindIndex(cell => cell.Number == number);

        if (cellIndex >= 0)
        {
            // mark the cell
            _cells[cellIndex] = _cells[cellIndex] with { Marked = true };

            // if the board is completed, compute score
            for (var i = 0; i < 5; i++)
            {
                if (CellsInRow(i).All(cell => cell.Marked) || CellsInCol(i).All(cell => cell.Marked))
                {
                    var unmarkedNumbers = from cell in _cells where !cell.Marked select int.Parse(cell.Number);

                    Score = int.Parse(number) * unmarkedNumbers.Sum();
                }
            }
        }
    }
}





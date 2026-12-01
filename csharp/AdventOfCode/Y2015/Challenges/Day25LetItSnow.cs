using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 25 scenario: navigate a diagonal code grid and generate values with a multiplicative modulo sequence.
/// Compute the code at the specified row/column coordinate.
/// </summary>
[DisplayName("Day 25: Let It Snow")]
public partial class Day25LetItSnow
{
    private static long PartOneExpectedResult => 19980801;

    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string Input;

    [GeneratedRegex(@"To continue, please consult the code grid in the manual.  Enter the code at row (\d+), column (\d+).")]
    private static partial Regex CodeRegex();

    private readonly record struct Cell(int Row, int Column);

    static Day25LetItSnow()
    {
        Input = File.ReadAllText(Path.Combine("Y2015", "Inputs", "Day25LetItSnow-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Computes the result for Part One of the "Day 25: Let It Snow" challenge.
    /// This involves determining the code at a specific coordinate in a diagonally
    /// filled grid, where the codes are generated using a multiplicative modulo sequence.
    /// </summary>
    /// <returns>
    /// The computed code value at the specified target cell in the grid as a long integer.
    /// </returns>
    private static long ExecutePartOne()
    {
        var cell = ParseTargetCell(Input);
        var position = GetGridPositionNumber(cell);
        var codeForCell = ComputeCodeForPosition(position);

        return codeForCell;
    }

    /// <summary>
    /// Parses the provided input string to extract the target cell coordinates
    /// (row and column) from the grid navigation instructions.
    /// </summary>
    /// <param name="input">
    /// A string containing the instructions with embedded row and column numbers
    /// to identify the target cell.
    /// </param>
    /// <returns>
    /// A <see cref="Cell"/> structure containing the parsed row and column
    /// coordinates of the target cell.
    /// </returns>
    private static Cell ParseTargetCell(string input)
    {
        var match = CodeRegex().Match(input);
        return new Cell(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value));
    }

    /// <summary>
    /// Calculates the code at the specified position within the diagonally
    /// filled grid. The grid is populated using a multiplicative modulo sequence.
    /// </summary>
    /// <param name="position">
    /// The numerical position in the grid (1-based index) for which the code is to be computed.
    /// </param>
    /// <returns>
    /// The code value at the specified position as a long integer, calculated based
    /// on the sequence's starting value, factor, and modulus.
    /// </returns>
    private static long ComputeCodeForPosition(long position)
    {
        const long start = 20151125;
        const long factor = 252533;
        const long modulus = 33554393;

        var code = start;
        for (long i = 1; i < position; i++)
        {
            code = code * factor % modulus;
        }

        return code;
    }

    /// <summary>
    /// Calculates the position number in a diagonally filled grid corresponding to a given
    /// cell coordinate. The grid fills from top-right to bottom-left, with each diagonal
    /// containing incrementally more elements.
    /// </summary>
    /// <param name="cell">
    /// The cell containing row and column values for which the position number in the
    /// diagonally filled grid is to be calculated.
    /// </param>
    /// <returns>
    /// The position number within the grid for the specified cell as a long integer.
    /// </returns>
    private static long GetGridPositionNumber(Cell cell)
    {
        // The grid is filled diagonally: top-right to bottom-left.
        long diagonalNumber = cell.Row + cell.Column - 1;

        // Each diagonal starts at a triangular number + 1.
        var firstPositionOnDiagonal = diagonalNumber * (diagonalNumber - 1) / 2 + 1;

        // Offset within that diagonal is (col - 1).
        return firstPositionOnDiagonal + (cell.Column - 1);
    }
}
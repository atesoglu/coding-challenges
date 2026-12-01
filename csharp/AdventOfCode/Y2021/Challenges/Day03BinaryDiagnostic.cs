using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 3 scenario: Binary Diagnostic.
/// This class implements Advent of Code 2021 Day 3 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 3: Binary Diagnostic")]
public class Day03BinaryDiagnostic
{
    private static int PartOneExpectedResult => 1997414;
    private static int PartTwoExpectedResult => 1032597;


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

    private static string _input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day03BinaryDiagnostic-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
// Normalize line endings to just "\n"
        _input = _input.Replace("\r\n", "\n").TrimEnd();

        var diagnosticReport = _input.Split("\n");
        var output = GammaRate(diagnosticReport) * EpsilonRate(diagnosticReport);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
// Normalize line endings to just "\n"
        _input = _input.Replace("\r\n", "\n").TrimEnd();

        var diagnosticReport = _input.Split("\n");
        var output = OxygenGeneratorRating(diagnosticReport) * Co2ScruberRating(diagnosticReport);
        return output;
    }

    private static int GammaRate(string[] diagnosticReport) => Extract1(diagnosticReport, MostCommonBitAt);

    private static int EpsilonRate(string[] diagnosticReport) => Extract1(diagnosticReport, LeastCommonBitAt);

    private static int OxygenGeneratorRating(string[] diagnosticReport) => Extract2(diagnosticReport, MostCommonBitAt);

    private static int Co2ScruberRating(string[] diagnosticReport) => Extract2(diagnosticReport, LeastCommonBitAt);

    /// <summary>
    /// Executes helper logic for Most Common Bit At.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="ibit">The ibit parameter.</param>
    /// <returns>Returns the computed value as <c>char</c>.</returns>
    private static char MostCommonBitAt(string[] lines, int ibit) =>
        2 * lines.Count(line => line[ibit] == '1') >= lines.Length ? '1' : '0';

    /// <summary>
    /// Executes helper logic for Least Common Bit At.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="ibit">The ibit parameter.</param>
    /// <returns>Returns the computed value as <c>char</c>.</returns>
    private static char LeastCommonBitAt(string[] lines, int ibit) =>
        MostCommonBitAt(lines, ibit) == '1' ? '0' : '1';

    /// <summary>
    /// Executes helper logic for Extract1.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="int">The int parameter.</param>
    /// <param name="selectBitAt">The selectBitAt parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Extract1(string[] lines, Func<string[], int, char> selectBitAt)
    {
        var cbit = lines[0].Length;

        var bits = "";
        for (var ibit = 0; ibit < cbit; ibit++)
        {
            bits += selectBitAt(lines, ibit);
        }

        return Convert.ToInt32(bits, 2);
    }

    /// <summary>
    /// Executes helper logic for Extract2.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="int">The int parameter.</param>
    /// <param name="selectBitAt">The selectBitAt parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Extract2(string[] lines, Func<string[], int, char> selectBitAt)
    {
        var cbit = lines[0].Length;

        for (var ibit = 0; lines.Length > 1 && ibit < cbit; ibit++)
        {
            var bit = selectBitAt(lines, ibit);
            lines = lines.Where(line => line[ibit] == bit).ToArray();
        }

        return Convert.ToInt32(lines[0], 2);
    }
}





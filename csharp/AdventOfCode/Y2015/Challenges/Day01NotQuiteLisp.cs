using System.ComponentModel;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 1 scenario: Santa follows '(' and ')' instructions, starting on floor 0.
/// Part 1 finds the final floor after all instructions; Part 2 finds the first position that enters basement floor -1.
/// </summary>
[DisplayName("Day 1: Not Quite Lisp")]
public class Day01NotQuiteLisp
{
    private static int PartOneExpectedResult => 74;
    private static int PartTwoExpectedResult => 1795;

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

    private static readonly IEnumerable<string> Lines;
    
    static Day01NotQuiteLisp()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day01NotQuiteLisp-input.txt"));
    }

    private record struct FloorStep(int Position, int Floor);

    /// <summary>
    /// Computes the final floor after processing the full instruction stream.
    /// </summary>
    private static int ExecutePartOne() => Lines.Where(line => !string.IsNullOrEmpty(line)).Sum(line => line.Sum(c => c == '(' ? 1 : -1));

    /// <summary>
    /// Finds the 1-based position of the first character that causes Santa to enter basement floor -1.
    /// </summary>
    private static int ExecutePartTwo() => Lines.Sum(line =>
    {
        if (string.IsNullOrEmpty(line))
        {
            return 0;
        }

        var step = EnumerateFloors(line).FirstOrDefault(p => p.Floor == -1);
        return step.Position;
    });

    /// <summary>
    /// Enumerates the floors Santa reaches while processing the instruction stream.
    /// </summary>
    /// <param name="input">The sequence of instructions where '(' increases the floor by 1 and ')' decreases the floor by 1.</param>
    /// <returns>An enumerable of <c>FloorStep</c> objects, each containing the 1-based position of the character and the resulting floor at that position.</returns>
    private static IEnumerable<FloorStep> EnumerateFloors(string input)
    {
        var floor = 0;
        for (var i = 0; i < input.Length; i++)
        {
            floor += input[i] == '(' ? 1 : -1;
            yield return new FloorStep(i + 1, floor);
        }
    }
}
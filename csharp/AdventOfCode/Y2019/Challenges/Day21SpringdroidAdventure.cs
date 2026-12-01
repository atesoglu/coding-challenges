using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 21 scenario: Springdroid Adventure.
/// This class implements Advent of Code 2019 Day 21 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 21: Springdroid Adventure")]
public class Day21SpringdroidAdventure
{
    private static int PartOneExpectedResult => 19356081;
    private static int PartTwoExpectedResult => 1141901823;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day21SpringdroidAdventure-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var icm = new IntCodeMachine(Input);

        // J = (Â¬A âˆ¨ Â¬B âˆ¨ Â¬C) âˆ§ D
        // jump if no road ahead, but we can continue from D
        var output = new IntCodeMachine(Input).Run(
            "OR A T",
            "AND B T",
            "AND C T",
            "NOT T J",
            "AND D J",
            "WALK"
        ).Last();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
// J = (Â¬A âˆ¨ Â¬B âˆ¨ Â¬C) âˆ§ D âˆ§ (H âˆ¨ E)
        // same as part 1, but also check that D is not a dead end
        var output = new IntCodeMachine(Input).Run(
            "OR A T",
            "AND B T",
            "AND C T",
            "NOT T J",
            "AND D J",
            "OR H T",
            "OR E T",
            "AND T J",
            "RUN"
        ).Last();
        return output;
    }
}



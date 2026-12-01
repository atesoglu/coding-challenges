using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 2 scenario: Dive.
/// This class implements Advent of Code 2021 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: Dive")]
public class Day02Dive
{
    private static int PartOneExpectedResult => 2102357;
    private static int PartTwoExpectedResult => 2101031224;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day02Dive-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Parse(Input)
            .Aggregate(
                new State1(0, 0),
                (state, step) => step.Dir switch
                {
                    'f' => state with { X = state.X + step.Amount },
                    'u' => state with { Y = state.Y - step.Amount },
                    'd' => state with { Y = state.Y + step.Amount },
                    _ => throw new Exception(),
                },
                res => res.X * res.Y
            );
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Parse(Input)
            .Aggregate(
                new State2(0, 0, 0),
                (state, step) => step.Dir switch
                {
                    'f' => state with
                    {
                        X = state.X + step.Amount,
                        Y = state.Y + step.Amount * state.Aim
                    },
                    'u' => state with { Aim = state.Aim - step.Amount },
                    'd' => state with { Aim = state.Aim + step.Amount },
                    _ => throw new Exception(),
                },
                res => res.X * res.Y
            );
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="inputText">The inputText parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Input></c>.</returns>
    private static IEnumerable<Input> Parse(string inputText) =>
        from
            line in inputText.Split('\n')
        let parts = line.Split()
        select
            new Input(parts[0][0], int.Parse(parts[1]));
}

internal record Input(char Dir, int Amount);

internal record State1(int X, int Y);

internal record State2(int X, int Y, int Aim);





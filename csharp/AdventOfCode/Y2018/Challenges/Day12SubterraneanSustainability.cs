using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 12 scenario: Subterranean Sustainability.
/// This class implements Advent of Code 2018 Day 12 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 12: Subterranean Sustainability")]
public class Day12SubterraneanSustainability
{
    private static int PartOneExpectedResult => 2166;
    private static long PartTwoExpectedResult => 2100000000061;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2018", "Inputs", "Day12SubterraneanSustainability-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Iterate(20);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Iterate(50000000000);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Iterate.
    /// </summary>
    /// <param name="iterations">The iterations parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Iterate(long iterations)
    {
        var (state, rules) = Parse();

        var dLeftPos = 0L;

        while (iterations > 0)
        {
            var prevState = state;
            state = Step(state, rules);
            iterations--;
            dLeftPos = state.Left - prevState.Left;
            if (state.Pots == prevState.Pots)
            {
                state = new State { Left = state.Left + iterations * dLeftPos, Pots = state.Pots };
                break;
            }
        }

        return Enumerable.Range(0, state.Pots.Length).Select(i => state.Pots[i] == '#' ? i + state.Left : 0).Sum();
    }

    /// <summary>
    /// Executes helper logic for Step.
    /// </summary>
    /// <param name="state">The state parameter.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="rules">The rules parameter.</param>
    /// <returns>Returns the computed value as <c>State</c>.</returns>
    private static State Step(State state, Dictionary<string, string> rules)
    {
        var pots = "....." + state.Pots + ".....";
        var newPots = "";
        for (var i = 2; i < pots.Length - 2; i++)
        {
            var x = pots.Substring(i - 2, 5);
            newPots += rules.TryGetValue(x, out var nextPot) ? nextPot : ".";
        }

        var firstFlower = newPots.IndexOf("#");
        var newLeft = firstFlower + state.Left - 3;

        newPots = newPots.Substring(firstFlower);
        newPots = newPots.Substring(0, newPots.LastIndexOf("#") + 1);
        var res = new State { Left = newLeft, Pots = newPots };

        return res;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <returns>Returns the computed value as <c>(State state, Dictionary<string, string> rules)</c>.</returns>
    private static (State state, Dictionary<string, string> rules) Parse()
    {
        var state = new State { Left = 0, Pots = Lines[0].Substring("initial state: ".Length) };
        var rules = (from line in Lines.Skip(2) let parts = line.Split(" => ") select new { key = parts[0], value = parts[1] }).ToDictionary(x => x.key, x => x.value);
        return (state, rules);
    }

    private class State
    {
        public long Left;
        public string Pots;
    }
}





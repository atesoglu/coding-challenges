using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 25 scenario: The Halting Problem.
/// This class implements Advent of Code 2017 Day 25 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 25: The Halting Problem")]
public partial class Day25TheHaltingProblem
{
    private static int PartOneExpectedResult => 4385;

    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2017", "Inputs", "Day25TheHaltingProblem-input.txt"), Encoding.UTF8);

    private readonly record struct TransitionKey(char State, int ReadValue);
    private record ActionRule(int WriteValue, int MoveDirection, char NextState);
    private record TuringMachine(char InitialState, int Steps, Dictionary<TransitionKey, ActionRule> Program);

    [GeneratedRegex(@"Begin in state (?<state>\w).\s+Perform a diagnostic checksum after (?<steps>\d+) steps.")]
    private static partial Regex BlueprintHeaderRegex();

    [GeneratedRegex(@"In state (?<state>\w):\s+If the current value is 0:\s+- Write the value (?<w0>\d).\s+- Move one slot to the (?<d0>left|right).\s+- Continue with state (?<s0>\w).\s+If the current value is 1:\s+- Write the value (?<w1>\d).\s+- Move one slot to the (?<d1>left|right).\s+- Continue with state (?<s1>\w).")]
    private static partial Regex StateBlockRegex();

    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var machine = ParseTuringMachine();
        var activeTapeCells = new HashSet<int>();
        var cursor = 0;
        var currentState = machine.InitialState;

        for (var i = 0; i < machine.Steps; i++)
        {
            var currentReadValue = activeTapeCells.Contains(cursor) ? 1 : 0;

            var action = machine.Program[new TransitionKey(currentState, currentReadValue)];

            if (action.WriteValue == 1)
            {
                activeTapeCells.Add(cursor);
            }
            else
            {
                activeTapeCells.Remove(cursor);
            }

            cursor += action.MoveDirection;
            currentState = action.NextState;
        }

        return activeTapeCells.Count;
    }

    /// <summary>
    /// Parses turing Machine.
    /// </summary>
    /// <returns>Returns the computed value as <c>TuringMachine</c>.</returns>
    private static TuringMachine ParseTuringMachine()
    {
        var headerMatch = BlueprintHeaderRegex().Match(Lines[0]);
        var initialState = headerMatch.Groups["state"].Value[0];
        var totalSteps = int.Parse(headerMatch.Groups["steps"].Value);

        var program = new Dictionary<TransitionKey, ActionRule>();

        for (var i = 1; i < Lines.Length; i++)
        {
            var match = StateBlockRegex().Match(Lines[i]);
            if (!match.Success) continue;

            var state = match.Groups["state"].Value[0];

            // Map rule for reading 0
            program[new TransitionKey(state, 0)] = new ActionRule(
                WriteValue: int.Parse(match.Groups["w0"].Value),
                MoveDirection: match.Groups["d0"].Value == "left" ? -1 : 1,
                NextState: match.Groups["s0"].Value[0]
            );

            // Map rule for reading 1
            program[new TransitionKey(state, 1)] = new ActionRule(
                WriteValue: int.Parse(match.Groups["w1"].Value),
                MoveDirection: match.Groups["d1"].Value == "left" ? -1 : 1,
                NextState: match.Groups["s1"].Value[0]
            );
        }

        return new TuringMachine(initialState, totalSteps, program);
    }
}




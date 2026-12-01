using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using Signal = (string sender, string receiver, bool value);

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 20 scenario: Pulse Propagation.
/// This class implements Advent of Code 2023 Day 20 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 20: Pulse Propagation")]
public class Day20PulsePropagation
{
    private static int PartOneExpectedResult => 886347020;
    private static long PartTwoExpectedResult => 233283622908263;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day20PulsePropagation-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var gates = ParseGates(Input);
        var values = (
            from _ in Enumerable.Range(0, 1000)
            from signal in Trigger(gates)
            select signal.value
        ).ToArray();

        var output = values.Count(signalValue => signalValue) * values.Count(signalValue => !signalValue);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
// The input has a special structure. Broadcaster feeds 4 disconnected
        // substructures which are channeled into a single nand gate at the end.
        // The nand gate is connected into rx. I checked that the substructures
        // work in a loop, that has prime length. Just need to multiply them all.
        var gates = ParseGates(Input);
        var nand = gates["rx"].Inputs.Single();
        var branches = gates[nand].Inputs;

        var output = branches.Aggregate(1L, (accumulator, branch) => accumulator * LoopLength(Input, branch));
        return output;
    }

    /// <summary>
    /// Executes helper logic for Loop Length.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="output">The output parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int LoopLength(string input, string output)
    {
        var gates = ParseGates(input);
        for (var i = 1;; i++)
        {
            var signals = Trigger(gates);
            if (signals.Any(signal => signal.sender == output && signal.value))
            {
                return i;
            }
        }
    }

    // emits a button press, executes until things settle down and returns 
    // all signals for investigation.
    /// <summary>
    /// Executes helper logic for Trigger.
    /// </summary>
    /// <param name="string">The string parameter.</param>
    /// <param name="gates">The gates parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Signal></c>.</returns>
    private static IEnumerable<Signal> Trigger(Dictionary<string, Gate> gates)
    {
        var queue = new Queue<Signal>();
        queue.Enqueue(new Signal("button", "broadcaster", false));

        while (queue.TryDequeue(out var signal))
        {
            yield return signal;

            var handler = gates[signal.receiver];
            foreach (var signalT in handler.Handle(signal))
            {
                queue.Enqueue(signalT);
            }
        }
    }

    /// <summary>
    /// Parses gates.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Dictionary<string, Gate></c>.</returns>
    private static Dictionary<string, Gate> ParseGates(string input)
    {
        input += "\nrx ->"; // an extra rule for rx with no output

        var descriptions =
            from line in input.Split('\n')
            let words = Regex.Matches(line, "\\w+").Select(match => match.Value).ToArray()
            select (kind: line[0], name: words.First(), outputs: words[1..]);

        var inputs = (string name) => (
            from description in descriptions where description.outputs.Contains(name) select description.name
        ).ToArray();

        return descriptions.ToDictionary(
            description => description.name,
            description => description.kind switch
            {
                '&' => NandGate(description.name, inputs(description.name), description.outputs),
                '%' => FlipFlop(description.name, inputs(description.name), description.outputs),
                _ => Repeater(description.name, inputs(description.name), description.outputs)
            }
        );
    }

    /// <summary>
    /// Executes helper logic for Nand Gate.
    /// </summary>
    /// <param name="name">The name parameter.</param>
    /// <param name="inputs">The inputs parameter.</param>
    /// <param name="outputs">The outputs parameter.</param>
    /// <returns>Returns the computed value as <c>Gate</c>.</returns>
    private static Gate NandGate(string name, string[] inputs, string[] outputs)
    {
        // initially assign low value for each input:
        var state = inputs.ToDictionary(input => input, _ => false);

        return new Gate(inputs, (Signal signal) =>
        {
            state[signal.sender] = signal.value;
            var value = !state.Values.All(stateValue => stateValue);
            return outputs.Select(outputName => new Signal(name, outputName, value));
        });
    }

    /// <summary>
    /// Executes helper logic for Flip Flop.
    /// </summary>
    /// <param name="name">The name parameter.</param>
    /// <param name="inputs">The inputs parameter.</param>
    /// <param name="outputs">The outputs parameter.</param>
    /// <returns>Returns the computed value as <c>Gate</c>.</returns>
    private static Gate FlipFlop(string name, string[] inputs, string[] outputs)
    {
        var state = false;

        return new Gate(inputs, (Signal signal) =>
        {
            if (!signal.value)
            {
                state = !state;
                return outputs.Select(outputName => new Signal(name, outputName, state));
            }
            else
            {
                return [];
            }
        });
    }

    /// <summary>
    /// Executes helper logic for Repeater.
    /// </summary>
    /// <param name="name">The name parameter.</param>
    /// <param name="inputs">The inputs parameter.</param>
    /// <param name="outputs">The outputs parameter.</param>
    /// <returns>Returns the computed value as <c>Gate</c>.</returns>
    private static Gate Repeater(string name, string[] inputs, string[] outputs)
    {
        return new Gate(inputs, (Signal signal) =>
            from output in outputs select new Signal(name, output, signal.value)
        );
    }
}

internal record Gate(string[] Inputs, Func<Signal, IEnumerable<Signal>> Handle);





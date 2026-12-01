using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 7 scenario: evaluate a wiring circuit described by bitwise gate instructions.
/// Part 1 computes the signal on wire a; Part 2 reruns the circuit with wire b overridden by the Part 1 result.
/// </summary>
[DisplayName("Day 7: Some Assembly Required")]
public class Day07SomeAssemblyRequired
{
    private static int PartOneExpectedResult => 3176;
    private static int PartTwoExpectedResult => 14710;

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

    private class SignalState : Dictionary<string, int>;

    private class Circuit : Dictionary<string, Func<SignalState, int>>;

    private record Gate(string InstructionPattern, Func<int[], int> Evaluate);

    private static readonly Lazy<Circuit> BuildCircuitLazy = new(BuildCircuit);

    static Day07SomeAssemblyRequired()
    {
        Lines = File.ReadAllLines(Path.Combine("Y2015", "Inputs", "Day07SomeAssemblyRequired-input.txt"), Encoding.UTF8);
    }

    /// <summary>
    /// Evaluates the circuit described by the input instructions and computes the signal value
    /// for wire "a" using the initial circuit configuration. This method processes all bitwise
    /// operations and signal dependencies to determine the final output of wire "a".
    /// </summary>
    /// <returns>The computed signal value of wire "a" based on the initial circuit evaluation.</returns>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when a required wire or signal dependency is missing in the circuit definition.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the circuit contains invalid configurations or instructions that cannot be resolved.
    /// </exception>
    private static int ExecutePartOne()
    {
        var circuit = BuildCircuitLazy.Value;
        var output = circuit["a"](new SignalState());

        return output;
    }

    /// <summary>
    /// Recomputes the value of wire "a" in the circuit based on updated signal states,
    /// where the output of wire "a" from Part 1 is used as the input for wire "b".
    /// This ensures the circuit behaves according to the new constraints set for Part 2.
    /// </summary>
    /// <returns>The newly computed signal value of wire "a" after updating the circuit configuration using Part 1's result.</returns>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when a required wire is not present in the circuit or cannot be resolved due to missing dependencies.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the circuit contains invalid or contradictory instructions that cannot be properly evaluated.
    /// </exception>
    private static int ExecutePartTwo()
    {
        var circuit = BuildCircuitLazy.Value;
        var output = circuit["a"](new SignalState { ["b"] = circuit["a"](new SignalState()) });

        return output;
    }

    /// <summary>
    /// Constructs a circuit by parsing a set of textual instructions describing wire connections and logic gates.
    /// Each line is matched against predefined gate patterns, and the circuit is configured accordingly.
    /// </summary>
    /// <returns>A configured circuit ready to evaluate signals based on the defined wiring and gate operations.</returns>
    /// <exception cref="Exception">Thrown when an instruction line cannot be parsed or matched to a known gate pattern.</exception>
    private static Circuit BuildCircuit()
    {
        var circuit = new Circuit();

        var gates = new[]
        {
            new Gate(@"(\w+) AND (\w+) -> (\w+)", pin => pin[0] & pin[1]),
            new Gate(@"(\w+) OR (\w+) -> (\w+)", pin => pin[0] | pin[1]),
            new Gate(@"(\w+) RSHIFT (\w+) -> (\w+)", pin => pin[0] >> pin[1]),
            new Gate(@"(\w+) LSHIFT (\w+) -> (\w+)", pin => pin[0] << pin[1]),
            new Gate(@"NOT (\w+) -> (\w+)", pin => ~pin[0]),
            new Gate(@"(\w+) -> (\w+)", pin => pin[0])
        };

        foreach (var line in Lines)
        {
            var matched = gates.Any(gate => TryAddGateFromInstruction(circuit, line, gate));

            if (!matched)
            {
                throw new Exception($"Cannot parse line: {line}");
            }
        }

        return circuit;
    }

    private static bool TryAddGateFromInstruction(Circuit circuit, string line, Gate gate)
    {
        var match = Regex.Match(line, gate.InstructionPattern);
        if (!match.Success)
        {
            return false;
        }

        var parts = match.Groups.Cast<Group>().Skip(1).Select(g => g.Value).ToArray();
        var outputWire = parts.Last();
        var inputWires = parts.Take(parts.Length - 1).ToArray();

        circuit[outputWire] = state =>
        {
            if (state.TryGetValue(outputWire, out var expression))
            {
                return expression;
            }

            var inputValues = inputWires.Select(pin => int.TryParse(pin, out var i) ? i : circuit[pin](state)).ToArray();
            state[outputWire] = gate.Evaluate(inputValues);

            return state[outputWire];
        };

        return true;
    }
}
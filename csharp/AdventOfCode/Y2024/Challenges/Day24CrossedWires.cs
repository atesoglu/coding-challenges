using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2024.Challenges;

using Circuit = Dictionary<string, Gate>;

/// <summary>
/// Day 24 scenario: Crossed Wires.
/// This class implements Advent of Code 2024 Day 24 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 24: Crossed Wires")]
public class Day24CrossedWires
{
    private static long PartOneExpectedResult => 51715173446832;

    private static string PartTwoExpectedResult => "dpg,kmb,mmf,tvp,vdk,z10,z15,z25";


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day24CrossedWires-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var (inputs, circuit) = Parse(Lines);

        var outputs = from label in circuit.Keys where label.StartsWith("z") select label;

        var res = 0L;
        foreach (var label in outputs.OrderByDescending(label => label))
        {
            res = res * 2 + Eval(label, circuit, inputs);
        }

        var output = res;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var circuit = Parse(Lines).circuit;
        var output = string.Join(",", Fix(circuit).OrderBy(label => label));
        return output;
    }

    /// <summary>
    /// Executes helper logic for Eval.
    /// </summary>
    /// <param name="label">The label parameter.</param>
    /// <param name="circuit">The circuit parameter.</param>
    /// <param name="string">The string parameter.</param>
    /// <param name="inputs">The inputs parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Eval(string label, Circuit circuit, Dictionary<string, int> inputs)
    {
        if (inputs.TryGetValue(label, out var res))
        {
            return res;
        }
        else
        {
            return circuit[label] switch
            {
                Gate(var in1, "AND", var in2) => Eval(in1, circuit, inputs) & Eval(in2, circuit, inputs),
                Gate(var in1, "OR", var in2) => Eval(in1, circuit, inputs) | Eval(in2, circuit, inputs),
                Gate(var in1, "XOR", var in2) => Eval(in1, circuit, inputs) ^ Eval(in2, circuit, inputs),
                _ => throw new Exception(circuit[label].ToString()),
            };
        }
    }

    /// <summary>
    /// Executes helper logic for Fix.
    /// </summary>
    /// <param name="circuit">The circuit parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> Fix(Circuit circuit)
    {
        var cin = Output(circuit, "x00", "AND", "y00");
        for (var i = 1; i < 45; i++)
        {
            var x = $"x{i:D2}";
            var y = $"y{i:D2}";
            var z = $"z{i:D2}";

            var xor1 = Output(circuit, x, "XOR", y);
            var and1 = Output(circuit, x, "AND", y);
            var xor2 = Output(circuit, cin, "XOR", xor1);
            var and2 = Output(circuit, cin, "AND", xor1);

            if (xor2 == null && and2 == null)
            {
                return SwapAndFix(circuit, xor1, and1);
            }

            var carry = Output(circuit, and1, "OR", and2);
            if (xor2 != z)
            {
                return SwapAndFix(circuit, z, xor2);
            }
            else
            {
                cin = carry;
            }
        }

        return [];
    }

    /// <summary>
    /// Executes helper logic for Swap And Fix.
    /// </summary>
    /// <param name="circuit">The circuit parameter.</param>
    /// <param name="out1">The out1 parameter.</param>
    /// <param name="out2">The out2 parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> SwapAndFix(Circuit circuit, string out1, string out2)
    {
        (circuit[out1], circuit[out2]) = (circuit[out2], circuit[out1]);
        return Fix(circuit).Concat([out1, out2]);
    }

    /// <summary>
    /// Executes helper logic for Output.
    /// </summary>
    /// <param name="circuit">The circuit parameter.</param>
    /// <param name="x">The x parameter.</param>
    /// <param name="kind">The kind parameter.</param>
    /// <param name="y">The y parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string Output(Circuit circuit, string x, string kind, string y) =>
        circuit.SingleOrDefault(pair =>
            (pair.Value.In1 == x && pair.Value.Kind == kind && pair.Value.In2 == y) ||
            (pair.Value.In1 == y && pair.Value.Kind == kind && pair.Value.In2 == x)
        ).Key;

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <returns>Returns the computed value as <c>(Dictionary<string, int> inputs, Circuit circuit)</c>.</returns>
    private static (Dictionary<string, int> inputs, Circuit circuit) Parse(IEnumerable<string> lines)
    {
        var inputs = new Dictionary<string, int>();
        var circuit = new Circuit();

        var inputText = string.Join("\n", lines);
        var blocks = inputText.Split("\n\n");

        foreach (var line in blocks[0].Split("\n"))
        {
            var parts = line.Split(": ");
            inputs.Add(parts[0], int.Parse(parts[1]));
        }

        foreach (var line in blocks[1].Split("\n"))
        {
            var parts = Regex.Matches(line, "[a-zA-z0-9]+").Select(m => m.Value).ToArray();
            circuit.Add(parts[3], new Gate(In1: parts[0], Kind: parts[1], In2: parts[2]));
        }

        return (inputs, circuit);
    }
}

internal record struct Gate(string In1, string Kind, string In2);





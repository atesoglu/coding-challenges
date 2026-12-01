using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 13 scenario: Packet Scanners.
/// This class implements Advent of Code 2017 Day 13 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 13: Packet Scanners")]
public class Day13PacketScanners
{
    private static int PartOneExpectedResult => 2160;
    private static int PartTwoExpectedResult => 3907470;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day13PacketScanners-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Severities(Parse(Input), 0).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var layers = Parse(Input);

        var output = Enumerable
            .Range(0, int.MaxValue)
            .First(n => !Severities(layers, n).Any());
        return output;
    }


    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Layers</c>.</returns>
    private static Layers Parse(string input) =>
        new Layers(
            from line in input.Split('\n')
            let parts = Regex.Split(line, ": ").Select(int.Parse).ToArray()
            select (parts[0], parts[1])
        );

    /// <summary>
    /// Executes helper logic for Severities.
    /// </summary>
    /// <param name="layers">The layers parameter.</param>
    /// <param name="currentTime">The currentTime parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<int></c>.</returns>
    private static IEnumerable<int> Severities(Layers layers, int currentTime)
    {
        var packetPos = 0;
        foreach (var layer in layers)
        {
            currentTime += layer.depth - packetPos;
            packetPos = layer.depth;
            var scannerPos = currentTime % (2 * layer.range - 2);
            if (scannerPos == 0)
            {
                yield return layer.depth * layer.range;
            }
        }
    }

    private class Layers : List<(int depth, int range)>
    {
        public Layers(IEnumerable<(int depth, int range)> layers) : base(layers)
        {
        }
    }
}





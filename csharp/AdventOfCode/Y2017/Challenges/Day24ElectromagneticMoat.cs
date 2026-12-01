using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 24 scenario: Electromagnetic Moat.
/// This class implements Advent of Code 2017 Day 24 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 24: Electromagnetic Moat")]
public class Day24ElectromagneticMoat
{
    private static int PartOneExpectedResult => 1868;
    private static int PartTwoExpectedResult => 1841;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2017", "Inputs", "Day24ElectromagneticMoat-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = StrongestBridge(Input, (a, b) => a.strength - b.strength);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = StrongestBridge(Input, (a, b) => a.CompareTo(b));
        return output;
    }


    /// <summary>
    /// Executes helper logic for Strongest Bridge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="length">The length parameter.</param>
    /// <param name="length">The length parameter.</param>
    /// <param name="compare">The compare parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int StrongestBridge(string input, Func<(int length, int strength), (int length, int strength), int> compare)
    {
        (int length, int strength) Fold(int pinIn, HashSet<Component> components)
        {
            var strongest = (0, 0);
            foreach (var component in components.ToList())
            {
                var pinOut =
                    pinIn == component.PinA ? component.PinB :
                    pinIn == component.PinB ? component.PinA :
                    -1;

                if (pinOut != -1)
                {
                    components.Remove(component);
                    var curr = Fold(pinOut, components);
                    (curr.length, curr.strength) = (curr.length + 1, curr.strength + component.PinA + component.PinB);
                    strongest = compare(curr, strongest) > 0 ? curr : strongest;
                    components.Add(component);
                }
            }

            return strongest;
        }

        return Fold(0, Parse(input)).strength;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>HashSet<Component></c>.</returns>
    private static HashSet<Component> Parse(string input)
    {
        var components = new HashSet<Component>();
        foreach (var line in input.Split('\n'))
        {
            var parts = line.Split('/');
            components.Add(new Component { PinA = int.Parse(parts[0]), PinB = int.Parse(parts[1]) });
        }

        return components;
    }

    private class Component
    {
        public int PinA;
        public int PinB;
    }
}





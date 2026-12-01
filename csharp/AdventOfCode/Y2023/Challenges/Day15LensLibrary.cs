using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2023.Challenges;

/// <summary>
/// Day 15 scenario: Lens Library.
/// This class implements Advent of Code 2023 Day 15 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 15: Lens Library")]
public class Day15LensLibrary
{
    private static int PartOneExpectedResult => 513643;
    private static int PartTwoExpectedResult => 265345;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2023", "Inputs", "Day15LensLibrary-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Input.Split(',').Select(Hash).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = ParseSteps(Input).Aggregate(MakeBoxes(256), UpdateBoxes, GetFocusingPower);
        return output;
    }

    /// <summary>
    /// Updates boxes.
    /// </summary>
    /// <param name="boxes">The boxes parameter.</param>
    /// <param name="step">The step parameter.</param>
    /// <returns>Returns the computed value as <c>List<Lens>[]</c>.</returns>
    private static List<Lens>[] UpdateBoxes(List<Lens>[] boxes, Step step)
    {
        var box = boxes[Hash(step.Label)];
        var lensIndex = box.FindIndex(lens => lens.Label == step.Label);

        if (!step.FocalLength.HasValue && lensIndex >= 0)
        {
            box.RemoveAt(lensIndex);
        }
        else if (step.FocalLength.HasValue && lensIndex >= 0)
        {
            box[lensIndex] = new Lens(step.Label, step.FocalLength.Value);
        }
        else if (step.FocalLength.HasValue && lensIndex < 0)
        {
            box.Add(new Lens(step.Label, step.FocalLength.Value));
        }

        return boxes;
    }

    /// <summary>
    /// Parses steps.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Step></c>.</returns>
    private static IEnumerable<Step> ParseSteps(string input)
    {
        return input.Split(',').Select(item => new { item, parts = item.Split('-', '=') }).Select(@t => new Step(@t.parts[0], @t.parts[1] == "" ? null : int.Parse(@t.parts[1])));
    }

    private static List<Lens>[] MakeBoxes(int count) => Enumerable.Range(0, count).Select(_ => new List<Lens>()).ToArray();

    private static int GetFocusingPower(List<Lens>[] boxes) => Enumerable.Range(0, boxes.Length).SelectMany(ibox => Enumerable.Range(0, boxes[ibox].Count), (ibox, ilens) => (ibox + 1) * (ilens + 1) * boxes[ibox][ilens].FocalLength).Sum();

    private static int Hash(string text) => text.Aggregate(0, (hash, value) => (hash + value) * 17 % 256);


    private record Lens(string Label, int FocalLength);

    private record Step(string Label, int? FocalLength);
}




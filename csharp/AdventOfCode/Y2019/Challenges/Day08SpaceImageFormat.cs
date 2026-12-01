using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 8 scenario: Space Image Format.
/// This class implements Advent of Code 2019 Day 8 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 8: Space Image Format")]
public class Day08SpaceImageFormat
{
    private static int PartOneExpectedResult => 2904;

    private static string PartTwoExpectedResult => "HGBCF";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day08SpaceImageFormat-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var zeroMin = int.MaxValue;
        var checksum = 0;
        foreach (var layer in Layers(Input))
        {
            var zero = layer.Count(item => item == 0);
            var ones = layer.Count(item => item == 1);
            var twos = layer.Count(item => item == 2);

            if (zeroMin > zero)
            {
                zeroMin = zero;
                checksum = ones * twos;
            }
        }

        var output = checksum;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var img = new char[6 * 25];
        foreach (var layer in Layers(Input).Reverse())
        {
            for (var i = 0; i < img.Length; i++)
            {
                img[i] = layer[i] switch
                {
                    0 => ' ',
                    1 => '#',
                    _ => img[i]
                };
            }
        }

        var output = string.Join("", img.Chunk(25).Select(line => string.Join("", line) + "\n")).ToScreenText().ToString();
        return output;
    }

    private static int[][] Layers(string input) => input.Select(ch => ch - '0').Chunk(6 * 25).ToArray();
}



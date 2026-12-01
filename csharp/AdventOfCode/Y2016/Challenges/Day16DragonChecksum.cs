using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 16 scenario: Dragon Checksum.
/// This class implements Advent of Code 2016 Day 16 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 16: Dragon Checksum")]
public class Day16DragonChecksum
{
    private static string PartOneExpectedResult => "10010010110011010";

    private static string PartTwoExpectedResult => "01010100101011100";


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day16DragonChecksum-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
        var output = Checksum(Input, 272);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>string</c>.</returns>
    private static string ExecutePartTwo()
    {
        var output = Checksum(Input, 35651584);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Checksum.
    /// </summary>
    /// <param name="data">The data parameter.</param>
    /// <param name="length">The length parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string Checksum(string data, int length)
    {
        // 1. Fill data to required length
        while (data.Length < length)
        {
            var currentData = data;
            var reversedInvertedData = string.Join("", currentData.Reverse().Select(ch => ch == '0' ? '1' : '0'));
            data = currentData + "0" + reversedInvertedData;
        }

        data = data.Substring(0, length);

        // 2. Compute checksum until odd length
        while (data.Length % 2 == 0)
        {
            var checksumBuilder = new StringBuilder();
            for (var i = 0; i < data.Length; i += 2)
            {
                checksumBuilder.Append(data[i] == data[i + 1] ? '1' : '0');
            }

            data = checksumBuilder.ToString();
        }

        return data;
    }
}





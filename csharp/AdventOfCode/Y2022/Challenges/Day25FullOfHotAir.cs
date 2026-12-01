using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2022.Challenges;

/// <summary>
/// Day 25 scenario: Full Of Hot Air.
/// This class implements Advent of Code 2022 Day 25 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 25: Full Of Hot Air")]
public class Day25FullOfHotAir
{
    private static string PartOneExpectedResult => "2=01-0-2-0=-0==-1=01";


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static string _input = File.ReadAllText(Path.Combine("Y2022", "Inputs", "Day25FullOfHotAir-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>string</c>.</returns>
    private static string ExecutePartOne()
    {
// Normalize line endings to just "\n"
        _input = _input.Replace("\r\n", "\n").TrimEnd();

        var output = LongToSnafu(_input.Split("\n").Select(SnafuToLong).Sum());
        return output;
    }


    // This is just string to number conversion in base 5
    // with the two special digits that's worth -2 and -1.
    /// <summary>
    /// Executes helper logic for Snafu To Long.
    /// </summary>
    /// <param name="snafu">The snafu parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long SnafuToLong(string snafu)
    {
        var res = 0L;
        foreach (var digit in snafu)
        {
            res = res * 5;
            switch (digit)
            {
                case '=': res += -2; break;
                case '-': res += -1; break;
                case '0': res += 0; break;
                case '1': res += 1; break;
                case '2': res += 2; break;
            }
        }

        return res;
    }

    // Snafu numbers have digits -2, -1, 0, 1 and 2, so this is almost 
    // standard base 5 conversion, but when dealing with digits 3 and 4 we 
    // need to increment the higher decimal place so that we have
    // something to subtract 2 and 1 from.
    /// <summary>
    /// Executes helper logic for Long To Snafu.
    /// </summary>
    /// <param name="value">The value parameter.</param>
    /// <returns>Returns the computed value as <c>string</c>.</returns>
    private static string LongToSnafu(long value)
    {
        var res = "";
        while (value > 0)
        {
            switch (value % 5)
            {
                case 0: res = '0' + res; break;
                case 1: res = '1' + res; break;
                case 2: res = '2' + res; break;
                // add 5 and emit -2 because 3 = 5 -2
                case 3:
                    value += 5;
                    res = '=' + res;
                    break;
                // add 5 and emit -1 because 4 = 5 -1
                case 4:
                    value += 5;
                    res = '-' + res;
                    break;
            }

            value /= 5;
        }

        return res;
    }
}





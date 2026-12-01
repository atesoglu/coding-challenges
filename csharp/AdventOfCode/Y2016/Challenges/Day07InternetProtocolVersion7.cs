using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 7 scenario: Internet Protocol Version 7.
/// This class implements Advent of Code 2016 Day 7 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 7: Internet Protocol Version 7")]
public class Day07InternetProtocolVersion7
{
    private static int PartOneExpectedResult => 110;
    private static int PartTwoExpectedResult => 242;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day07InternetProtocolVersion7-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Input.Split('\n').Count(Tls);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Input.Split('\n').Count(Ssl);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Tls.
    /// </summary>
    /// <param name="ipAddress">The ipAddress parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Tls(string ipAddress) =>
        Classify(ipAddress).Any(section => !section.isBracketed && Abba(section.text).Any()) &&
        Classify(ipAddress).All(section => !section.isBracketed || !Abba(section.text).Any());

    /// <summary>
    /// Executes helper logic for Ssl.
    /// </summary>
    /// <param name="ipAddress">The ipAddress parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Ssl(string ipAddress) => (
        from outerSection in Classify(ipAddress)
        from innerSection in Classify(ipAddress)
        where !outerSection.isBracketed && innerSection.isBracketed
        from aba in Aba(outerSection.text)
        let bab = $"{aba[1]}{aba[0]}{aba[1]}"
        where innerSection.text.Contains(bab)
        select true
    ).Any();

    /// <summary>
    /// Executes helper logic for Classify.
    /// </summary>
    /// <param name="ipAddress">The ipAddress parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<(string text, bool isBracketed)></c>.</returns>
    private static IEnumerable<(string text, bool isBracketed)> Classify(string ipAddress)
    {
        var currentSection = "";
        for (var i = 0; i < ipAddress.Length; i++)
        {
            var currentChar = ipAddress[i];
            if (currentChar == '[')
            {
                yield return (currentSection, false);
                currentSection = "";
            }
            else if (currentChar == ']')
            {
                yield return (currentSection, true);
                currentSection = "";
            }
            else
            {
                currentSection += currentChar;
            }
        }

        if (currentSection != "")
            yield return (currentSection, false);
    }

    /// <summary>
    /// Executes helper logic for Abba.
    /// </summary>
    /// <param name="text">The text parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> Abba(string text)
    {
        for (var i = 0; i < text.Length - 3; i++)
        {
            if (text[i + 2] == text[i + 1] && text[i] == text[i + 3] && text[i] != text[i + 2])
                yield return text.Substring(i, 4);
        }
    }

    /// <summary>
    /// Executes helper logic for Aba.
    /// </summary>
    /// <param name="text">The text parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> Aba(string text)
    {
        for (var i = 0; i < text.Length - 2; i++)
        {
            if (text[i] == text[i + 2] && text[i] != text[i + 1])
                yield return text.Substring(i, 3);
        }
    }
}





using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2024.Challenges;

/// <summary>
/// Day 7 scenario: Bridge Repair.
/// This class implements Advent of Code 2024 Day 7 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 7: Bridge Repair")]
public class Day07BridgeRepair
{
    private static long PartOneExpectedResult => 4555081946288;
    private static long PartTwoExpectedResult => 227921760109726;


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

    private static readonly string[] Lines = File.ReadAllLines(Path.Combine("Y2024", "Inputs", "Day07BridgeRepair-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Filter(Lines, CheckWithMultiplyAndAdd).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Filter(Lines, CheckWithConcatMultiplyAdd).Sum();
        return output;
    }


    /// <summary>
    /// Filters this helper operation.
    /// </summary>
    /// <param name="lines">The lines parameter.</param>
    /// <param name="long">The long parameter.</param>
    /// <param name="long">The long parameter.</param>
    /// <param name="check">The check parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<long></c>.</returns>
    private static IEnumerable<long> Filter(IEnumerable<string> lines, Func<long, long, List<long>, bool> check) =>
        from line in lines
        let parts = Regex.Matches(line, @"\d+").Select(m => long.Parse(m.Value))
        let target = parts.First()
        let numbers = parts.Skip(1).ToList()
        where check(target, numbers[0], numbers[1..])
        select target;

    /// <summary>
    /// Executes helper logic for Check With Multiply And Add.
    /// </summary>
    /// <param name="target">The target parameter.</param>
    /// <param name="acc">The acc parameter.</param>
    /// <param name="nums">The nums parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool CheckWithMultiplyAndAdd(long target, long acc, List<long> nums) =>
        nums switch
        {
            [] => target == acc,
            _ => CheckWithMultiplyAndAdd(target, acc * nums[0], nums[1..]) ||
                 CheckWithMultiplyAndAdd(target, acc + nums[0], nums[1..])
        };

    /// <summary>
    /// Executes helper logic for Check With Concat Multiply Add.
    /// </summary>
    /// <param name="target">The target parameter.</param>
    /// <param name="acc">The acc parameter.</param>
    /// <param name="nums">The nums parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool CheckWithConcatMultiplyAdd(long target, long acc, List<long> nums) =>
        nums switch
        {
            _ when acc > target => false,
            [] => target == acc,
            _ => CheckWithConcatMultiplyAdd(target, long.Parse($"{acc}{nums[0]}"), nums[1..]) ||
                 CheckWithConcatMultiplyAdd(target, acc * nums[0], nums[1..]) ||
                 CheckWithConcatMultiplyAdd(target, acc + nums[0], nums[1..])
        };
}





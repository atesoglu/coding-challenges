using System.ComponentModel;
using System.Text;
using System.Text.Json;

namespace AdventOfCode.Y2015.Challenges;

/// <summary>
/// Day 12 scenario: sum numbers in a JSON document.
/// Part 1 sums every number; Part 2 ignores any object containing the value 'red'.
/// </summary>
[DisplayName("Day 12: JSAbacusFramework.io")]
public class Day12JsAbacusFrameworkIo
{
    private static int PartOneExpectedResult => 191164;
    private static int PartTwoExpectedResult => 87842;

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

    private static readonly JsonElement JsonRootElement;

    static Day12JsAbacusFrameworkIo()
    {
        var input = File.ReadAllText(Path.Combine("Y2015", "Inputs", "Day12JSAbacusFrameworkIo-input.txt"), Encoding.UTF8);
        JsonRootElement = JsonDocument.Parse(input).RootElement;
    }

    /// <summary>
    /// Processes the entire JSON document and computes the sum of all numeric values.
    /// This method considers all numbers in the JSON document, including those in nested structures,
    /// and does not apply any filtering or exclusions (e.g., skipping "red" objects).
    /// </summary>
    /// <returns>The total sum of all numeric values in the JSON document as an integer.</returns>
    private static int ExecutePartOne()
    {
        var output = Traverse(JsonRootElement, false);

        return output;
    }

    /// <summary>
    /// Processes the entire JSON document and computes the sum of all numeric values,
    /// excluding any objects (and their nested elements) that contain the value "red".
    /// This method considers all other numbers in the JSON document, including those in nested structures.
    /// </summary>
    /// <returns>The total sum of all qualifying numeric values in the JSON document as an integer.</returns>
    private static int ExecutePartTwo()
    {
        var output = Traverse(JsonRootElement, true);

        return output;
    }

    /// <summary>
    /// Recursively traverses a JSON element to compute the sum of all numeric values.
    /// Depending on the specified behavior, it can skip objects containing the value "red."
    /// </summary>
    /// <param name="element">The root JSON element to traverse.</param>
    /// <param name="skipRedObjects">
    /// A boolean value indicating whether objects containing the value "red" should be skipped
    /// along with their nested elements. Pass "true" to enable this behavior; otherwise, pass "false."
    /// </param>
    /// <returns>The sum of all numeric values in the JSON element, filtered based on the specified behavior.</returns>
    private static int Traverse(JsonElement element, bool skipRedObjects) => element.ValueKind switch
    {
        JsonValueKind.Number => element.GetInt32(),
        JsonValueKind.Array => element.EnumerateArray().Sum(e => Traverse(e, skipRedObjects)),
        JsonValueKind.Object => skipRedObjects && element.EnumerateObject().Any(p => p.Value.ValueKind == JsonValueKind.String && p.Value.GetString() == "red")
            ? 0
            : element.EnumerateObject().Sum(p => Traverse(p.Value, skipRedObjects)),

        _ => 0
    };
}
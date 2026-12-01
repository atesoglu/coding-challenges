using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2025.Challenges;

/// <summary>
/// Day 12 scenario: Christmas Tree Farm.
/// This class implements Advent of Code 2025 Day 12 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 12: Christmas Tree Farm")]
public class Day12ChristmasTreeFarm
{
    private static int PartOneExpectedResult => 521;


    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2025", "Inputs", "Day12ChristmasTreeFarm-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var blocks = Input.Replace("\r\n", "\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

        var treeBlocks = blocks[..^1];
        var todoBlock = blocks[^1];

        var areas = treeBlocks.Select(blockText => blockText.Count(cell => cell == '#')).ToArray();

        var todos = ParseTodos(todoBlock);

        var output = 0;

        foreach (var todo in todos)
        {
            var requiredArea = 0;

            for (var i = 0; i < todo.Counts.Length; i++)
            {
                requiredArea += todo.Counts[i] * areas[i];
            }

            if (requiredArea <= todo.Width * todo.Height)
            {
                output++;
            }
        }

        return output;
    }

    /// <summary>
    /// Parses todos.
    /// </summary>
    /// <param name="block">The block parameter.</param>
    /// <returns>Returns the computed value as <c>Todo[]</c>.</returns>
    private static Todo[] ParseTodos(string block)
    {
        var lines = block.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var todos = new List<Todo>();

        foreach (var line in lines)
        {
            var nums = Regex.Matches(line, @"\d+").Select(m => int.Parse(m.Value)).ToArray();
            if (nums.Length < 2)
            {
                continue;
            }

            var width = nums[0];
            var height = nums[1];
            var counts = nums.Skip(2).ToArray();

            todos.Add(new Todo(width, height, counts));
        }

        return todos.ToArray();
    }

    private record Todo(int Width, int Height, int[] Counts);
}




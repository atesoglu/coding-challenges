using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2020.Challenges;

/// <summary>
/// Day 16 scenario: Ticket Translation.
/// This class implements Advent of Code 2020 Day 16 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 16: Ticket Translation")]
public class Day16TicketTranslation
{
    private static int PartOneExpectedResult => 24110;
    private static long PartTwoExpectedResult => 6766503490793;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2020", "Inputs", "Day16TicketTranslation-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var problem = Parse(Input);
        // add the values that cannot be associated with any of the fields

        var output = (
            from ticket in problem.Tickets
            from value in ticket
            where !FieldCandidates(problem.Fields, value).Any()
            select value
        ).Sum();
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var problem = Parse(Input);
        // keep valid tickets only
        var tickets = (
            from ticket in problem.Tickets
            where ticket.All(value => FieldCandidates(problem.Fields, value).Any())
            select ticket
        ).ToArray();

        // The problem is set up in a way that we can always find a column
        // that has just one field-candidate left.

        var fields = problem.Fields.ToHashSet();
        var columns = Enumerable.Range(0, fields.Count).ToHashSet();

        var res = 1L;
        while (columns.Any())
        {
            foreach (var column in columns)
            {
                var valuesInColumn = (from ticket in tickets select ticket[column]).ToArray();
                var candidates = FieldCandidates(fields, valuesInColumn);
                if (candidates.Length == 1)
                {
                    var field = candidates.Single();
                    fields.Remove(field);
                    columns.Remove(column);
                    if (field.Name.StartsWith("departure"))
                    {
                        res *= valuesInColumn.First();
                    }

                    break;
                }
            }
        }

        var output = res;
        return output;
    }


    private static Field[] FieldCandidates(IEnumerable<Field> fields, params int[] values) => fields.Where(field => values.All(field.IsValid)).ToArray();

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>Problem</c>.</returns>
    private static Problem Parse(string input)
    {
        // Normalize line endings to just "\n"
        input = input.Replace("\r\n", "\n").TrimEnd();

        int[] ParseNumbers(string line) => (
            from m in Regex.Matches(line, "\\d+") // take the consecutive ranges of digits
            select int.Parse(m.Value) // convert them to numbers
        ).ToArray();

        var blocks = (
            from block in input.Split("\n\n") // blocks are delimited by empty lines
            select block.Split("\n") // convert them to lines
        ).ToArray();

        var fields = (
            from line in blocks.First() // line <- ["departure location: 49-920 or 932-950", ...]
            let bounds = ParseNumbers(line) // bounds = [49, 920, 932, 950]
            select
                new Field(
                    line.Split(":")[0], // "departure location"
                    n =>
                        n >= bounds[0] && n <= bounds[1] ||
                        n >= bounds[2] && n <= bounds[3]
                )
        ).ToArray();

        var tickets = (
            from block in blocks.Skip(1) // ticket information is in the second and third blocks 
            let numbers = block.Skip(1) // skip "your ticket:" / "nearby tickets:"
            from line in numbers // line <- ["337,687,...", "223,323,...", ...]
            select ParseNumbers(line) // [337, 687, 607]
        ).ToArray();

        return new Problem(fields, tickets);
    }

    internal record Field(string Name, Func<int, bool> IsValid);

    internal record Problem(Field[] Fields, int[][] Tickets);
}





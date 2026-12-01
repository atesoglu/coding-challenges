using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 25 scenario: Cryostasis.
/// This class implements Advent of Code 2019 Day 25 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 25: Cryostasis")]
public class Day25Cryostasis
{
    private static long PartOneExpectedResult => 268468864L;

    [Fact]
    public void VerifyPartOneResult()
    {
        var actual = ExecutePartOne();
        Assert.Equal(PartOneExpectedResult, actual);
    }

    //------------------------------------- Solution -------------------------------------//

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day25Cryostasis-input.txt"), Encoding.UTF8);

    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var securityRoom = "== Security Checkpoint ==";
        var icm = new IntCodeMachine(Input);
        var description = icm.Run().ToAscii();

        VisitRooms(securityRoom, icm, description, args =>
        {
            foreach (var item in args.items)
            {
                if (item != "infinite loop")
                {
                    var takeCmd = "take " + item;
                    var clone = icm.Clone();
                    clone.Run(takeCmd);
                    if (!clone.Halted() && Inventory(clone).Contains(item))
                    {
                        icm.Run(takeCmd);
                    }
                }
            }

            return null;
        });

        var door = VisitRooms(securityRoom, icm, description, args => args.room == securityRoom ? args.doors.Single(door => door != ReverseDir(args.doorTaken)) : null);

        var r = new Random();

        void TakeOrDrop(string cmd, List<string> from, List<string> destination)
        {
            var i = r.Next(from.Count);
            var item = from[i];
            from.RemoveAt(i);
            destination.Add(item);
            icm.Run(cmd + " " + item);
        }

        var inventory = Inventory(icm).ToList();
        var floor = new List<string>();
        while (true)
        {
            var output = icm.Run(door).ToAscii();
            if (output.Contains("heavier"))
            {
                TakeOrDrop("take", floor, inventory);
            }
            else if (output.Contains("lighter"))
            {
                TakeOrDrop("drop", inventory, floor);
            }
            else
            {
                return long.Parse(Regex.Match(output, @"\d+").Value);
            }
        }
    }

    private static List<string> _directions = new List<string>() { "south", "east", "west", "north" };

    private static string ReverseDir(string direction) => _directions[3 - _directions.IndexOf(direction)];

    private static string VisitRooms(string securityRoom, IntCodeMachine icm, string description, Func<(IEnumerable<string> items, string room, string doorTaken, IEnumerable<string> doors), string> callback
    )
    {
        var roomsSeen = new HashSet<string>();

        string Dfs(string description, string doorTaken)
        {
            var room = description.Split("\n").Single(x => x.Contains("=="));
            var listing = GetListItems(description).ToHashSet();
            var doors = listing.Intersect(_directions);
            var items = listing.Except(doors);

            if (!roomsSeen.Contains(room))
            {
                roomsSeen.Add(room);

                var res = callback((items, room, doorTaken, doors));
                if (res != null)
                {
                    return res;
                }

                if (room != securityRoom)
                {
                    foreach (var door in doors)
                    {
                        res = Dfs(icm.Run(door).ToAscii(), door);
                        if (res != null)
                        {
                            return res;
                        }

                        icm.Run(ReverseDir(door));
                    }
                }
            }

            return null;
        }

        return Dfs(description, null);
    }

    private static IEnumerable<string> Inventory(IntCodeMachine icm) => GetListItems(icm.Run("inv").ToAscii());

    /// <summary>
    /// Gets list Items.
    /// </summary>
    /// <param name="description">The description parameter.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<string></c>.</returns>
    private static IEnumerable<string> GetListItems(string description)
    {
        return description.Split("\n").Where(line => line.StartsWith("- ")).Select(line => line.Substring(2));
    }
}




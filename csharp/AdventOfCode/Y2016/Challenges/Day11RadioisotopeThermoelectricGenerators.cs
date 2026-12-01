using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2016.Challenges;

/// <summary>
/// Day 11 scenario: Radioisotope Thermoelectric Generators.
/// This class implements Advent of Code 2016 Day 11 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 11: Radioisotope Thermoelectric Generators")]
public class Day11RadioisotopeThermoelectricGenerators
{
    private static int PartOneExpectedResult => 33;
    private static int PartTwoExpectedResult => 57;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2016", "Inputs", "Day11RadioisotopeThermoelectricGenerators-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = Solve(Parse(Input));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = Solve(Parse(Input)
            .AddGenerator(0, Element.Elerium).AddChip(0, Element.Elerium)
            .AddGenerator(0, Element.Dilithium).AddChip(0, Element.Dilithium)
        );
        return output;
    }

    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="state">The state parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int Solve(ulong state)
    {
        var steps = 0;
        var seen = new HashSet<ulong>();
        var queue = new Queue<(int steps, ulong state)>();
        queue.Enqueue((0, state));
        while (queue.Any())
        {
            (steps, state) = queue.Dequeue();

            if (state.Final())
            {
                return steps;
            }

            foreach (var nextState in state.NextStates())
            {
                if (!seen.Contains(nextState))
                {
                    queue.Enqueue((steps + 1, nextState));
                    seen.Add(nextState);
                }
            }
        }

        return 0;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>ulong</c>.</returns>
    private static ulong Parse(string input)
    {
        var nextMask = 1;
        var elementToMask = new Dictionary<string, int>();

        int Mask(string element)
        {
            if (!elementToMask.ContainsKey(element))
            {
                if (elementToMask.Count == 5)
                {
                    throw new NotImplementedException();
                }

                elementToMask[element] = nextMask;
                nextMask <<= 1;
            }

            return elementToMask[element];
        }

        ulong state = 0;
        var floor = 0;
        foreach (var line in input.Split('\n'))
        {
            var chips = (from match in Regex.Matches(line, @"(\w+)-compatible")
                let element = match.Groups[1].Value
                select Mask(element)).Sum();

            var generators = (from match in Regex.Matches(line, @"(\w+) generator")
                let element = match.Groups[1].Value
                select Mask(element)).Sum();
            state = state.SetFloor(floor, (ulong)chips, (ulong)generators);
            floor++;
        }

        return state;
    }
}

internal static class StateExtensions
{
    private const int elementCount = 7; // now supports 7 elements
    private const int itemsPerFloor = 2 * elementCount;
    private const int floorCount = 4;
    private const int elevatorBits = 2; // 0..3 floors, need 2 bits

    // floor bit offsets
    private static int[] _floorShift = Enumerable.Range(0, floorCount).Select(floorIndex => floorIndex * itemsPerFloor).ToArray();
    private const int elevatorShift = floorCount * itemsPerFloor;

    // mask for clearing elevator bits
    private const ulong elevatorMask = ~((1UL << elevatorBits) - 1UL << elevatorShift);

    // mask for extracting chips/generators
    /// <summary>
    /// Executes helper logic for Floor Mask.
    /// </summary>
    /// <param name="floor">The floor parameter.</param>
    /// <returns>Returns the computed value as <c>ulong</c>.</returns>
    private static ulong FloorMask(int floor) => ((1UL << itemsPerFloor) - 1UL) << _floorShift[floor];

    public static ulong SetFloor(this ulong state, int floor, ulong chips, ulong generators) =>
        (state & ~FloorMask(floor)) |
        ((generators | (chips << elementCount)) << _floorShift[floor]);

    public static ulong GetElevator(this ulong state) =>
        (state >> elevatorShift) & ((1UL << elevatorBits) - 1);

    public static ulong SetElevator(this ulong state, ulong elevator) =>
        (state & elevatorMask) | (elevator << elevatorShift);

    public static ulong GetChips(this ulong state, int floor) =>
        (state >> (_floorShift[floor] + elementCount)) & ((1UL << elementCount) - 1);

    public static ulong GetGenerators(this ulong state, int floor) =>
        (state >> _floorShift[floor]) & ((1UL << elementCount) - 1);

    public static ulong AddChip(this ulong state, int floor, Element chip) =>
        state | ((ulong)chip << (_floorShift[floor] + elementCount));

    public static ulong AddGenerator(this ulong state, int floor, Element generator) =>
        state | ((ulong)generator << _floorShift[floor]);

    public static bool Valid(this ulong state)
    {
        for (var floor = 0; floor < floorCount; floor++)
        {
            var chips = state.GetChips(floor);
            var generators = state.GetGenerators(floor);
            var unpairedChips = chips & ~generators;
            if (unpairedChips != 0 && generators != 0) return false;
        }

        return true;
    }

    public static IEnumerable<ulong> NextStates(this ulong state)
    {
        var floor = (int)state.GetElevator();
        var chips = state.GetChips(floor);
        var generators = state.GetGenerators(floor);

        // create list of item indices (0..2*elementCount-1)
        var items = new List<int>();
        for (var i = 0; i < elementCount; i++)
        {
            if (((chips >> i) & 1) != 0) items.Add(i); // chips
            if (((generators >> i) & 1) != 0) items.Add(i + elementCount); // generators
        }

        // all combinations of 1 or 2 items
        foreach (var combo in Combinations(items, 1).Concat(Combinations(items, 2)))
        {
            foreach (var nextFloor in new[] { floor - 1, floor + 1 })
            {
                if (nextFloor < 0 || nextFloor >= floorCount) continue;

                var nextState = state;

                // remove items from current floor
                foreach (var bit in combo)
                {
                    if (bit < elementCount)
                        nextState &= ~(1UL << (_floorShift[floor] + elementCount + bit)); // chip
                    else
                        nextState &= ~(1UL << (_floorShift[floor] + bit - elementCount)); // generator
                }

                // add items to next floor
                foreach (var bit in combo)
                {
                    if (bit < elementCount)
                        nextState |= 1UL << (_floorShift[nextFloor] + elementCount + bit); // chip
                    else
                        nextState |= 1UL << (_floorShift[nextFloor] + bit - elementCount); // generator
                }

                nextState = nextState.SetElevator((ulong)nextFloor);

                if (nextState.Valid())
                    yield return nextState;
            }
        }
    }

    // helper: generate combinations of k elements
    private static IEnumerable<List<T>> Combinations<T>(List<T> list, int size)
    {
        if (size == 0) yield return new List<T>();
        else
        {
            for (var i = 0; i <= list.Count - size; i++)
            {
                foreach (var tail in Combinations(list.GetRange(i + 1, list.Count - (i + 1)), size - 1))
                {
                    tail.Insert(0, list[i]);
                    yield return tail;
                }
            }
        }
    }

    public static bool Final(this ulong state)
    {
        // all items on top floor
        for (var floor = 0; floor < floorCount - 1; floor++)
        {
            if ((state & FloorMask(floor)) != 0) return false;
        }

        return true;
    }
}

internal enum Element
{
    Thulium = 0b1,
    Plutonium = 0b10,
    Strontium = 0b100,
    Promethium = 0b1000,
    Ruthenium = 0b10000,
    Elerium = 0b100000,
    Dilithium = 0b1000000
}





using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using Packets = System.Collections.Generic.List<(long address, long x, long y)>;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 23 scenario: Category Six.
/// This class implements Advent of Code 2019 Day 23 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 23: Category Six")]
public class Day23CategorySix
{
    private static int PartOneExpectedResult => 23213;
    private static int PartTwoExpectedResult => 17874;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day23CategorySix-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = Solve(Input, false);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Solve(Input, true);
        return output;
    }


    /// <summary>
    /// Executes helper logic for Solve.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <param name="hasNat">The hasNat parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Solve(string input, bool hasNat)
    {
        var machines = (
            from address in Enumerable.Range(0, 50)
            select Nic(input, address)
        ).ToList();

        var natAddress = 255;

        if (hasNat)
        {
            machines.Add(Nat(natAddress));
        }

        var packets = new Packets();
        while (!packets.Any(packet => packet.address == natAddress))
        {
            foreach (var machine in machines)
            {
                packets = machine(packets);
            }
        }

        return packets.Single(packet => packet.address == natAddress).y;
    }

    /// <summary>
    /// Executes helper logic for Receive.
    /// </summary>
    /// <param name="packets">The packets parameter.</param>
    /// <param name="address">The address parameter.</param>
    /// <returns>Returns the computed value as <c>(List<long> data, Packets packets)</c>.</returns>
    private static (List<long> data, Packets packets) Receive(Packets packets, int address)
    {
        var filteredPackets = new Packets();
        var data = new List<long>();
        foreach (var packet in packets)
        {
            if (packet.address == address)
            {
                data.Add(packet.x);
                data.Add(packet.y);
            }
            else
            {
                filteredPackets.Add(packet);
            }
        }

        return (data, filteredPackets);
    }

    /// <summary>
    /// Executes helper logic for Nic.
    /// </summary>
    /// <param name="program">The program parameter.</param>
    /// <param name="address">The address parameter.</param>
    /// <returns>Returns the computed value as <c>Func<Packets, Packets></c>.</returns>
    private static Func<Packets, Packets> Nic(string program, int address)
    {
        var icm = new IntCodeMachine(program);
        var output = icm.Run(address);
        Debug.Assert(output.Count == 0);

        return (input) =>
        {
            var (data, packets) = Receive(input, address);
            if (!data.Any())
            {
                data.Add(-1);
            }

            var output = icm.Run(data.ToArray());
            for (var packetIndex = 0; packetIndex < output.Count; packetIndex += 3)
            {
                packets.Add((output[packetIndex], output[packetIndex + 1], output[packetIndex + 2]));
            }

            return packets;
        };
    }

    /// <summary>
    /// Executes helper logic for Nat.
    /// </summary>
    /// <param name="address">The address parameter.</param>
    /// <returns>Returns the computed value as <c>Func<Packets, Packets></c>.</returns>
    private static Func<Packets, Packets> Nat(int address)
    {
        long? yLastSent = null;
        long? x = null;
        long? y = null;
        return (input) =>
        {
            var (data, packets) = Receive(input, address);
            if (data.Any())
            {
                (x, y) = (data[^2], data[^1]);
            }

            if (packets.Count == 0)
            {
                Debug.Assert(x.HasValue && y.HasValue);
                packets.Add((y == yLastSent ? 255 : 0, x.Value, y.Value));
                yLastSent = y;
            }

            return packets;
        };
    }
}





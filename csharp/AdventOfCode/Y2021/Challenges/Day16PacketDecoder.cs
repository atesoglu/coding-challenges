using System.Collections;
using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2021.Challenges;

/// <summary>
/// Day 16 scenario: Packet Decoder.
/// This class implements Advent of Code 2021 Day 16 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 16: Packet Decoder")]
public class Day16PacketDecoder
{
    private static int PartOneExpectedResult => 904;
    private static long PartTwoExpectedResult => 200476472872;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2021", "Inputs", "Day16PacketDecoder-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var output = GetTotalVersion(GetPacket(GetReader(Input)));
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>long</c>.</returns>
    private static long ExecutePartTwo()
    {
        var output = Evaluate(GetPacket(GetReader(Input)));
        return output;
    }

    // recursively sum the versions of a packet and its content for part 1:
    /// <summary>
    /// Gets total Version.
    /// </summary>
    /// <param name="packet">The packet parameter.</param>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int GetTotalVersion(Packet packet) =>
        packet.Version + packet.Packets.Select(GetTotalVersion).Sum();

    // recursively evaluate the packet and its contents based on the type tag for part 2:
    /// <summary>
    /// Executes helper logic for Evaluate.
    /// </summary>
    /// <param name="packet">The packet parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long Evaluate(Packet packet)
    {
        var parts = packet.Packets.Select(Evaluate).ToArray();
        return packet.Type switch
        {
            0 => parts.Sum(),
            1 => parts.Aggregate(1L, (acc, x) => acc * x),
            2 => parts.Min(),
            3 => parts.Max(),
            4 => packet.Payload, // <--- literal packet is handled uniformly
            5 => parts[0] > parts[1] ? 1 : 0,
            6 => parts[0] < parts[1] ? 1 : 0,
            7 => parts[0] == parts[1] ? 1 : 0,
            _ => throw new Exception()
        };
    }

    // convert hex string to bit sequence reader
    private static BitSequenceReader GetReader(string input) => new BitSequenceReader(
        new BitArray((
                from hexChar in input
                // get the 4 bits out of a hex char:
                let value = Convert.ToInt32(hexChar.ToString(), 16)
                // convert to bitmask
                from mask in new[] { 8, 4, 2, 1 }
                select (mask & value) != 0
            ).ToArray()
        ));

    // make sense of the bit sequence:
    /// <summary>
    /// Gets packet.
    /// </summary>
    /// <param name="reader">The reader parameter.</param>
    /// <returns>Returns the computed value as <c>Packet</c>.</returns>
    private static Packet GetPacket(BitSequenceReader reader)
    {
        var version = reader.ReadInt(3);
        var type = reader.ReadInt(3);
        var packets = new List<Packet>();
        var payload = 0L;

        if (type == 0x4)
        {
            // literal, payload is encoded in the following bits in 5 bit long chunks:
            while (true)
            {
                var isLast = reader.ReadInt(1) == 0;
                payload = payload * 16 + reader.ReadInt(4);
                if (isLast)
                {
                    break;
                }
            }
        }
        else if (reader.ReadInt(1) == 0)
        {
            // operator, the next 'length' long bit sequence encodes the sub packages:
            var length = reader.ReadInt(15);
            var subPackages = reader.GetBitSequenceReader(length);
            while (subPackages.Any())
            {
                packets.Add(GetPacket(subPackages));
            }
        }
        else
        {
            // operator with 'packetCount' sub packages:
            var packetCount = reader.ReadInt(11);
            packets.AddRange(from _ in Enumerable.Range(0, packetCount) select GetPacket(reader));
        }

        return new Packet(version, type, payload, packets.ToArray());
    }
}

// Reader class with convenience methods to retrieve n-bit integers and subreaders as needed
internal class BitSequenceReader
{
    private BitArray _bits;
    private int _ptr;

    public BitSequenceReader(BitArray bits)
    {
        this._bits = bits;
    }

    public bool Any()
    {
        return _ptr < _bits.Length;
    }

    public BitSequenceReader GetBitSequenceReader(int bitCount)
    {
        var bitArray = new BitArray(bitCount);
        for (var i = 0; i < bitCount; i++)
        {
            bitArray.Set(i, _bits[_ptr++]);
        }

        return new BitSequenceReader(bitArray);
    }

    public int ReadInt(int bitCount)
    {
        var res = 0;
        for (var i = 0; i < bitCount; i++)
        {
            res = res * 2 + (_bits[_ptr++] ? 1 : 0);
        }

        return res;
    }
}

// Each packet has all fields, type tag tells how to interpret the contents
internal record Packet(int Version, int Type, long Payload, Packet[] Packets);





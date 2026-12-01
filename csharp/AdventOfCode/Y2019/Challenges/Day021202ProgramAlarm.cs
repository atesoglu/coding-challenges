using System.Collections;
using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2019.Challenges;

/// <summary>
/// Day 2 scenario: 1202 Program Alarm.
/// This class implements Advent of Code 2019 Day 2 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 2: 1202 Program Alarm")]
public class Day021202ProgramAlarm
{
    private static int PartOneExpectedResult => 2842648;
    private static int PartTwoExpectedResult => 9074;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2019", "Inputs", "Day021202ProgramAlarm-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = ExecIntCode(new IntCodeMachine(Input), 12, 2);
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var output = ExecIntCode2();
        return output;
    }

    /// <summary>
    /// Executes helper logic for Exec Int Code2.
    /// </summary>
    /// <returns>Returns the computed value as <c>int</c>.</returns>
    private static int ExecIntCode2()
    {
        var machine = new IntCodeMachine(Input);

        for (var sum = 0;; sum++)
        {
            for (var verb = 0; verb <= sum; verb++)
            {
                var noun = sum - verb;
                var result = ExecIntCode(machine, noun, verb);
                if (result == 19690720)
                {
                    return 100 * noun + verb;
                }
            }
        }
    }

    /// <summary>
    /// Executes helper logic for Exec Int Code.
    /// </summary>
    /// <param name="machine">The machine parameter.</param>
    /// <param name="noun">The noun parameter.</param>
    /// <param name="verb">The verb parameter.</param>
    /// <returns>Returns the computed value as <c>long</c>.</returns>
    private static long ExecIntCode(IntCodeMachine machine, int noun, int verb)
    {
        machine.Reset();
        machine.Memory[1] = noun;
        machine.Memory[2] = verb;
        machine.Run();
        return machine.Memory[0];
    }
}

internal enum Mode
{
    Positional = 0,
    Immediate = 1,
    Relative = 2
}

internal enum Opcode
{
    Add = 1,
    Mul = 2,
    In = 3,
    Out = 4,
    Jnz = 5,
    Jz = 6,
    Lt = 7,
    Eq = 8,
    StR = 9,
    Hlt = 99,
}

internal class Memory
{
    public long[] Initial;
    private Dictionary<long, long> _mem = new Dictionary<long, long>();

    public Memory(long[] initial)
    {
        this.Initial = initial;
    }

    private Memory(long[] initial, Dictionary<long, long> mem)
    {
        this.Initial = initial;
        this._mem = mem;
    }

    public long this[long addr]
    {
        get => _mem.ContainsKey(addr) ? _mem[addr] : addr >= 0 && addr < Initial.Length ? Initial[addr] : 0;
        set => _mem[addr] = value;
    }

    public long Length => Math.Max(Initial.Length, _mem.Keys.Any() ? _mem.Keys.Max() : 0);

    public Memory Clone()
    {
        return new Memory(Initial, new Dictionary<long, long>(_mem));
    }

    public void Reset()
    {
        _mem.Clear();
    }
}

internal class ImmutableIntCodeMachine
{
    private IntCodeMachine _machine;

    public ImmutableIntCodeMachine(string programText) : this(new IntCodeMachine(programText))
    {
    }

    private ImmutableIntCodeMachine(IntCodeMachine machine)
    {
        this._machine = machine;
    }

    public (ImmutableIntCodeMachine iicm, IntCodeOutput output) Run(params long[] input)
    {
        var immutableIntCodeMachine = new ImmutableIntCodeMachine(_machine.Clone());
        return (immutableIntCodeMachine, immutableIntCodeMachine._machine.Run(input));
    }

    public (ImmutableIntCodeMachine iicm, IntCodeOutput output) Run(params string[] input)
    {
        var immutableIntCodeMachine = new ImmutableIntCodeMachine(_machine.Clone());
        return (immutableIntCodeMachine, immutableIntCodeMachine._machine.Run(input));
    }

    public bool Halted() => _machine.Halted();
}

internal class IntCodeOutput : IReadOnlyList<long>
{
    private long[] _output;

    public IntCodeOutput(long[] output)
    {
        this._output = output;
    }

    public string ToAscii() => string.Join("", from item in _output select (char)item);

    public long this[int index] => _output[index];

    public int Count => _output.Length;

    public IEnumerator<long> GetEnumerator() => (_output as IEnumerable<long>).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => _output.GetEnumerator();
}

internal class IntCodeMachine
{
    private static int[] _modeMask = new int[] { 0, 100, 1000, 10000 };

    public Memory Memory;
    public long InstructionPointer;
    public long RelativeBase;
    public Queue<long> Input;

    public IntCodeMachine(string programText) :
        this(new Memory(programText.Split(",").Select(long.Parse).ToArray()),
            0,
            0,
            new Queue<long>()
        )
    {
    }

    private IntCodeMachine(Memory memory, long instructionPointer, long relativeBase, Queue<long> input)
    {
        this.Memory = memory;
        this.InstructionPointer = instructionPointer;
        this.RelativeBase = relativeBase;
        this.Input = input;
    }

    public void Reset()
    {
        Memory.Reset();
        InstructionPointer = 0;
        RelativeBase = 0;
        Input.Clear();
    }

    public IntCodeMachine Clone()
    {
        return new IntCodeMachine(Memory.Clone(), InstructionPointer, RelativeBase, new Queue<long>(Input));
    }

    public bool Halted() => GetOpcode(InstructionPointer) == Opcode.Hlt;

    private Mode GetMode(long addr, int i) => (Mode)(Memory[addr] / _modeMask[i] % 10);
    private Opcode GetOpcode(long addr) => (Opcode)(Memory[addr] % 100);

    public void RunInteractive()
    {
        var input = new long[0];
        while (true)
        {
            var output = Run(input);
            var originalColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(output.ToAscii());
            Console.ForegroundColor = originalColor;
            if (Halted())
            {
                break;
            }

            input = AsciiEncode(Console.ReadLine() + "\n");
        }
    }


    /// <summary>
    /// Executes helper logic for Ascii Encode.
    /// </summary>
    /// <param name="text">The text parameter.</param>
    /// <returns>Returns the computed value as <c>long[]</c>.</returns>
    private static long[] AsciiEncode(string text)
    {
        return (from ch in text select (long)ch).ToArray();
    }

    /// <summary>
    /// Executes helper logic for Match.
    /// </summary>
    /// <param name="instructionText">The instructionText parameter.</param>
    /// <param name="pattern">The pattern parameter.</param>
    /// <param name="captures">The captures parameter.</param>
    /// <returns>Returns the computed value as <c>bool</c>.</returns>
    private static bool Match(string instructionText, string pattern, out int[] captures)
    {
        var match = Regex.Match(instructionText, pattern);
        captures = null;
        if (match.Success)
        {
            captures = match.Groups.Cast<Group>().Skip(1).Select(group => int.Parse(group.Value)).ToArray();
            return true;
        }
        else
        {
            return false;
        }
    }

    public IntCodeOutput Run()
    {
        return Run(new long[0]);
    }

    public IntCodeOutput Run(params string[] input)
    {
        return Run(AsciiEncode(string.Join("", from line in input select line + "\n")));
    }

    public IntCodeOutput Run(params long[] input)
    {
        foreach (var inputValue in input)
        {
            this.Input.Enqueue(inputValue);
        }

        var output = new List<long>();
        while (true)
        {
            var opcode = GetOpcode(InstructionPointer);
            var instructionPointerBeforeOp = InstructionPointer;

            long Addr(int parameterIndex)
            {
                return GetMode(instructionPointerBeforeOp, parameterIndex) switch
                {
                    Mode.Positional => Memory[instructionPointerBeforeOp + parameterIndex],
                    Mode.Immediate => instructionPointerBeforeOp + parameterIndex,
                    Mode.Relative => RelativeBase + Memory[instructionPointerBeforeOp + parameterIndex],
                    _ => throw new ArgumentException()
                };
            }

            long Arg(int parameterIndex) => Memory[Addr(parameterIndex)];
            switch (opcode)
            {
                case Opcode.Add:
                    Memory[Addr(3)] = Arg(1) + Arg(2);
                    InstructionPointer += 4;
                    break;
                case Opcode.Mul:
                    Memory[Addr(3)] = Arg(1) * Arg(2);
                    InstructionPointer += 4;
                    break;
                case Opcode.In:
                {
                    if (this.Input.Any())
                    {
                        Memory[Addr(1)] = this.Input.Dequeue();
                        InstructionPointer += 2;
                    }

                    break;
                }
                case Opcode.Out:
                    output.Add(Arg(1));
                    InstructionPointer += 2;
                    break;
                case Opcode.Jnz: InstructionPointer = Arg(1) != 0 ? Arg(2) : InstructionPointer + 3; break;
                case Opcode.Jz: InstructionPointer = Arg(1) == 0 ? Arg(2) : InstructionPointer + 3; break;
                case Opcode.Lt:
                    Memory[Addr(3)] = Arg(1) < Arg(2) ? 1 : 0;
                    InstructionPointer += 4;
                    break;
                case Opcode.Eq:
                    Memory[Addr(3)] = Arg(1) == Arg(2) ? 1 : 0;
                    InstructionPointer += 4;
                    break;
                case Opcode.StR:
                    RelativeBase += Arg(1);
                    InstructionPointer += 2;
                    break;
                case Opcode.Hlt: break;
                default: throw new ArgumentException("invalid opcode " + opcode);
            }

            if (InstructionPointer == instructionPointerBeforeOp)
            {
                break;
            }
        }

        return new IntCodeOutput(output.ToArray());
    }

    public static string Decompile(string disassembly)
    {
        var inputLines = disassembly.Split("\n").ToList();
        var outputLines = new List<string>();

        // function start
        for (var lineIndex = 0; lineIndex < inputLines.Count; lineIndex++)
        {
            string Line(int offset)
            {
                return lineIndex + offset >= 0 ? inputLines[lineIndex + offset] : "";
            }

            if (Regex.Match(Line(0), @"bp \+= \d+;").Success)
            {
                outputLines.Add("fn_" + Line(0).Split(" ")[0] + ":");
            }

            outputLines.Add(Line(0));
        }

        inputLines = outputLines.ToList();
        outputLines.Clear();

        // return from function
        for (var lineIndex = 0; lineIndex < inputLines.Count; lineIndex++)
        {
            string Line(int offset)
            {
                return lineIndex + offset >= 0 ? inputLines[lineIndex + offset] : "";
            }

            outputLines.Add(Line(0));

            if (Regex.Match(Line(-1), @"bp -= \d+;").Success && Regex.Match(Line(0), @"goto mem\[bp\]").Success)
            {
                outputLines.Add("return;");
            }
        }

        return string.Join("\n", outputLines);
    }

    public string Disass(bool trace = false, int count = int.MaxValue, long instructionPointer = -1)
    {
        if (instructionPointer == -1)
        {
            instructionPointer = this.InstructionPointer;
        }

        var disassemblyBuilder = new StringBuilder();

        string Addr(int parameterIndex)
        {
            return GetMode(instructionPointer, parameterIndex) switch
            {
                Mode.Positional => $"mem[{Memory[instructionPointer + parameterIndex]}]",
                Mode.Immediate => $"{Memory[instructionPointer + parameterIndex]}",
                Mode.Relative =>
                    Memory[instructionPointer + parameterIndex] > 0 ? $"mem[bp + {Memory[instructionPointer + parameterIndex]}]" :
                    Memory[instructionPointer + parameterIndex] == 0 ? $"mem[bp]" :
                    Memory[instructionPointer + parameterIndex] < 0 ? $"mem[bp - {-Memory[instructionPointer + parameterIndex]}]" :
                    throw new ArgumentException(),
                _ => throw new ArgumentException()
            };
        }

        string Arg(int parameterIndex)
        {
            var argument = Addr(parameterIndex);
            if (trace)
            {
                var value = GetMode(instructionPointer, parameterIndex) switch
                {
                    Mode.Positional => Memory[Memory[instructionPointer + parameterIndex]],
                    Mode.Immediate => Memory[instructionPointer + parameterIndex],
                    Mode.Relative => Memory[RelativeBase + Memory[instructionPointer + parameterIndex]],
                    _ => throw new ArgumentException()
                };

                argument += $" ({Format(value)})";
            }

            return argument;
        }

        ;

        string Format(long value)
        {
            var formatted = value.ToString();
            if (value >= 32 && value < 128)
            {
                formatted += $"  '{(char)value}'";
            }

            return formatted;
        }

        int a1, a2;

        for (var i = 0; i < count && instructionPointer < Memory.Length; i++)
        {
            try
            {
                disassemblyBuilder.Append(instructionPointer.ToString("0000  "));
                switch (GetOpcode(instructionPointer))
                {
                    case Opcode.Add:
                    {
                        if (int.TryParse(Arg(1), out a1) && int.TryParse(Arg(2), out a2))
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = {a1 + a2};");
                        }
                        else if (int.TryParse(Arg(1), out a1) && a1 == 0)
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = {Arg(2)};");
                        }
                        else if (int.TryParse(Arg(2), out a2) && a2 == 0)
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = {Arg(2)};");
                        }
                        else if (int.TryParse(Arg(2), out a2) && a2 < 0)
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = {Arg(1)} - {-a2};");
                        }
                        else
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = {Arg(1)} + {Arg(2)};");
                        }

                        instructionPointer += 4;
                        break;
                    }
                    case Opcode.Mul:
                    {
                        if (int.TryParse(Arg(1), out a1) && int.TryParse(Arg(2), out a2))
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = {a1 * a2};");
                        }
                        else if (int.TryParse(Arg(1), out a1) && a1 == 0)
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = 0;");
                        }
                        else if (int.TryParse(Arg(1), out a1) && a1 == 1)
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = {Arg(2)};");
                        }
                        else if (int.TryParse(Arg(2), out a2) && a2 == 0)
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = 0;");
                        }
                        else if (int.TryParse(Arg(2), out a2) && a2 == 1)
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = {Arg(1)};");
                        }
                        else
                        {
                            disassemblyBuilder.AppendLine($"{Addr(3)} = {Arg(1)} * {Arg(2)};");
                        }

                        instructionPointer += 4;
                        break;
                    }
                    case Opcode.In:
                        disassemblyBuilder.AppendLine($"{Addr(1)} = input;");
                        instructionPointer += 2;
                        break;
                    case Opcode.Out:
                    {
                        disassemblyBuilder.AppendLine($"output {Arg(1)};");
                        instructionPointer += 2;
                        break;
                    }
                    case Opcode.Jnz:
                    {
                        if (int.TryParse(Arg(1), out a1) && a1 != 0)
                        {
                            disassemblyBuilder.AppendLine($"goto {Arg(2)};");
                        }
                        else if (int.TryParse(Arg(1), out a1) && a1 == 0)
                        {
                            disassemblyBuilder.AppendLine($";");
                        }
                        else
                        {
                            disassemblyBuilder.AppendLine($"if ({Arg(1)}) goto {Arg(2)};");
                        }

                        instructionPointer += 3;
                        break;
                    }
                    case Opcode.Jz:
                    {
                        if (int.TryParse(Arg(1), out a1) && a1 == 0)
                        {
                            disassemblyBuilder.AppendLine($"goto {Arg(2)};");
                        }
                        else if (int.TryParse(Arg(1), out a1) && a1 != 0)
                        {
                            disassemblyBuilder.AppendLine($";");
                        }
                        else
                        {
                            disassemblyBuilder.AppendLine($"if (!{Arg(1)}) goto {Arg(2)};");
                        }

                        instructionPointer += 3;
                        break;
                    }
                    case Opcode.Lt:
                        disassemblyBuilder.AppendLine($"{Addr(3)} = {Arg(1)} < {Arg(2)};");
                        instructionPointer += 4;
                        break;
                    case Opcode.Eq:
                        disassemblyBuilder.AppendLine($"{Addr(3)} = {Arg(1)} == {Arg(2)};");
                        instructionPointer += 4;
                        break;
                    case Opcode.StR:
                    {
                        if (int.TryParse(Arg(1), out a1) && a1 < 0)
                        {
                            disassemblyBuilder.AppendLine($"bp -= {-a1};");
                        }
                        else
                        {
                            disassemblyBuilder.AppendLine($"bp += {Arg(1)};");
                        }

                        instructionPointer += 2;
                        break;
                    }
                    case Opcode.Hlt:
                        disassemblyBuilder.AppendLine($"halt;");
                        instructionPointer += 1;
                        break;
                    default:
                    {
                        disassemblyBuilder.AppendLine(Format(Memory[instructionPointer]));
                        instructionPointer += 1;
                        break;
                    }
                }
            }
            catch
            {
                disassemblyBuilder.AppendLine($"{Memory[instructionPointer]}");
                instructionPointer += 2;
            }
        }

        return disassemblyBuilder.ToString().TrimEnd();
    }
}





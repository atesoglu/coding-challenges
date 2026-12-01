using System.ComponentModel;
using System.Text;

namespace AdventOfCode.Y2017.Challenges;

/// <summary>
/// Day 18 scenario: Duet.
/// This class implements Advent of Code 2017 Day 18 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 18: Duet")]
public class Day18Duet
{
    private static long PartOneExpectedResult => 9423L;
    private static int PartTwoExpectedResult => 7620;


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

    private static readonly string[] ProgramLines = File.ReadAllLines(Path.Combine("Y2017", "Inputs", "Day18Duet-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>long</c>.</returns>
    private static long ExecutePartOne()
    {
        var output = new SingleProgramMachine()
            .Execute(ProgramLines)
            .First(value => value.HasValue).Value;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var queue0 = new Queue<long>();
        var queue1 = new Queue<long>();

        var program1Sends = new DualProgramMachine(0, queue0, queue1)
            .Execute(ProgramLines)
            .Zip(new DualProgramMachine(1, queue1, queue0).Execute(ProgramLines),
                (programZeroState, programOneState) => (programZeroState: programZeroState, programOneState: programOneState))
            .First(pair => !pair.programZeroState.Running && !pair.programOneState.Running)
            .programOneState.SentCount;
        return program1Sends;
    }

    private abstract class DuetMachine<TState>
    {
        private readonly Dictionary<string, long> _registers = new();
        protected int InstructionPointer = 0;
        protected bool Running;

        protected long GetValue(string token)
            => long.TryParse(token, out var parsedNumber) ? parsedNumber : _registers.GetValueOrDefault(token);

        protected void SetRegister(string register, long value)
        {
            if (!long.TryParse(register, out _)) _registers[register] = value;
        }

        protected long this[string reg]
        {
            get => GetValue(reg);
            set => SetRegister(reg, value);
        }

        public IEnumerable<TState> Execute(string[] lines)
        {
            while (InstructionPointer >= 0 && InstructionPointer < lines.Length)
            {
                Running = true;
                var parts = lines[InstructionPointer].Split(' ');

                switch (parts[0])
                {
                    case "snd": Snd(parts[1]); break;
                    case "rcv": Rcv(parts[1]); break;
                    case "set": Set(parts[1], parts[2]); break;
                    case "add": Add(parts[1], parts[2]); break;
                    case "mul": Mul(parts[1], parts[2]); break;
                    case "mod": Mod(parts[1], parts[2]); break;
                    case "jgz": Jgz(parts[1], parts[2]); break;
                    default: throw new InvalidOperationException($"Cannot parse {lines[InstructionPointer]}");
                }

                yield return GetState();
            }

            Running = false;
            yield return GetState();
        }

        protected abstract TState GetState();
        protected abstract void Snd(string register);
        protected abstract void Rcv(string register);

        private void Set(string x, string y)
        {
            this[x] = GetValue(y);
            InstructionPointer++;
        }

        private void Add(string x, string y)
        {
            this[x] += GetValue(y);
            InstructionPointer++;
        }

        private void Mul(string x, string y)
        {
            this[x] *= GetValue(y);
            InstructionPointer++;
        }

        private void Mod(string x, string y)
        {
            this[x] %= GetValue(y);
            InstructionPointer++;
        }

        private void Jgz(string x, string y)
        {
            InstructionPointer += GetValue(x) > 0 ? (int)GetValue(y) : 1;
        }
    }

    private class SingleProgramMachine : DuetMachine<long?>
    {
        private long? _lastSound = null;
        private long? _recovered = null;

        protected override long? GetState() => _recovered;

        protected override void Snd(string register)
        {
            _lastSound = this[register];
            InstructionPointer++;
        }

        protected override void Rcv(string register)
        {
            if (this[register] != 0) _recovered = _lastSound;
            InstructionPointer++;
        }
    }

    private class DualProgramMachine : DuetMachine<(bool Running, int SentCount)>
    {
        private readonly Queue<long> _inputQueue;
        private readonly Queue<long> _outputQueue;
        private int _sentCount;

        public int SentCount => _sentCount;

        public DualProgramMachine(long programId, Queue<long> inputQueue, Queue<long> outputQueue)
        {
            this["p"] = programId;
            _inputQueue = inputQueue;
            _outputQueue = outputQueue;
        }

        protected override (bool Running, int SentCount) GetState() => (Running, _sentCount);

        protected override void Snd(string register)
        {
            _outputQueue.Enqueue(this[register]);
            _sentCount++;
            InstructionPointer++;
        }

        protected override void Rcv(string register)
        {
            if (_inputQueue.Any())
            {
                this[register] = _inputQueue.Dequeue();
                InstructionPointer++;
            }
            else
            {
                Running = false; // wait
            }
        }
    }
}



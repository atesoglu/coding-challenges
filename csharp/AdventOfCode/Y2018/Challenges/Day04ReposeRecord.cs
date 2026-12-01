using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AdventOfCode.Y2018.Challenges;

/// <summary>
/// Day 4 scenario: Repose Record.
/// This class implements Advent of Code 2018 Day 4 rules for both puzzle parts.
/// Embedded assertions keep expected answers and implementation behavior together.
/// </summary>
[DisplayName("Day 4: Repose Record")]
public class Day04ReposeRecord
{
    private static int PartOneExpectedResult => 76357;
    private static int PartTwoExpectedResult => 41668;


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

    private static readonly string Input = File.ReadAllText(Path.Combine("Y2018", "Inputs", "Day04ReposeRecord-input.txt"), Encoding.UTF8);
    /// <summary>
    /// Executes the solution logic for Part One of this challenge.
    /// </summary>
    /// <returns>The computed Part One answer as a <c>int</c>.</returns>
    private static int ExecutePartOne()
    {
        var guardSleepStats = from day in Parse(Input)
            group day by day.Guard
            into guardGroup
            select new
            {
                guard = guardGroup.Key,
                totalSleepMinutes = guardGroup.Select(day => day.TotalSleep).Sum(),
                sleepByMinute = Enumerable.Range(0, 60).Select(minute => guardGroup.Sum(day => day.Sleep[minute])).ToArray()
            };
        var maxTotalSleepMinutes = guardSleepStats.Max(item => item.totalSleepMinutes);
        var sleepiestGuard = guardSleepStats.Single(item => item.totalSleepMinutes == maxTotalSleepMinutes);
        var maxMinuteFrequency = Enumerable.Range(0, 60).Max(minute => sleepiestGuard.sleepByMinute[minute]);
        var sleepiestMinute = Enumerable.Range(0, 60).Single(minute => sleepiestGuard.sleepByMinute[minute] == maxMinuteFrequency);

        var output = sleepiestGuard.guard * sleepiestMinute;
        return output;
    }
    /// <summary>
    /// Executes the solution logic for Part Two of this challenge.
    /// </summary>
    /// <returns>The computed Part Two answer as a <c>int</c>.</returns>
    private static int ExecutePartTwo()
    {
        var guardSleepStats = from day in Parse(Input)
            group day by day.Guard
            into guardGroup
            select new
            {
                guard = guardGroup.Key,
                totalSleepMinutes = guardGroup.Select(day => day.TotalSleep).Sum(),
                sleepByMinute = Enumerable.Range(0, 60).Select(minute => guardGroup.Sum(day => day.Sleep[minute])).ToArray()
            };

        var maxMinuteFrequency = guardSleepStats.Max(item => item.sleepByMinute.Max());
        var guardMostFrequentAtMinute = guardSleepStats.Single(item => item.sleepByMinute.Max() == maxMinuteFrequency);
        var minute = Enumerable.Range(0, 60).Single(minuteValue => guardMostFrequentAtMinute.sleepByMinute[minuteValue] == maxMinuteFrequency);

        var output = guardMostFrequentAtMinute.guard * minute;
        return output;
    }

    /// <summary>
    /// Parses helper input data for this challenge.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>Returns the computed value as <c>IEnumerable<Day></c>.</returns>
    private static IEnumerable<Day> Parse(string input)
    {
        var lines = input.Split("\n").ToList();
        lines.Sort((x, y) => DateTime.Parse(x.Substring(1, "1518-03-25 00:01".Length)).CompareTo(DateTime.Parse(y.Substring(1, "1518-03-25 00:01".Length))));
        var iline = 0;

        while (Int(@"Guard #(\d+) begins shift", out var guard))
        {
            var sleep = new int[60];
            while (Date(@"\[(.*)\] falls asleep", out var fallsAsleap))
            {
                Date(@"\[(.*)\] wakes up", out var wakesUp);

                var sleepStartMinute = fallsAsleap.Hour != 0 ? 0 : fallsAsleap.Minute;
                var sleepEndMinute = wakesUp.Hour != 0 ? 0 : wakesUp.Minute;

                for (var min = sleepStartMinute; min < sleepEndMinute; min++)
                {
                    sleep[min] = 1;
                }
            }

            yield return new Day() { Guard = guard, Sleep = sleep };
        }

        if (iline != lines.Count)
        {
            throw new Exception();
        }

        bool Int(string pattern, out int r)
        {
            r = 0;
            return String(pattern, out var matchValue) && int.TryParse(matchValue, out r);
        }

        bool Date(string pattern, out DateTime r)
        {
            r = DateTime.MinValue;
            return String(pattern, out var matchValue) && DateTime.TryParse(matchValue, out r);
        }

        bool String(string pattern, out string matchValue)
        {
            matchValue = null;
            if (iline >= lines.Count)
            {
                return false;
            }

            var match = Regex.Match(lines[iline], pattern);
            if (match.Success)
            {
                iline++;
                matchValue = match.Groups[1].Value;
            }

            return match.Success;
        }
    }
}

internal class Day
{
    public int Guard;
    public int[] Sleep;
    public int TotalSleep => Sleep.Sum();
}





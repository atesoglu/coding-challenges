namespace HackerRank.SoftwareEngineerPrepKit.Challenges;

public static class CountElementsGreaterThanPreviousAverage
{
    public static int Solve(List<int>? responseTimes)
    {
        if (responseTimes == null || responseTimes.Count == 0)
        {
            return 0;
        }

        var occurrences = 0;
        for (var i = 1; i < responseTimes.Count; i++)
        {
            var check = responseTimes[i];
            var average = responseTimes.Take(i).Average();

            if (check > average)
            {
                occurrences++;
            }
        }

        return occurrences;
    }
}
using HackerRank.SoftwareEngineerPrepKit.Challenges;

namespace HackerRank.SoftwareEngineerPrepKit;

public class ChallengesTests
{
    [Fact]
    public void CountElementsGreaterThanPreviousAverageTest()
    {
        var input = new List<int> { 100, 200, 150, 300 };
        var expected = 2;

        var output = CountElementsGreaterThanPreviousAverage.Solve(input);

        Assert.Equal(expected, output);
    }
}
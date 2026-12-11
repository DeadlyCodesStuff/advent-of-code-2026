namespace AOC_puzzle_2.Tests;

public class SolverTests
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    
    public void StepsCount_MatchesExamples(string program, int expected)
    {
        Assert.Equal(expected, Solver.StepsCount(program));
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    
    public void OrderedSteps_MatchExample(string program, int expected)
    {
        Assert.Equal(expected, Solver.StepsCount(Solver.Order(program)));
    }

    [Theory]
    [InlineData("rybryb", "rrbbyy")]
    [InlineData("vrvbvg", "rvvvbg")]

    public void Order_MatchesExamples(string program, string expected)
    {
        Assert.Equal(expected, Solver.Order(program));
    }

}

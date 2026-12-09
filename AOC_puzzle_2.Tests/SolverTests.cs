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

}

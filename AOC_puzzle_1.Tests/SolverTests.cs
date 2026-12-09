public class SolverTests
{
    private static readonly string[] Example =
    {
        "57","57","55","57","76","78","57","45","43","78","43",
        "76","43","78","57","45","57","76","43","43","76"
    };

    [Fact]
    public void Parse_ReadsAllLines()
    {
        var ids = Solver.Parse(Example);
        Assert.Equal(21, ids.Count);
    }

    [Fact]
    public void CountIds_CountsExample()
    {
        var counts = Solver.CountIds(Solver.Parse(Example));
        Assert.Equal(6, counts[57]);
        Assert.Equal(5, counts[43]);
        Assert.Equal(4, counts[76]);
    }

    [Fact]
    public void TopThree_ReturnsIdsNotCounts()
    {
        var top = Solver.TopThree(Solver.CountIds(Solver.Parse(Example)));
        Assert.Equal(new[] { 57, 43, 76 }, top);
    }
    [Fact]
    public void BottomThree_ReturnsIdsNotCounts()
    {
        var bottom = Solver.BottomThree(Solver.CountIds(Solver.Parse(Example)));
        Assert.Equal(new[] { 55, 45, 78 }, bottom);
    }

    [Fact]
    public void Product_MatchesExampleAnswer()
    {
        Assert.Equal(186276, Solver.Product(new List<int> { 57, 43, 76 }));
    }

    [Fact]
    public void Produc()
    {
        Assert.Equal(1_000_000_000_000_000, Solver.Product(new List<int>{100000,100000,100000}));
    }
}
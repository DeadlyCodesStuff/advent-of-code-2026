var Lines = File.ReadAllLines("input.txt");
var ids = Solver.Parse(Lines);
var top = Solver.TopThree(Solver.CountIds(ids));
var bottom = Solver.BottomThree(Solver.CountIds(ids));
Console.WriteLine($"Answer: {Solver.Product(top)}");
Console.WriteLine($"Part 2: {Solver.Product(bottom)}");
// bottom.ForEach(Console.WriteLine);

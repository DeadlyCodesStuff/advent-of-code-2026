var Lines = File.ReadAllLines("input.txt");
var ids = Solver.Parse(Lines);
var top = Solver.TopThree(Solver.CountIds(ids));
Console.WriteLine($"Answer: {Solver.Product(top)}");


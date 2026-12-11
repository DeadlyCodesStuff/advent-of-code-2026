var botinstrucions = File.ReadAllText("input.txt").Trim();
var OrderedProgam = Solver.Order(botinstrucions);

Console.WriteLine($"Part 2 Steps: {Solver.StepsCount(OrderedProgam)}");
Console.WriteLine($"Part 1 Steps: {Solver.StepsCount(botinstrucions)}");

// Console.WriteLine($"Ordered string: {Solver.Order(botinstrucions)}");

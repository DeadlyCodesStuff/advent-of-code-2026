public static class Solver
{
    public static int StepsCount(string program)
    {
        var Values = new Dictionary<char, int>
        {
            ['r'] = 1,
            ['o'] = 2,
            ['y'] = 3,
            ['g'] = 4,
            ['b'] = 5,
            ['v'] = 6

        };

        // int count = 0;
        int total = 0;
        char current = 'r';
        foreach (char goal in program)
        {
            var count = Values[goal] - Values[current];
            if( count < 0)
            {
                total += count + 6;
            }
            else if(count == 0)
            {
                total += 6;
            }
            else
            {
                total += count;
            }
            current = goal;
        }
        return total;
    }
    public static string Order(string program)
    {
        var Values = new Dictionary<char, int>
        {
            ['r'] = 1,
            ['o'] = 6,
            ['y'] = 5,
            ['g'] = 4,
            ['b'] = 3,
            ['v'] = 2

        };
        var OrderedProgam = String.Concat(program.OrderBy(t => Values[t]));
        return OrderedProgam;
        
    }

}

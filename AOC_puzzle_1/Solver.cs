public static class Solver
{
    public static List<int> Parse(string[] lines)
    {
        List<int> ids = lines.Select(int.Parse).ToList();
        return ids;
    }

    public static Dictionary<int, int> CountIds(List<int> ids)
    {
        var counts = new Dictionary<int,int>();

        foreach(int id in ids)
        {
            counts[id] = counts.GetValueOrDefault(id) + 1;
        }
        return counts;
        
    }

    public static List<int> TopThree(Dictionary<int, int> counts)
    {
        var top3Values = counts.OrderByDescending(v => v.Value).Take(3).Select(v => v.Key).ToList();
        return top3Values;
    }

    public static long Product(List<int> ids)
    {
        long Fval = (long)ids[0] * ids[1] * ids[2];
        return Fval; 
    }
    public static List<int> BottomThree(Dictionary<int,int> counts)
    {
        var bottom3values = counts.OrderBy(v => v.Value).Take(3).Select(v => v.Key + 1).ToList();
        return bottom3values;
    }
    
}
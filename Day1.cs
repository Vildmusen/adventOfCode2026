namespace adventOfCode2026;

public static class Day1
{
    public static (int, int) Solve()
    {
        var dict = new Dictionary<int, int>();

        var boxIds = Inputs.Input1
            .Split('\n')
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(int.Parse);

        foreach (var id in boxIds)
        {
            if (!dict.TryAdd(id, 1))
            {
                dict[id] += 1;
            }
        }

        var list = dict.ToList();
        list.Sort((i1, i2) => i1.Value.CompareTo(i2.Value));

        var part1 = list[^1].Key * list[^2].Key * list[^3].Key;
        var part2 = list[0].Key * list[1].Key * list[2].Key;

        return (part1, part2);
    }
}
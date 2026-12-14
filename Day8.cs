namespace adventOfCode2026;

public static class Day8
{
    public static (string, string) Solve()
    {
        var parts = Inputs.Input8Test.Split('\n');
        var seed = parts[0].Split(' ')[1][..^1];
        var start = int.Parse(parts[1].Split(' ')[2]);
        var length = int.Parse(parts[2].Split(' ')[2]);

        var n = 1;
        while (seed.Length < length + start)
        {
            seed = Grow(seed, n++);    
        }
        var password1 = seed[(start - 1)..(start + length - 1)];

        seed = parts[0].Split(' ')[1][..^1];
        long start2 = int.Parse(parts[1].Split(' ')[2]) + 100000000000000L;

        var password2 = GrowButBetter(seed, start2, length);

        return (password1, password2);
    }

    private static string Grow(string seed, int n)
    {
        var stack = new Stack<char>();

        for (var i = 0; i < n; i++)
        {
            stack.Push(seed[n + i - 1]);
        }

        while (stack.Count > 0)
        {
            seed += stack.Pop();
        }

        return seed;
    }

    private static string GrowButBetter(string seed, long start, int length)
    {
        
        return "";
    }
}
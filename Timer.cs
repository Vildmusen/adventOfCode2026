using System.Diagnostics;

namespace adventOfCode2026;

public class SolveTime
{
    public static long Track(Func<(int, int)> method, string name)
    {
        var timer = new Stopwatch();

        timer.Start();
        var (part1, part2) = method();
        timer.Stop();

        Console.WriteLine($"{name} Part 1: {part1}");
        Console.WriteLine($"{name} Part 2: {part2}");        
        Console.WriteLine($"############# {name} completed in {timer.ElapsedMilliseconds}ms");

        return timer.ElapsedMilliseconds;
    }
}
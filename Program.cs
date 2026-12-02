using adventOfCode2026;

var totalTime = 0L;
totalTime += SolveTime.Track(Day1.Solve, "Day 1");
totalTime += SolveTime.Track(Day2.Solve, "Day 2");
Console.WriteLine($"¤¤¤¤¤¤¤¤¤¤¤¤¤ Total Time: {totalTime}ms");
using adventOfCode2026;

var totalTime = 0L;
totalTime += SolveTime.Track(Day1.Solve, "Day 1");
totalTime += SolveTime.Track(Day2.Solve, "Day 2");
totalTime += SolveTime.Track(Day3.Solve, "Day 3");
totalTime += SolveTime.Track(Day4.Solve, "Day 4");
totalTime += SolveTime.Track(Day5.Solve, "Day 5");
totalTime += SolveTime.Track(Day6.Solve, "Day 6");
totalTime += SolveTime.Track(Day7.Solve, "Day 7");
totalTime += SolveTime.Track(Day8.Solve, "Day 8");
Console.WriteLine($"¤¤¤¤¤¤¤¤¤¤¤¤¤ Total Time: {totalTime}ms");
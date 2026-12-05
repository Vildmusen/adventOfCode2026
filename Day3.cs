using System.IO.Compression;
using System.Runtime.Serialization;
using System.Transactions;

namespace adventOfCode2026;

public static class Day3
{
    public static (int, int) Solve()
    {
        var rows = Inputs.Input3.Split('\n');
        var countPart1 = 0;
        var countPart2 = 0;

        for (var i = 0; i < rows.Length; i++)
        {
            for (var j = 0; j < rows.Length; j++)
            {
                if (rows[i][j] == '#')
                {
                    countPart1 += CountSquares(i, j, rows);
                    countPart2 += CountSquaresWithAngle(i, j, rows);
                }
            }
        }

        return (countPart1, countPart2);
    }

    private static int CountSquares(int x, int y, string[] forest)
    {
        var count = 0;
        var row = forest[x];
        
        // for all remaining # in the row
        for (var current = y + 1; current < forest.Length; current++)
        {
            if (row[current] != '#')
            {
                continue;
            }

            var squareSize = current - y;            
            var inbounds = x + squareSize < forest.Length && y + squareSize < forest.Length;

            if (!inbounds)
            {
                continue;
            }

            var leftBottom = forest[x + squareSize][y] == '#';
            var rightBottom = forest[x + squareSize][y + squareSize] == '#';
            
            if (leftBottom && rightBottom)
            {
                count++;
            }            
        }

        return count;
    }

    /// <summary>
    /// for each # to the right and below of current x and y, check the diff in x and y, then calculate the other two corners
    /// </summary>
    /// <returns>count of valid squares for the given x and y</returns>
    private static int CountSquaresWithAngle(int x, int y, string[] forest)
    {
        var count = 0;
        
        for (var rowIndex = x; rowIndex < forest.Length; rowIndex++)
        {
            var row = forest[rowIndex];
            
            for (var lineIndex = y + 1; lineIndex < forest.Length; lineIndex++)
            {
                if (row[lineIndex] != '#')
                {
                    continue;
                }
                
                var xDiff = rowIndex - x;
                var yDiff = lineIndex - y;

                var bottomRightX = rowIndex + yDiff;
                var bottomRightY = lineIndex - xDiff;

                // out of bounds
                if (bottomRightX < 0 || bottomRightX >= forest.Length || bottomRightY < 0 || bottomRightY >= forest.Length)
                {
                    continue;
                }

                if (forest[bottomRightX][bottomRightY] != '#')
                {
                    continue;
                }

                var bottomLeftX = bottomRightX - xDiff;
                var bottomLeftY = bottomRightY - yDiff;

                // out of bounds
                if (bottomLeftX < 0 || bottomLeftX >= forest.Length || bottomLeftY < 0 || bottomLeftY >= forest.Length)
                {
                    continue;
                }

                if (forest[bottomLeftX][bottomLeftY] == '#')
                {
                    count++;
                }
            }                
        }

        return count;
    }
}
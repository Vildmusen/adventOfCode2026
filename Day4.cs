using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace adventOfCode2026;

public static class Day4
{
    public static (int, int) Solve()
    {
        var rows = Inputs.Input4.Split('\n').Select(r => r.Replace("\r", ""));
        var oneBigRow = Inputs.Input4.Replace("\n", "").Replace("\r", "");
        var cost = 0;

        foreach (var row in rows)
        {
            cost += CalculateCost(row);
        }

        var cost2 = CalculateCost(oneBigRow);

        return (cost, cost2);
    }

    private static int CalculateCost(string row)
    {
        var valid = false;
        var instructionLength = 0;

        // divide string into sections, starting with 1 in each section, then 2, then 3...
        // valid is true when each section contains the same letters, where ? is a wildcard counting for all letters.
        while (!valid)
        {
            List<string> sections = [];
            instructionLength++;
            
            for (int i = 0; i < row.Length; i += instructionLength)
            {
                // if not evenly divided we fill with ???? at the end
                var toAdd = i + instructionLength > row.Length ?
                    FillWithWildcard(row[i..row.Length], instructionLength) :
                    row[i..(i+instructionLength)];
                
                sections.Add(toAdd);
            }

            valid = AllTheSame(sections);
        }

        return instructionLength;
    }

    private static string FillWithWildcard(string original, int targetLength)
    {
        while (original.Length != targetLength)
        {
            original += "?";
        }

        return original;
    }

    private static bool AllTheSame(List<string> sections)
    {
        for (int i = 0; i < sections[0].Length; i++)
        {
            var same = "";

            foreach (var section in sections)
            {
                same += section[i];
            }

            if (same.Where(l => l != '?').Distinct().Count() > 1)
            {
                return false;
            }
        }

        return true;
    }
}
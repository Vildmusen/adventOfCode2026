namespace adventOfCode2026;

public static class Day7
{
    public static (string, string) Solve()
    {
        var hints = Inputs.Input7.Split('\n').Select(hint => Parse(hint.Replace("\r", ""))).ToList();
        var shovel = hints.First(h => h.Label == "SHOVEL");
        var solution = WalkyWalky(shovel, hints);
        
        // var originalLabels = hints.Select(h => h.Label); 
        // var additionalLabels = hints
        //     .Where(h => h.OtherLabel != null && h.OtherOtherLabel == null && !originalLabels.Contains(h.OtherLabel))
        //     .Select(NewAndFlip)
        //     .ToList();

        // var x = hints.First(h => h.Label == "X");
        // var solution2 = WalkyWalky(x, [..hints, ..additionalLabels]);

        return ($"{solution.X},{solution.Y}", $"");
    }

    private static Hint NewAndFlip(Hint old) => new(old.OtherLabel, Info.FROM, old.Label, null, new(-old.Differnece.X, -old.Differnece.Y), null);

    private static Coord WalkyWalky(Hint current, List<Hint> hints)
    {
        if (current.Op == Info.AT)
        {
            return current.Coords;
        }
        
        if (current.Op == Info.FROM)
        {
            var otherLabel = hints.First(h => h.Label == current.OtherLabel && h.OtherLabel != current.Label);
            var otherCoords = otherLabel.Coords ?? WalkyWalky(otherLabel, hints);
            current.Coords = otherCoords;
            current.Coords.Add(current.Differnece);
            return current.Coords;
        }

        if (current.Op == Info.BETWEEN)
        {
            var otherLabel = hints.First(h => h.Label == current.OtherLabel);
            var otherCoords = otherLabel.Coords ?? WalkyWalky(otherLabel, hints);
            var otherOtherLabel = hints.First(h => h.Label == current.OtherOtherLabel);
            var otherOtherCoords = otherOtherLabel.Coords ?? WalkyWalky(otherOtherLabel, hints);
            current.Coords = otherCoords.InTheMiddle(otherOtherCoords);
            return current.Coords;
        }

        return null;
    }

    private static Hint Parse(string hint)
    {
        var parts = hint.Split(' ');

        if (hint.Contains("between"))
        {
            return new(parts[0], Info.BETWEEN, parts[^3], parts[^1], null, null);
        }
        else if (hint.Contains("at"))
        {
            var coords = parts[3].Split(',').Select(int.Parse).ToList();
            return new(parts[0], Info.AT, null, null, null, new(coords[0], coords[1]));
        }
        else
        {
            var coords = parts[2].Split(',').Select(int.Parse).ToList();
            return new(parts[0], Info.FROM, parts[^1], null, new(coords[0], coords[1]), null);
        }
    }
   
}

public class Hint(string label, Info op, string? otherLabel, string? otherOtherLabelForBetween, Coord? difference, Coord? coords)
{
    public string Label { get; set; } = label;
    public Info Op { get; set; } = op;
    public string? OtherLabel { get; set; } = otherLabel;
    public string? OtherOtherLabel { get; set; } = otherOtherLabelForBetween;
    public Coord? Differnece { get; set; } = difference;
    public Coord? Coords { get; set; } = coords;
};

public class Coord(int x, int y)
{
    public int X { get; set; } = x;
    public int Y { get; set; } = y;

    public void Add(Coord toAdd)
    {
        X += toAdd.X;
        Y += toAdd.Y;
    }
    public Coord InTheMiddle(Coord otherCoord) => new (X + ((otherCoord.X - X) / 2), Y + ((otherCoord.Y - Y) / 2));
}

public enum Info
{
    BETWEEN,
    FROM,
    AT
}     
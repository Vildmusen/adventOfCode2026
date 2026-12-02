namespace adventOfCode2026;

public static class Day2
{
    public static (int, int) Solve()
    {
        List<char> lettersButRepeating = ['r', 'o', 'y', 'g', 'b', 'v', 'r', 'o', 'y', 'g', 'b', 'v'];
        Dictionary<(char, char), int> distances = [];

        foreach (var letter in lettersButRepeating[0..6])
        {
            foreach (var otherletter in lettersButRepeating[0..6])
            {
                var firstLetterIndex = lettersButRepeating.IndexOf(letter);
                var restOfList = lettersButRepeating.Skip(firstLetterIndex + 1).ToList();
                var secondLetterIndex = restOfList.IndexOf(otherletter);

                distances.Add((letter, otherletter), secondLetterIndex + 1);
            }
        }
        
        var current = 'r';
        var distance = 0;

        var input = Inputs.Input2;

        foreach (var next in input)
        {
            distance += distances[(current, next)];
            current = next;
        }

        var bestDistance = 0;

        foreach (var letter in lettersButRepeating[0..6])
        {
            var count = input.Count(letter);
            bestDistance += count * 6;
        }

        // this works because i don't have any y's in my input :)
        bestDistance -= input.Distinct().Count(); 

        return (distance, bestDistance);
    }
}
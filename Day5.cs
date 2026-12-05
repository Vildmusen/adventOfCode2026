namespace adventOfCode2026;

public static class Day5
{
    public static (int, int) Solve()
    {
        var buttons = Inputs.Input5.Split(' ').Select(b => Parse(b));
        var numbersFound = new HashSet<int>() { 0 };

        foreach (var (Op1, A1, B1) in buttons)
        {
            foreach (var (Op2, A2, B2) in buttons)
            {
                foreach (var (Op3, A3, B3) in buttons)
                {
                    var current = Push(0, Op1, A1, B1);
                    numbersFound.Add(current);
                    current = Push(current, Op2, A2, B2);
                    numbersFound.Add(current);
                    current = Push(current, Op3, A3, B3);
                    numbersFound.Add(current);
                }
            }
        }
        
        var part2 = WeNeedToGoDeeper(buttons);
        
        return (numbersFound.Sum(), part2);
    }

    /// <summary>
    /// 0 is append
    /// 1 is multiplication
    /// 2 is division
    /// 3 is replace A with B in number
    /// 4 is replace number with octal representation
    /// 5 is backspace
    /// </summary>
    private static int Push(int current, int op, int A, int B) => op switch {
        0 => current * 10 + A,
        1 => current * A,
        2 => current / A,
        3 => Replace(current, A, B),
        4 => int.Parse(Convert.ToString(current, 8)),
        5 => current / 10,
        _ => throw new SystemException("Exploded")
    };

    private static int Replace(int current, int A, int B)
    {
        var currentString = current.ToString();
        currentString = currentString.Replace(A.ToString(), B.ToString());
        return int.Parse(currentString);
    }

    /// <summary>
    /// Press until there's nothing special about you
    /// </summary>
    private static int WeNeedToGoDeeper(IEnumerable<(int Op, int A, int B)> buttons)
    {
        var queue = new Queue<int>([0]);
        var seen = new HashSet<int>() { 0 };

        while (queue.Count > 0)
        {
            var number = queue.Dequeue();

            foreach (var (Op, A, B) in buttons)
            {
                var current = Push(number, Op, A, B);

                if (current >= 10000)
                {
                    continue;
                }
                
                if (seen.Add(current))
                {
                    queue.Enqueue(current);
                }
            }
        }
       
        return seen.Sum();
    }

    /// <summary>
    /// Just by uteslutningsförmåga
    /// </summary>
    private static (int Op, int A, int B) Parse(string button)
    {
        if (int.TryParse(button[1..2], out var result))
        {
            if (button.Length > 3)
            {
                // replace
                return (3, result, int.Parse(button[4..5]));
            }
            else
            {
                // append
                return (0, result, -1);
            }
        }

        if (int.TryParse(button[2..3], out var result2))
        {
            if (button[1] == '/')
            {
                // division
                return (2, result2, -1);
            }
            else
            {
                // multiplication
                return (1, result2, -1);
            }
        }

        if (button[1] == 'o')
        {
            // octal
            return (4, -1, -1);
        }
        else
        {
            // backspace
            return (5, -1, -1);
        }
    }

}
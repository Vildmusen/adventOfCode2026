namespace adventOfCode2026;

public static class Day6
{
    public static (int, int) Solve()
    {
        var nodes = Inputs.Input6
            .Split('\n')
            .Select(r =>
            {
                var parts = r.Split('-');
                HashSet<int> connections = [.. parts[1].Split(',').Select(int.Parse)];
                return new Node(int.Parse(parts[0]), connections);
            })
            .ToList();


        // all nodes which only appeared in lists need their own Node entry
        var initialCount = nodes.Count;
        for (var i = 0; i < initialCount; i++)
        {
            var current = nodes[i];
            
            foreach (var connection in current.Connections)
            {
                if (!nodes.Any(n => n.Number == connection))
                {
                    nodes.Add(new(connection, [current.Number]));
                }
            }
        }

        // Add all nodes connections to eachother
        foreach (var node in nodes)
        {
            var matches = nodes
                .Where(otherNode => otherNode.Connections.Contains(node.Number))
                .Select(othernode => othernode.Number)
                .ToList();

            foreach (var match in matches)
            {
                node.Connections.Add(match);
            }
        }

        // Scale back 1 layer until nodes have count 1
        while (nodes.Count > 1)
        {
            var outerNodes = nodes.Where(n => n.Connections.Count < 4).ToList();
            var nodesLeft = nodes.Except(outerNodes).ToList();

            foreach (var node in nodesLeft)
            {
                foreach (var outerNode in outerNodes)
                {
                    node.Connections.Remove(outerNode.Number);
                }
            }

            nodes = nodesLeft;
        }

        return (nodes[0].Number, 0);
    }
}

public record class Node(int Number, HashSet<int> Connections);
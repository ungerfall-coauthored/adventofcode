namespace Day06;

/// <summary>The straightforward representation: a hash set of neighbor IDs per light ID.</summary>
public sealed class HashGraph
{
    private HashGraph(Dictionary<int, HashSet<int>> adjacency, int side)
    {
        Adjacency = adjacency;
        Side = side;
    }

    public Dictionary<int, HashSet<int>> Adjacency { get; }

    /// <summary>Lights per side of the square grid; validated from the light count and degree profile.</summary>
    public int Side { get; }

    public static HashGraph Parse(string input)
    {
        Dictionary<int, HashSet<int>> adjacency = new(WireReader.EstimateLights(input));
        long wires = 0;
        foreach (Wire wire in new WireReader(input))
        {
            HashSet<int> from = NeighborsOf(adjacency, wire.From);
            HashSet<int> to = NeighborsOf(adjacency, wire.To);
            if (from.Add(wire.To))
            {
                to.Add(wire.From);
                wires++;
            }

            if (from.Count > LightGraph.MaxDegree || to.Count > LightGraph.MaxDegree)
            {
                throw new InvalidOperationException("A light in a square grid has at most four wires.");
            }
        }

        int degree2 = 0;
        int degree3 = 0;
        int degree4 = 0;
        foreach (HashSet<int> neighbors in adjacency.Values)
        {
            switch (neighbors.Count)
            {
                case 2:
                    degree2++;
                    break;
                case 3:
                    degree3++;
                    break;
                case 4:
                    degree4++;
                    break;
            }
        }

        return new HashGraph(adjacency, GridShape.Validate(adjacency.Count, wires, degree2, degree3, degree4));
    }

    private static HashSet<int> NeighborsOf(Dictionary<int, HashSet<int>> adjacency, int id)
    {
        if (!adjacency.TryGetValue(id, out HashSet<int>? neighbors))
        {
            neighbors = [];
            adjacency[id] = neighbors;
        }

        return neighbors;
    }
}

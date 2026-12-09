using System.Runtime.InteropServices;

namespace Day06;

/// <summary>
/// The wires as flat arrays: lights are numbered 0..Count-1 in order of first appearance and each light
/// owns four neighbor slots (a grid light has at most four wires). Duplicate wires are merged.
/// </summary>
public sealed class LightGraph
{
    public const int MaxDegree = 4;

    private readonly int[] ids;
    private readonly int[] neighbors;
    private readonly byte[] degrees;

    private LightGraph(int[] ids, int[] neighbors, byte[] degrees, int count, int side)
    {
        this.ids = ids;
        this.neighbors = neighbors;
        this.degrees = degrees;
        Count = count;
        Side = side;
    }

    public int Count { get; }

    /// <summary>Lights per side of the square grid; validated from the light count and degree profile.</summary>
    public int Side { get; }

    public int IdOf(int index) => ids[index];

    public int Degree(int index) => degrees[index];

    public ReadOnlySpan<int> Neighbors(int index) => neighbors.AsSpan(index * MaxDegree, degrees[index]);

    /// <summary>Linear lookup, used only for the handful of requested lights; -1 when absent.</summary>
    public int IndexOf(int id) => ids.AsSpan(0, Count).IndexOf(id);

    public static LightGraph Parse(string input)
    {
        Builder builder = new(WireReader.EstimateLights(input));
        foreach (Wire wire in new WireReader(input))
        {
            builder.Connect(builder.GetOrAdd(wire.From), builder.GetOrAdd(wire.To));
        }

        return builder.Build();
    }

    private sealed class Builder(int capacity)
    {
        // Light IDs below this bound are looked up in a direct-address table (at most 4 MB); larger IDs
        // fall back to a dictionary, so any non-negative 32-bit ID is accepted.
        private const int DirectLimit = 1 << 20;

        private int[] direct = new int[64];
        private Dictionary<int, int>? sparse;
        private int[] ids = new int[capacity];
        private int[] neighbors = new int[capacity * MaxDegree];
        private byte[] degrees = new byte[capacity];
        private int count;
        private long wires;

        public int GetOrAdd(int id)
        {
            if (id >= DirectLimit)
            {
                sparse ??= [];
                ref int entry = ref CollectionsMarshal.GetValueRefOrAddDefault(sparse, id, out bool exists);
                if (!exists)
                {
                    entry = Add(id);
                }

                return entry;
            }

            if (id >= direct.Length)
            {
                Array.Resize(ref direct, Math.Min(Math.Max(direct.Length * 2, id + 1), DirectLimit));
            }

            int slot = direct[id];
            if (slot == 0)
            {
                slot = Add(id) + 1;
                direct[id] = slot;
            }

            return slot - 1;
        }

        public void Connect(int first, int second)
        {
            if (neighbors.AsSpan(first * MaxDegree, degrees[first]).Contains(second))
            {
                return;
            }

            if (degrees[first] == MaxDegree || degrees[second] == MaxDegree)
            {
                throw new InvalidOperationException("A light in a square grid has at most four wires.");
            }

            neighbors[(first * MaxDegree) + degrees[first]++] = second;
            neighbors[(second * MaxDegree) + degrees[second]++] = first;
            wires++;
        }

        public LightGraph Build()
        {
            int degree2 = 0;
            int degree3 = 0;
            int degree4 = 0;
            for (int index = 0; index < count; index++)
            {
                switch (degrees[index])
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

            int side = GridShape.Validate(count, wires, degree2, degree3, degree4);
            return new LightGraph(ids, neighbors, degrees, count, side);
        }

        private int Add(int id)
        {
            if (count == ids.Length)
            {
                Grow();
            }

            ids[count] = id;
            return count++;
        }

        private void Grow()
        {
            int capacity = ids.Length * 2;
            Array.Resize(ref ids, capacity);
            Array.Resize(ref neighbors, capacity * MaxDegree);
            Array.Resize(ref degrees, capacity);
        }
    }
}

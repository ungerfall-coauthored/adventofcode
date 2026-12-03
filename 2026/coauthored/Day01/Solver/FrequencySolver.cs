using System.Globalization;
using System.Runtime.InteropServices;

namespace Day01;

public static class FrequencySolver
{
    private const int DenseLimit = 65_536;
    private const int StackLimit = 1_024;

    public static long Sorted(string input, bool leastCommon)
    {
        Dictionary<int, Frequency> counts = Count(input);
        IEnumerable<KeyValuePair<int, Frequency>> ranked = leastCommon
            ? counts.OrderBy(pair => pair.Value.Count).ThenBy(pair => pair.Value.Order)
            : counts.OrderByDescending(pair => pair.Value.Count).ThenBy(pair => pair.Value.Order);
        long product = 1;
        foreach (var pair in ranked.Take(3))
        {
            product = checked(product * pair.Key);
        }

        return product;
    }

    public static long DictionaryTopThree(string input, bool leastCommon)
    {
        Dictionary<int, Frequency> counts = Count(input);
        TopThree top = new(leastCommon);
        foreach (var pair in counts)
        {
            top.Add(new Candidate(pair.Key, pair.Value.Count, pair.Value.Order));
        }

        return top.Product;
    }

    public static long AdaptiveHistogram(string input, bool leastCommon)
    {
        int min = int.MaxValue;
        int max = 0;
        foreach (ReadOnlySpan<char> line in input.AsSpan().Trim().EnumerateLines())
        {
            int id = ParseId(line);
            min = Math.Min(min, id);
            max = Math.Max(max, id);
        }

        long width = (long)max - min + 1;
        if (width <= 0 || width > DenseLimit)
        {
            return DictionaryTopThree(input, leastCommon);
        }

        int length = (int)width;
        Span<int> counts = length <= StackLimit ? stackalloc int[length] : new int[length];
        Span<int> order = length <= StackLimit ? stackalloc int[length] : new int[length];
        counts.Clear();
        int distinct = 0;
        foreach (ReadOnlySpan<char> line in input.AsSpan().Trim().EnumerateLines())
        {
            int index = ParseId(line) - min;
            if (counts[index] == 0)
            {
                order[index] = distinct++;
            }

            counts[index]++;
        }

        RequireThree(distinct);
        TopThree top = new(leastCommon);
        for (int i = 0; i < counts.Length; i++)
        {
            if (counts[i] != 0)
            {
                top.Add(new Candidate(i + min, counts[i], order[i]));
            }
        }

        return top.Product;
    }

    private static Dictionary<int, Frequency> Count(string input)
    {
        Dictionary<int, Frequency> counts = [];
        foreach (ReadOnlySpan<char> line in input.AsSpan().Trim().EnumerateLines())
        {
            int id = ParseId(line);
            ref Frequency frequency = ref CollectionsMarshal.GetValueRefOrAddDefault(counts, id, out bool exists);
            if (!exists)
            {
                frequency.Order = counts.Count - 1;
            }

            frequency.Count++;
        }

        RequireThree(counts.Count);
        return counts;
    }

    private static int ParseId(ReadOnlySpan<char> line)
    {
        if (!int.TryParse(line.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int id))
        {
            throw new FormatException("Each nonempty input line must contain one nonnegative Int32 ID.");
        }

        return id;
    }

    private static void RequireThree(int distinct)
    {
        if (distinct < 3)
        {
            throw new FormatException("At least three distinct IDs are required.");
        }
    }

    private struct Frequency
    {
        public int Count;
        public int Order;
    }

    private readonly record struct Candidate(int Id, int Count, int Order);

    private struct TopThree(bool leastCommon)
    {
        private Candidate first;
        private Candidate second;
        private Candidate third;
        private int size;

        public readonly long Product => checked((long)first.Id * second.Id * third.Id);

        public void Add(Candidate value)
        {
            if (size == 0 || Better(value, first))
            {
                third = second;
                second = first;
                first = value;
            }
            else if (size == 1 || Better(value, second))
            {
                third = second;
                second = value;
            }
            else if (size == 2 || Better(value, third))
            {
                third = value;
            }

            size = Math.Min(3, size + 1);
        }

        private readonly bool Better(Candidate value, Candidate other) =>
            value.Count == other.Count
                ? value.Order < other.Order
                : leastCommon ? value.Count < other.Count : value.Count > other.Count;
    }
}

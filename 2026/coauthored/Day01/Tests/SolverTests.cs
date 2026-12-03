using Xunit;

namespace Day01.Tests;

public class SolverTests
{
    private static IEnumerable<Func<string, bool, long>> Variants =>
        [FrequencySolver.Sorted, FrequencySolver.DictionaryTopThree, FrequencySolver.AdaptiveHistogram];

    [Theory]
    [InlineData(false, 186276)]
    [InlineData(true, 193050)]
    public void PublicExample(bool least, long expected)
    {
        const string input = "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76\n";
        foreach (var solve in Variants)
        {
            Assert.Equal(expected, solve(input, least));
        }
    }

    [Theory]
    [InlineData(" 9 \r\n 2 \r\n5\r\n7\r\n", 90)]
    [InlineData("9\n2\n5\n7", 90)]
    [InlineData("2147483647\n1\n2", 4294967294)]
    [InlineData("1000\n2000\n3000", 6000000000)]
    [InlineData("0\n2\n3", 0)]
    public void PreservesFirstSeenTiesAndHandlesBounds(string input, long expected)
    {
        foreach (var solve in Variants)
        {
            Assert.Equal(expected, solve(input, false));
            Assert.Equal(expected, solve(input, true));
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("1\n2")]
    [InlineData("1\n1\n2")]
    [InlineData("1\n\n2\n3")]
    [InlineData("1\n2\n-3")]
    [InlineData("1\n2\n2147483648")]
    [InlineData("1\n2\ninvalid")]
    public void RejectsMalformedOrInsufficientInput(string input)
    {
        foreach (var solve in Variants)
        {
            Assert.Throws<FormatException>(() => solve(input, false));
            Assert.Throws<FormatException>(() => solve(input, true));
        }
    }

    [Fact]
    public void ReportsProductOverflow()
    {
        const string input = "2147483647\n2147483646\n2147483645";
        foreach (var solve in Variants)
        {
            Assert.Throws<OverflowException>(() => solve(input, false));
            Assert.Throws<OverflowException>(() => solve(input, true));
        }
    }

    [Fact]
    public void MatchesIndependentOracleOnGeneratedCases()
    {
        Random random = new(202601);
        for (int iteration = 0; iteration < 200; iteration++)
        {
            int[] ids = Enumerable.Range(0, random.Next(3, 30))
                .Select(i => i * (iteration % 2 == 0 ? 1 : 10_000) + 1).ToArray();
            List<int> values = [];
            foreach (int id in ids)
            {
                values.AddRange(Enumerable.Repeat(id, random.Next(1, 12)));
            }

            random.Shuffle<int>(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(values));
            string input = string.Join(iteration % 3 == 0 ? "\r\n" : "\n", values);
            foreach (bool least in new[] { false, true })
            {
                var ranked = ids.Select(id => new
                {
                    Id = id,
                    Count = values.Count(value => value == id),
                    First = values.IndexOf(id)
                }).ToList();
                ranked.Sort((left, right) =>
                {
                    int comparison = least ? left.Count.CompareTo(right.Count) : right.Count.CompareTo(left.Count);
                    return comparison == 0 ? left.First.CompareTo(right.First) : comparison;
                });
                long expected = checked((long)ranked[0].Id * ranked[1].Id * ranked[2].Id);
                foreach (var solve in Variants)
                {
                    Assert.Equal(expected, solve(input, least));
                }
            }
        }
    }
}

using Xunit;

namespace Day04.Tests;

public class BarcodeSolverTests
{
    private const string Part1Example = "rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???\n";
    private const string Part2Example =
        "rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r\n";

    [Fact]
    public void Part1MatchesTheOfficialExample()
    {
        Assert.Equal(16, BarcodeSolver.Part1PeriodScan(Part1Example));
        Assert.Equal(16, BarcodeSolver.Part1ConflictSieve(Part1Example));
    }

    [Fact]
    public void Part2MatchesTheProvidedConcatenatedExample()
    {
        Assert.Equal(16, BarcodeSolver.Part2PeriodScan(Part2Example));
        Assert.Equal(16, BarcodeSolver.Part2ConflictSieve(Part2Example));
    }

    [Theory]
    [InlineData("r?o", "r?o")]
    [InlineData("????", "????")]
    [InlineData("r?o?y", "r?o?y")]
    [InlineData("rgbrgbrgbr", "rgbrgbrgbr")]
    [InlineData("??b?????", "??b?????")]
    public void PeriodVariantsMatchIndependentOracle(string barcode, string input)
    {
        int expected = OracleMinimumPeriod(barcode);
        Assert.Equal(expected, BarcodeSolver.Part2PeriodScan(input));
        Assert.Equal(expected, BarcodeSolver.Part2ConflictSieve(input));
    }

    [Fact]
    public void VariantsMatchOracleOnSeededInputs()
    {
        Random random = new(20261204);
        const string alphabet = "roygbv?";
        for (int trial = 0; trial < 400; trial++)
        {
            string[] barcodes = Enumerable.Range(0, random.Next(1, 5))
                .Select(_ => new string(Enumerable.Range(0, random.Next(1, 20))
                    .Select(_ => alphabet[random.Next(alphabet.Length)])
                    .ToArray()))
                .ToArray();
            string input = string.Join('\n', barcodes);
            long expectedPart1 = barcodes.Sum(barcode => (long)OracleMinimumPeriod(barcode));
            int expectedPart2 = OracleMinimumPeriod(string.Concat(barcodes));

            Assert.Equal(expectedPart1, BarcodeSolver.Part1PeriodScan(input));
            Assert.Equal(expectedPart1, BarcodeSolver.Part1ConflictSieve(input));
            Assert.Equal(expectedPart2, BarcodeSolver.Part2PeriodScan(input));
            Assert.Equal(expectedPart2, BarcodeSolver.Part2ConflictSieve(input));
        }
    }

    [Theory]
    [InlineData("\r\n")]
    [InlineData("\n\n")]
    [InlineData("r\n\nb")]
    [InlineData("r\nbx\n")]
    [InlineData("r\r")]
    public void RejectsMalformedInput(string input)
    {
        Assert.Throws<FormatException>(() => BarcodeSolver.Part1PeriodScan(input));
        Assert.Throws<FormatException>(() => BarcodeSolver.Part2ConflictSieve(input));
    }

    [Fact]
    public void AcceptsCrLfAndOptionalFinalNewline()
    {
        string lf = "rgbrgbrgbr\n?rv\no??v???y";
        string crlf = lf.Replace("\n", "\r\n", StringComparison.Ordinal);
        foreach (string input in new[] { lf, $"{lf}\n", crlf, $"{crlf}\r\n" })
        {
            Assert.Equal(10, BarcodeSolver.Part1PeriodScan(input));
            Assert.Equal(10, BarcodeSolver.Part1ConflictSieve(input));
        }
    }

    private static int OracleMinimumPeriod(string barcode)
    {
        for (int period = 1; period <= barcode.Length; period++)
        {
            bool compatible = true;
            for (int first = 0; first < barcode.Length && compatible; first++)
            {
                if (barcode[first] == '?')
                {
                    continue;
                }

                for (int second = first + period; second < barcode.Length; second += period)
                {
                    if (barcode[second] != '?' && barcode[second] != barcode[first])
                    {
                        compatible = false;
                        break;
                    }
                }
            }

            if (compatible)
            {
                return period;
            }
        }

        throw new InvalidOperationException("A barcode must have a compatible period.");
    }
}
